using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.BLL.Services
{
    public class OduncIslemService : GenericService<OduncIslem>
    {
        private const decimal VarsayilanGunlukCeza = 5.00m;

        public OduncIslemService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        private decimal GetGunlukCezaOrani()
        {
            var ayar = _unitOfWork.Repository<SistemAyari>()
                .Find(a => a.AyarAnahtari == "gunluk_gecikme_cezasi_tl")
                .FirstOrDefault();
            if (ayar != null && decimal.TryParse(ayar.AyarDegeri, out var val) && val > 0)
            {
                return val;
            }
            return VarsayilanGunlukCeza;
        }

        public OperationResult<OduncIslem> OduncVer(int kullaniciId, int kopyaId, int personelId, int gunSayisi = 14, string? notlar = null, bool otomatikYenileme = false)
        {
            var kullanici = _unitOfWork.Repository<Kullanici>().GetById(kullaniciId);
            if (kullanici == null) return OperationResult<OduncIslem>.Fail("Kullanıcı bulunamadı.");
            if (kullanici.Durum != "Aktif") return OperationResult<OduncIslem>.Fail("Kullanıcı hesabı aktif değil.");

            var aktifOduncler = Find(o => o.KullaniciId == kullaniciId && o.GercekIadeTarihi == null).Count;
            if (aktifOduncler >= (kullanici.MaxOduncLimit ?? 5))
                return OperationResult<OduncIslem>.Fail("Kullanıcı maksimum ödünç limitine ulaşmış.");

            var kopya = _unitOfWork.Repository<KitapKopyasi>().GetById(kopyaId);
            if (kopya == null) return OperationResult<OduncIslem>.Fail("Kitap kopyası bulunamadı.");
            if (kopya.KopyaDurumu != "Mevcut")
                return OperationResult<OduncIslem>.Fail($"Bu kopya şu anda ödünç verilemez (Durum: {kopya.KopyaDurumu}).");

            var islem = new OduncIslem
            {
                KullaniciId = kullaniciId,
                KopyaId = kopyaId,
                PersonelId = personelId,
                OduncTarihi = DateTime.Now,
                PlanlananIadeTarihi = DateTime.Today.AddDays(gunSayisi),
                IslemDurumu = "Ödünçte",
                OduncNotlari = notlar,
                OtomatikYenileme = otomatikYenileme,
                OlusturulmaTarihi = DateTime.Now
            };

            kopya.KopyaDurumu = "Ödünçte";
            _unitOfWork.Repository<KitapKopyasi>().Update(kopya);
            _repository.Add(islem);
            _unitOfWork.SaveChanges();

            LogAction("OduncVerme", $"Kullanici #{kullaniciId} için Kopya #{kopyaId} ödünç verildi.", kullaniciId, personelId, "OduncIslem", islem.IslemId);
            return OperationResult<OduncIslem>.Ok(islem, "Ödünç verme işlemi kaydedildi.");
        }

        public OperationResult<OduncIslem> IadeAl(int islemId, int iadePersonelId, string? iadeNotlari = null)
        {
            var islem = _repository.GetById(islemId);
            if (islem == null) return OperationResult<OduncIslem>.Fail("Ödünç işlemi bulunamadı.");
            if (islem.GercekIadeTarihi != null) return OperationResult<OduncIslem>.Fail("Bu işlem zaten iade edilmiş.");

            var simdi = DateTime.Now;
            islem.GercekIadeTarihi = simdi;
            islem.IadeEdenPersonelId = iadePersonelId;
            islem.IadeNotlari = iadeNotlari;

            var gunlukCeza = GetGunlukCezaOrani();
            var gecikmeGun = (simdi.Date - islem.PlanlananIadeTarihi.Date).Days;
            if (gecikmeGun > 0)
            {
                var tutar = gecikmeGun * gunlukCeza;
                islem.GecikmeCezasi = tutar;
                islem.IslemDurumu = "Gecikmeli İade";

                var ceza = new Ceza
                {
                    KullaniciId = islem.KullaniciId,
                    IslemId = islem.IslemId,
                    CezaMiktari = tutar,
                    GuncelBorc = tutar,
                    CezaSebebi = "Gecikme",
                    KesilmeTarihi = DateTime.Today,
                    SonOdemeTarihi = DateTime.Today.AddDays(15),
                    CezaDurumu = "Ödenmedi",
                    HesaplamaDetayi = $"{gecikmeGun} gün x {gunlukCeza:N2} TL",
                    PersonelId = iadePersonelId,
                    OlusturulmaTarihi = simdi
                };
                _unitOfWork.Repository<Ceza>().Add(ceza);
            }
            else
            {
                islem.IslemDurumu = "İade Edildi";
            }

            var kopya = _unitOfWork.Repository<KitapKopyasi>().GetById(islem.KopyaId);
            if (kopya != null)
            {
                kopya.KopyaDurumu = "Mevcut";
                _unitOfWork.Repository<KitapKopyasi>().Update(kopya);
            }

            _repository.Update(islem);
            _unitOfWork.SaveChanges();

            LogAction("IadeAlma", $"İşlem #{islemId} iade alındı ({islem.IslemDurumu}).", islem.KullaniciId, iadePersonelId, "OduncIslem", islem.IslemId);
            return OperationResult<OduncIslem>.Ok(islem, gecikmeGun > 0
                ? $"İade alındı. {gecikmeGun} gün gecikme için {islem.GecikmeCezasi:N2} TL ceza oluşturuldu."
                : "İade işlemi zamanında tamamlandı.");
        }

        public OperationResult<Yenileme> SureUzat(int islemId, int ekGun = 7, int? personelId = null, string? sebep = "Kullanıcı Talebi")
        {
            var islem = _repository.GetById(islemId);
            if (islem == null) return OperationResult<Yenileme>.Fail("Ödünç işlemi bulunamadı.");
            if (islem.GercekIadeTarihi != null) return OperationResult<Yenileme>.Fail("İade edilmiş işlem yenilenemez.");

            var oncekiTarih = islem.PlanlananIadeTarihi;
            var yeniTarih = oncekiTarih.AddDays(ekGun);

            islem.PlanlananIadeTarihi = yeniTarih;
            islem.YenilemeSayisi = (islem.YenilemeSayisi ?? 0) + 1;

            var yenileme = new Yenileme
            {
                IslemId = islem.IslemId,
                YenilemeTarihi = DateTime.Now,
                OncekiIadeTarihi = oncekiTarih,
                YeniIadeTarihi = yeniTarih,
                YenilemeSebebi = sebep,
                YenileyenPersonelId = personelId,
                OtomatikMi = false,
                OlusturulmaTarihi = DateTime.Now
            };

            _repository.Update(islem);
            _unitOfWork.Repository<Yenileme>().Add(yenileme);
            _unitOfWork.SaveChanges();

            LogAction("SureUzatma", $"İşlem #{islemId} yeni iade tarihi {yeniTarih:yyyy-MM-dd}.", islem.KullaniciId, personelId, "OduncIslem", islem.IslemId);
            return OperationResult<Yenileme>.Ok(yenileme, $"Süre {yeniTarih:dd.MM.yyyy} tarihine uzatıldı.");
        }

        private void LogAction(string tip, string detay, int? kullaniciId, int? personelId, string tablo, int kayitId)
        {
            _unitOfWork.Repository<IslemLog>().Add(new IslemLog
            {
                IslemTipi = tip,
                IslemDetayi = detay,
                KullaniciId = kullaniciId,
                PersonelId = personelId,
                IslemTarihi = DateTime.Now,
                IpAdresi = "127.0.0.1",
                TarayiciBilgisi = "WinForms Masaüstü",
                BasariliMi = true,
                IlgiliTablo = tablo,
                IlgiliKayitId = kayitId,
                OlusturulmaTarihi = DateTime.Now
            });
            _unitOfWork.SaveChanges();
        }
    }

    public class CezaOdemeService : GenericService<Ceza>
    {
        public CezaOdemeService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public OperationResult<Odeme> CezaOde(int cezaId, decimal miktar, string yontem, int? personelId = null, string? fisNo = null, string? bankaAdi = null, string? not = null)
        {
            var ceza = _repository.GetById(cezaId);
            if (ceza == null) return OperationResult<Odeme>.Fail("Ceza kaydı bulunamadı.");
            if (miktar <= 0) return OperationResult<Odeme>.Fail("Ödeme miktarı sıfırdan büyük olmalıdır.");

            var kalanBorc = ceza.GuncelBorc ?? ceza.CezaMiktari;
            if (miktar > kalanBorc)
                return OperationResult<Odeme>.Fail($"Ödeme miktarı kalan borcu ({kalanBorc:N2} TL) aşamaz.");

            var odeme = new Odeme
            {
                KullaniciId = ceza.KullaniciId,
                IlgiliCezaId = ceza.CezaId,
                OdemeMiktari = miktar,
                OdemeTarihi = DateTime.Now,
                OdemeYontemi = yontem,
                FisNumarasi = string.IsNullOrWhiteSpace(fisNo) ? $"FIS-{DateTime.Now:yyyyMMddHHmmss}" : fisNo,
                OdemeDurumu = "Tamamlandı",
                BankaAdi = bankaAdi,
                OdemeNotu = not,
                PersonelId = personelId,
                OlusturulmaTarihi = DateTime.Now
            };

            ceza.GuncelBorc = kalanBorc - miktar;
            if (ceza.GuncelBorc <= 0)
            {
                ceza.CezaDurumu = "Ödendi";
                ceza.OdemeTarihi = DateTime.Today;
            }
            else
            {
                ceza.CezaDurumu = "Kısmi Ödendi";
            }

            _unitOfWork.Repository<Odeme>().Add(odeme);
            _repository.Update(ceza);
            _unitOfWork.SaveChanges();

            return OperationResult<Odeme>.Ok(odeme, "Ödeme kaydedildi.");
        }

        public OperationResult<Ceza> CezaAffet(int cezaId, string sebep, int? personelId = null)
        {
            if (string.IsNullOrWhiteSpace(sebep))
                return OperationResult<Ceza>.Fail("Affedilme sebebi belirtilmelidir.");

            var ceza = _repository.GetById(cezaId);
            if (ceza == null) return OperationResult<Ceza>.Fail("Ceza kaydı bulunamadı.");

            ceza.GuncelBorc = 0m;
            ceza.CezaDurumu = "Affedildi";
            ceza.AffedilmeSebebi = sebep.Trim();
            if (personelId.HasValue) ceza.PersonelId = personelId;

            return Update(ceza);
        }
    }

    public class RezervasyonService : GenericService<Rezervasyon>
    {
        public RezervasyonService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public OperationResult<Rezervasyon> RezervasyonOlustur(int kullaniciId, int kitapId, int gecerlilikGun = 3, string? not = null)
        {
            var kullanici = _unitOfWork.Repository<Kullanici>().GetById(kullaniciId);
            if (kullanici == null) return OperationResult<Rezervasyon>.Fail("Kullanıcı bulunamadı.");

            var kitap = _unitOfWork.Repository<Kitap>().GetById(kitapId);
            if (kitap == null) return OperationResult<Rezervasyon>.Fail("Kitap bulunamadı.");

            var kuyrukRepo = _unitOfWork.Repository<RezervasyonKuyrugu>();
            var mevcutSira = kuyrukRepo.Find(k => k.KitapId == kitapId && k.Durum == "Sırada").Count + 1;

            var rezervasyon = new Rezervasyon
            {
                KullaniciId = kullaniciId,
                KitapId = kitapId,
                RezervasyonTarihi = DateTime.Now,
                SonGecerlilikTarihi = DateTime.Today.AddDays(gecerlilikGun),
                OncelikNumarasi = mevcutSira,
                RezervasyonDurumu = "Beklemede",
                RezervasyonNotu = not,
                OlusturulmaTarihi = DateTime.Now
            };
            _repository.Add(rezervasyon);

            kuyrukRepo.Add(new RezervasyonKuyrugu
            {
                KitapId = kitapId,
                KullaniciId = kullaniciId,
                KuyrukPozisyonu = mevcutSira,
                KuyrugaKatilmaTarihi = DateTime.Now,
                TahminiUlasimTarihi = DateTime.Today.AddDays(gecerlilikGun),
                Durum = "Sırada",
                OlusturulmaTarihi = DateTime.Now
            });

            _unitOfWork.SaveChanges();
            return OperationResult<Rezervasyon>.Ok(rezervasyon, $"Rezervasyon ve kuyruk kaydı (Sıra #{mevcutSira}) oluşturuldu.");
        }

        public OperationResult<Rezervasyon> DurumGuncelle(int rezervasyonId, string yeniDurum)
        {
            var rez = _repository.GetById(rezervasyonId);
            if (rez == null) return OperationResult<Rezervasyon>.Fail("Rezervasyon bulunamadı.");
            rez.RezervasyonDurumu = yeniDurum;
            return Update(rez);
        }
    }
}
