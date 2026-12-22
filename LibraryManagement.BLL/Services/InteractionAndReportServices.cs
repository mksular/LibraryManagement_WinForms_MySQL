using System;
using System.Linq;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.BLL.Services
{
    public class PersonelService : GenericService<Personel>
    {
        public PersonelService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Personel> Create(Personel entity)
        {
            if (string.IsNullOrWhiteSpace(entity.PersonelNo) || string.IsNullOrWhiteSpace(entity.Departman) || string.IsNullOrWhiteSpace(entity.Pozisyon))
                return OperationResult<Personel>.Fail("Personel no, departman ve pozisyon zorunludur.");
            if (Find(p => p.PersonelNo == entity.PersonelNo.Trim()).Any())
                return OperationResult<Personel>.Fail("Bu personel numarası zaten kayıtlı.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class IncelemeService : GenericService<KitapIncelemesi>
    {
        public IncelemeService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<KitapIncelemesi> Create(KitapIncelemesi entity)
        {
            if (entity.KullaniciId <= 0 || entity.KitapId <= 0)
                return OperationResult<KitapIncelemesi>.Fail("Kullanıcı ve Kitap seçimi zorunludur.");
            if (entity.Puan.HasValue && (entity.Puan < 1 || entity.Puan > 5))
                return OperationResult<KitapIncelemesi>.Fail("Puan 1 ile 5 arasında olmalıdır.");
            entity.IncelemeTarihi = DateTime.Now;
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class OkumaListesiService : GenericService<OkumaListesi>
    {
        public OkumaListesiService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public OperationResult<OkumaListesiKitap> ListeyeKitapEkle(int listeId, int kitapId, int siraNo = 1, string? notlar = null)
        {
            var repo = _unitOfWork.Repository<OkumaListesiKitap>();
            if (repo.GetById(listeId, kitapId) != null)
                return OperationResult<OkumaListesiKitap>.Fail("Bu kitap listede zaten var.");

            var kayit = new OkumaListesiKitap
            {
                ListeId = listeId,
                KitapId = kitapId,
                SiraNo = siraNo,
                OkunduMu = false,
                Notlar = notlar,
                EklenmeTarihi = DateTime.Now
            };
            repo.Add(kayit);
            _unitOfWork.SaveChanges();
            return OperationResult<OkumaListesiKitap>.Ok(kayit, "Kitap okuma listesine eklendi.");
        }
    }

    public class RaporVeIstatistikService : GenericService<KutuphaneRaporu>
    {
        public RaporVeIstatistikService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public OperationResult<KutuphaneRaporu> AnlikRaporUret(string raporTipi, string raporAdi, int? personelId = null)
        {
            if (string.IsNullOrWhiteSpace(raporTipi))
                return OperationResult<KutuphaneRaporu>.Fail("Rapor tipi zorunludur.");

            var toplamKitap = _unitOfWork.Repository<Kitap>().GetAll().Count;
            var toplamKopya = _unitOfWork.Repository<KitapKopyasi>().GetAll().Count;
            var toplamUye = _unitOfWork.Repository<Kullanici>().GetAll().Count;
            var aktifOdunc = _unitOfWork.Repository<OduncIslem>().Find(o => o.GercekIadeTarihi == null).Count;
            var acikCeza = _unitOfWork.Repository<Ceza>().Find(c => c.CezaDurumu != "Ödendi").Sum(c => c.GuncelBorc ?? 0m);

            var rapor = new KutuphaneRaporu
            {
                RaporTipi = raporTipi.Trim(),
                RaporAdi = string.IsNullOrWhiteSpace(raporAdi) ? $"{raporTipi} - {DateTime.Today:yyyy-MM-dd}" : raporAdi.Trim(),
                OlusturmaTarihi = DateTime.Now,
                DonemBaslangic = DateTime.Today.AddDays(-30),
                DonemBitis = DateTime.Today,
                OlusturanPersonelId = personelId,
                RaporVerisi = $"Kitap: {toplamKitap}, Kopya: {toplamKopya}, Üye: {toplamUye}, Aktif Ödünç: {aktifOdunc}, Açık Ceza: {acikCeza:N2} TL",
                RaporDurumu = "Hazır",
                OtomatikMi = false,
                OlusturulmaTarihi = DateTime.Now
            };

            return Create(rapor);
        }

        public OperationResult<KullanimIstatistigi> GunlukIstatistikOlustur()
        {
            var bugun = DateTime.Today;
            var oduncler = _unitOfWork.Repository<OduncIslem>().GetAll();
            var uyeler = _unitOfWork.Repository<Kullanici>().GetAll();
            var cezalar = _unitOfWork.Repository<Ceza>().GetAll();

            var topKitapGrup = oduncler
                .GroupBy(o => o.KopyaId)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();
            int? enCokKitapId = null;
            if (topKitapGrup != null)
            {
                var kopya = _unitOfWork.Repository<KitapKopyasi>().GetById(topKitapGrup.Key);
                enCokKitapId = kopya?.KitapId;
            }

            var enAktifUye = oduncler
                .GroupBy(o => o.KullaniciId)
                .OrderByDescending(g => g.Count())
                .Select(g => (int?)g.Key)
                .FirstOrDefault();

            var istatistik = new KullanimIstatistigi
            {
                IstatistikTarihi = bugun,
                ToplamOdunc = oduncler.Count,
                ToplamIade = oduncler.Count(o => o.GercekIadeTarihi != null),
                AktifKullaniciSayisi = uyeler.Count(u => u.Durum == "Aktif"),
                YeniKayitSayisi = uyeler.Count(u => u.KayitTarihi.Date == bugun),
                OrtalamaOduncSuresi = 14,
                EnCokOduncAlanKitapId = enCokKitapId,
                EnAktifKullaniciId = enAktifUye,
                ToplamCezaMiktari = cezalar.Sum(c => c.CezaMiktari),
                OlusturulmaTarihi = DateTime.Now
            };

            _unitOfWork.Repository<KullanimIstatistigi>().Add(istatistik);
            _unitOfWork.SaveChanges();
            return OperationResult<KullanimIstatistigi>.Ok(istatistik, "Günlük kullanım istatistiği oluşturuldu.");
        }
    }
}
