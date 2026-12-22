using System;
using System.Linq;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.DAL.Context
{
    public static class DatabaseSeeder
    {
        public static void SeedIfEmpty(LibraryDbContext context)
        {
            if (context.Kullanicilar.Any() || context.Kitaplar.Any())
            {
                return;
            }

            var ahmet = new Kullanici
            {
                TcKimlikNo = "11111111110",
                Ad = "Ahmet",
                Soyad = "Yılmaz",
                Eposta = "ahmet.yilmaz@kutuphane.local",
                Telefon = "05321001010",
                Adres = "Çankaya, Ankara",
                KullaniciTipi = "Personel",
                KayitTarihi = new DateTime(2024, 1, 10),
                Durum = "Aktif",
                MaxOduncLimit = 10
            };
            var zeynep = new Kullanici
            {
                TcKimlikNo = "22222222220",
                Ad = "Zeynep",
                Soyad = "Demir",
                Eposta = "zeynep.demir@kutuphane.local",
                Telefon = "05332002020",
                Adres = "Kadıköy, İstanbul",
                KullaniciTipi = "Öğrenci",
                KayitTarihi = new DateTime(2025, 2, 15),
                Durum = "Aktif",
                MaxOduncLimit = 5
            };
            var mehmet = new Kullanici
            {
                TcKimlikNo = "33333333330",
                Ad = "Mehmet",
                Soyad = "Kaya",
                Eposta = "mehmet.kaya@kutuphane.local",
                Telefon = "05443003030",
                Adres = "Bornova, İzmir",
                KullaniciTipi = "Akademisyen",
                KayitTarihi = new DateTime(2025, 3, 1),
                Durum = "Aktif",
                MaxOduncLimit = 12
            };
            context.Kullanicilar.AddRange(ahmet, zeynep, mehmet);
            context.SaveChanges();

            var personel = new Personel
            {
                KullaniciId = ahmet.KullaniciId,
                PersonelNo = "PRS-001",
                Departman = "Ödünç ve Danışma",
                Pozisyon = "Baş Kütüphaneci",
                IseBaslamaTarihi = new DateTime(2024, 1, 10),
                CalismaDurumu = "Aktif",
                YetkiSeviyesi = "Yönetici"
            };
            context.Personeller.Add(personel);

            var yayinevi1 = new Yayinevi
            {
                Ad = "Türkiye İş Bankası Kültür Yayınları",
                KisaAd = "İş Kültür",
                Telefon = "02122523991",
                Eposta = "iletisim@iskultur.com.tr",
                KurulusYili = 1956,
                Durum = "Aktif"
            };
            var yayinevi2 = new Yayinevi
            {
                Ad = "Can Yayınları",
                KisaAd = "Can",
                Telefon = "02122525675",
                Eposta = "info@canyayinlari.com",
                KurulusYili = 1981,
                Durum = "Aktif"
            };
            context.Yayinevleri.AddRange(yayinevi1, yayinevi2);

            var yazar1 = new Yazar { Ad = "Sabahattin", Soyad = "Ali", TamAdi = "Sabahattin Ali", Uyruk = "T.C.", YazarTipi = "Asıl Yazar", Durum = "Aktif" };
            var yazar2 = new Yazar { Ad = "Fyodor", Soyad = "Dostoyevski", TamAdi = "Fyodor Mihayloviç Dostoyevski", Uyruk = "Rus", YazarTipi = "Asıl Yazar", Durum = "Aktif" };
            context.Yazarlar.AddRange(yazar1, yazar2);

            var kat1 = new Kategori { Ad = "Türk Edebiyatı", SiniflamaSistemi = "Dewey", SiniflamaKodu = "813", SiraNo = 1, Durum = "Aktif" };
            var kat2 = new Kategori { Ad = "Dünya Klasikleri", SiniflamaSistemi = "Dewey", SiniflamaKodu = "808", SiraNo = 2, Durum = "Aktif" };
            context.Kategoriler.AddRange(kat1, kat2);

            var konu1 = new Konu { KonuAdi = "Psikolojik Roman", KonuKodu = "KON-801", AnaKonuMu = true, Durum = "Aktif" };
            context.Konular.Add(konu1);

            var anahtar1 = new AnahtarKelime { KelimeMetni = "Klasik Roman", KelimeTipi = "Tür", KullanimSayisi = 2, Durum = "Aktif" };
            context.AnahtarKelimeler.Add(anahtar1);

            var konum1 = new Konum { Bina = "Merkez Bina", Kat = 1, Bolum = "Edebiyat Salonu", RafNo = "R-104", SiraNo = "S-02", KonumKodu = "MB-1-R104", Kapasite = 150, MevcutAdet = 2, Durum = "Aktif" };
            context.Konumlar.Add(konum1);

            var kitap1 = new Kitap { Isbn = "9789753638029", Baslik = "Kürk Mantolu Madonna", AltBaslik = "Roman", YayinYili = 2023, SayfaSayisi = 160, Dil = "Türkçe", ErisimKisitlamasi = "Açık Erişim" };
            var kitap2 = new Kitap { Isbn = "9786053609964", Baslik = "Suç ve Ceza", AltBaslik = "Hasan Ali Yücel Klasikleri", YayinYili = 2022, SayfaSayisi = 687, Dil = "Türkçe", ErisimKisitlamasi = "Açık Erişim" };
            context.Kitaplar.AddRange(kitap1, kitap2);
            context.SaveChanges();

            context.KitapDetaylari.AddRange(
                new KitapDetay { KitapId = kitap1.KitapId, YayineviId = yayinevi1.YayineviId, YayinYeri = "İstanbul", Fiyat = 120.00m, ParaBirimi = "TRY" },
                new KitapDetay { KitapId = kitap2.KitapId, YayineviId = yayinevi1.YayineviId, YayinYeri = "İstanbul", Fiyat = 240.00m, ParaBirimi = "TRY" }
            );
            context.KitapYazarlar.AddRange(
                new KitapYazar { KitapId = kitap1.KitapId, YazarId = yazar1.YazarId, YazarSirasi = 1, KatkiTipi = "Yazar" },
                new KitapYazar { KitapId = kitap2.KitapId, YazarId = yazar2.YazarId, YazarSirasi = 1, KatkiTipi = "Yazar" }
            );
            context.KitapKategoriler.AddRange(
                new KitapKategori { KitapId = kitap1.KitapId, KategoriId = kat1.KategoriId, SiniflamaKodu = "813.42", AnaKategoriMi = true },
                new KitapKategori { KitapId = kitap2.KitapId, KategoriId = kat2.KategoriId, SiniflamaKodu = "891.73", AnaKategoriMi = true }
            );
            context.KitapKonular.Add(new KitapKonu { KitapId = kitap2.KitapId, KonuId = konu1.KonuId, AnaKonuMu = true });
            context.KitapAnahtarKelimeler.Add(new KitapAnahtarKelime { KitapId = kitap1.KitapId, AnahtarKelimeId = anahtar1.AnahtarKelimeId, IlgiPuani = 95 });

            var kopya1 = new KitapKopyasi { KitapId = kitap1.KitapId, Barkod = "BRK-2025-0001", EdinmeTarihi = DateTime.Today.AddMonths(-6), EdinmeFiyati = 110m, MevcutKonumId = konum1.KonumId, KopyaDurumu = "Ödünçte", EnvanterNo = "ENV-1001" };
            var kopya2 = new KitapKopyasi { KitapId = kitap2.KitapId, Barkod = "BRK-2025-0002", EdinmeTarihi = DateTime.Today.AddMonths(-5), EdinmeFiyati = 220m, MevcutKonumId = konum1.KonumId, KopyaDurumu = "Mevcut", EnvanterNo = "ENV-1002" };
            context.KitapKopyalari.AddRange(kopya1, kopya2);
            context.SaveChanges();

            context.OduncIslemleri.Add(new OduncIslem
            {
                KullaniciId = zeynep.KullaniciId,
                KopyaId = kopya1.KopyaId,
                OduncTarihi = DateTime.Now,
                PlanlananIadeTarihi = DateTime.Today.AddDays(14),
                IslemDurumu = "Ödünçte",
                PersonelId = personel.PersonelId
            });

            context.SistemAyarlari.AddRange(
                new SistemAyari { AyarAnahtari = "gunluk_gecikme_cezasi_tl", AyarDegeri = "5.00", Aciklama = "Gün başına uygulanan gecikme cezası (TL)", AyarTipi = "Finans", GuncelleyenKullaniciId = ahmet.KullaniciId },
                new SistemAyari { AyarAnahtari = "varsayilan_odunc_suresi_gun", AyarDegeri = "14", Aciklama = "Standart ödünç süresi (gün)", AyarTipi = "Dolaşım", GuncelleyenKullaniciId = ahmet.KullaniciId },
                new SistemAyari { AyarAnahtari = "sistem_giris_kullanici_adi", AyarDegeri = "admin", Aciklama = "Sistem yönetici giriş kullanıcı adı", AyarTipi = "Güvenlik", GuncelleyenKullaniciId = ahmet.KullaniciId },
                new SistemAyari { AyarAnahtari = "sistem_giris_sifre_hash", AyarDegeri = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", Aciklama = "Sistem yönetici giriş şifresi (SHA-256)", AyarTipi = "Güvenlik", GuncelleyenKullaniciId = ahmet.KullaniciId }
            );
            context.BildirimSablonlari.Add(new BildirimSablonu
            {
                SablonAdi = "İade Hatırlatma",
                SablonKonu = "Ödünç İade Tarihiniz Yaklaşıyor",
                SablonIcerik = "Sayın {ad}, ödünç aldığınız kitabın iade tarihi {tarih}.",
                BildirimTipi = "Hatırlatma",
                AktifMi = true
            });
            context.SaveChanges();
        }
    }
}
