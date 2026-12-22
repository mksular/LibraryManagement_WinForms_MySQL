using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Entities.Models
{
    [Table("KitapIncelemesi")]
    public class KitapIncelemesi
    {
        [Key]
        [Column("inceleme_id")]
        public int IncelemeId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("puan")]
        public int? Puan { get; set; }

        [Column("inceleme_metni")]
        public string? IncelemeMetni { get; set; }

        [Required]
        [Column("inceleme_tarihi")]
        public DateTime IncelemeTarihi { get; set; } = DateTime.Now;

        [Column("faydali_oy_sayisi")]
        public int? FaydaliOySayisi { get; set; } = 0;

        [MaxLength(40)]
        [Column("inceleme_durumu")]
        public string? IncelemeDurumu { get; set; } = "Onaylandı";

        [Column("editor_notu")]
        public string? EditorNotu { get; set; }

        [Column("son_duzenleme_tarihi")]
        public DateTime? SonDuzenlemeTarihi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;
    }

    [Table("OkumaListesi")]
    public class OkumaListesi
    {
        [Key]
        [Column("liste_id")]
        public int ListeId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required, MaxLength(180)]
        [Column("liste_adi")]
        public string ListeAdi { get; set; } = string.Empty;

        [Column("aciklama")]
        public string? Aciklama { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [MaxLength(40)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [MaxLength(40)]
        [Column("gizlilik_ayari")]
        public string? GizlilikAyari { get; set; } = "Özel";

        [MaxLength(255)]
        [Column("kapak_resmi_url")]
        public string? KapakResmiUrl { get; set; }

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        public virtual ICollection<OkumaListesiKitap> Kitaplar { get; set; } = new List<OkumaListesiKitap>();
    }

    [Table("OkumaListesiKitap")]
    public class OkumaListesiKitap
    {
        [Column("liste_id")]
        public int ListeId { get; set; }

        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("eklenme_tarihi")]
        public DateTime? EklenmeTarihi { get; set; } = DateTime.Now;

        [Column("sira_no")]
        public int? SiraNo { get; set; } = 1;

        [Column("okundu_mu")]
        public bool? OkunduMu { get; set; } = false;

        [Column("okuma_tarihi")]
        public DateTime? OkumaTarihi { get; set; }

        [Column("notlar")]
        public string? Notlar { get; set; }

        [ForeignKey(nameof(ListeId))]
        public virtual OkumaListesi OkumaListesi { get; set; } = null!;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;
    }

    [Table("AramaGecmisi")]
    public class AramaGecmisi
    {
        [Key]
        [Column("arama_id")]
        public int AramaId { get; set; }

        [Column("kullanici_id")]
        public int? KullaniciId { get; set; }

        [Required, MaxLength(255)]
        [Column("arama_sorgusu")]
        public string AramaSorgusu { get; set; } = string.Empty;

        [Column("arama_filtreleri")]
        public string? AramaFiltreleri { get; set; }

        [Required]
        [Column("arama_tarihi")]
        public DateTime AramaTarihi { get; set; } = DateTime.Now;

        [Column("sonuc_sayisi")]
        public int? SonucSayisi { get; set; } = 0;

        [MaxLength(40)]
        [Column("arama_tipi")]
        public string? AramaTipi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici? Kullanici { get; set; }
    }

    [Table("BildirimSablonu")]
    public class BildirimSablonu
    {
        [Key]
        [Column("sablon_id")]
        public int SablonId { get; set; }

        [Required, MaxLength(180)]
        [Column("sablon_adi")]
        public string SablonAdi { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("sablon_konu")]
        public string? SablonKonu { get; set; }

        [Required]
        [Column("sablon_icerik")]
        public string SablonIcerik { get; set; } = string.Empty;

        [MaxLength(30)]
        [Column("bildirim_tipi")]
        public string? BildirimTipi { get; set; }

        [Column("aktif_mi")]
        public bool? AktifMi { get; set; } = true;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Column("guncellenme_tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;
    }

    [Table("Bildirim")]
    public class Bildirim
    {
        [Key]
        [Column("bildirim_id")]
        public int BildirimId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required, MaxLength(40)]
        [Column("bildirim_tipi")]
        public string BildirimTipi { get; set; } = string.Empty;

        [MaxLength(180)]
        [Column("baslik")]
        public string? Baslik { get; set; }

        [Required]
        [Column("mesaj")]
        public string Mesaj { get; set; } = string.Empty;

        [Required]
        [Column("gonderim_tarihi")]
        public DateTime GonderimTarihi { get; set; } = DateTime.Now;

        [Column("okunma_tarihi")]
        public DateTime? OkunmaTarihi { get; set; }

        [MaxLength(30)]
        [Column("bildirim_kanali")]
        public string? BildirimKanali { get; set; } = "E-Posta";

        [MaxLength(30)]
        [Column("ilgili_varlik_tipi")]
        public string? IlgiliVarlikTipi { get; set; }

        [Column("ilgili_varlik_id")]
        public int? IlgiliVarlikId { get; set; }

        [MaxLength(40)]
        [Column("gonderim_durumu")]
        public string? GonderimDurumu { get; set; } = "Gönderildi";

        [Column("hata_mesaji")]
        public string? HataMesaji { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;
    }

    [Table("SistemAyari")]
    public class SistemAyari
    {
        [Key]
        [Column("ayar_id")]
        public int AyarId { get; set; }

        [Required, MaxLength(180)]
        [Column("ayar_anahtari")]
        public string AyarAnahtari { get; set; } = string.Empty;

        [Column("ayar_degeri")]
        public string? AyarDegeri { get; set; }

        [Column("aciklama")]
        public string? Aciklama { get; set; }

        [MaxLength(40)]
        [Column("ayar_tipi")]
        public string? AyarTipi { get; set; }

        [Column("guncellenme_tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;

        [Column("guncelleyen_kullanici_id")]
        public int? GuncelleyenKullaniciId { get; set; }

        [ForeignKey(nameof(GuncelleyenKullaniciId))]
        public virtual Kullanici? GuncelleyenKullanici { get; set; }
    }

    [Table("IslemLog")]
    public class IslemLog
    {
        [Key]
        [Column("log_id")]
        public int LogId { get; set; }

        [Required, MaxLength(180)]
        [Column("islem_tipi")]
        public string IslemTipi { get; set; } = string.Empty;

        [Column("islem_detayi")]
        public string? IslemDetayi { get; set; }

        [Column("kullanici_id")]
        public int? KullaniciId { get; set; }

        [Column("personel_id")]
        public int? PersonelId { get; set; }

        [Required]
        [Column("islem_tarihi")]
        public DateTime IslemTarihi { get; set; } = DateTime.Now;

        [MaxLength(45)]
        [Column("ip_adresi")]
        public string? IpAdresi { get; set; }

        [MaxLength(255)]
        [Column("tarayici_bilgisi")]
        public string? TarayiciBilgisi { get; set; }

        [Column("basarili_mi")]
        public bool? BasariliMi { get; set; } = true;

        [Column("hata_mesaji")]
        public string? HataMesaji { get; set; }

        [MaxLength(40)]
        [Column("ilgili_tablo")]
        public string? IlgiliTablo { get; set; }

        [Column("ilgili_kayit_id")]
        public int? IlgiliKayitId { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici? Kullanici { get; set; }

        [ForeignKey(nameof(PersonelId))]
        public virtual Personel? Personel { get; set; }
    }

    [Table("KutuphaneRaporu")]
    public class KutuphaneRaporu
    {
        [Key]
        [Column("rapor_id")]
        public int RaporId { get; set; }

        [Required, MaxLength(180)]
        [Column("rapor_tipi")]
        public string RaporTipi { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("rapor_adi")]
        public string? RaporAdi { get; set; }

        [Required]
        [Column("olusturma_tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Column("donem_baslangic", TypeName = "date")]
        public DateTime? DonemBaslangic { get; set; }

        [Column("donem_bitis", TypeName = "date")]
        public DateTime? DonemBitis { get; set; }

        [Column("parametreler")]
        public string? Parametreler { get; set; }

        [Column("olusturan_personel_id")]
        public int? OlusturanPersonelId { get; set; }

        [Column("rapor_verisi")]
        public string? RaporVerisi { get; set; }

        [Column("indirme_sayisi")]
        public int? IndirmeSayisi { get; set; } = 0;

        [MaxLength(40)]
        [Column("rapor_durumu")]
        public string? RaporDurumu { get; set; } = "Hazır";

        [Column("otomatik_mi")]
        public bool? OtomatikMi { get; set; } = false;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(OlusturanPersonelId))]
        public virtual Personel? OlusturanPersonel { get; set; }
    }

    [Table("KullanimIstatistigi")]
    public class KullanimIstatistigi
    {
        [Key]
        [Column("istatistik_id")]
        public int IstatistikId { get; set; }

        [Required]
        [Column("istatistik_tarihi", TypeName = "date")]
        public DateTime IstatistikTarihi { get; set; } = DateTime.Today;

        [Column("toplam_odunc")]
        public int? ToplamOdunc { get; set; } = 0;

        [Column("toplam_iade")]
        public int? ToplamIade { get; set; } = 0;

        [Column("aktif_kullanici_sayisi")]
        public int? AktifKullaniciSayisi { get; set; } = 0;

        [Column("yeni_kayit_sayisi")]
        public int? YeniKayitSayisi { get; set; } = 0;

        [Column("ortalama_odunc_suresi")]
        public int? OrtalamaOduncSuresi { get; set; } = 0;

        [Column("en_cok_odunc_alan_kitap_id")]
        public int? EnCokOduncAlanKitapId { get; set; }

        [Column("en_aktif_kullanici_id")]
        public int? EnAktifKullaniciId { get; set; }

        [Column("toplam_ceza_miktari", TypeName = "decimal(12,2)")]
        public decimal? ToplamCezaMiktari { get; set; } = 0m;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(EnCokOduncAlanKitapId))]
        public virtual Kitap? EnCokOduncAlanKitap { get; set; }

        [ForeignKey(nameof(EnAktifKullaniciId))]
        public virtual Kullanici? EnAktifKullanici { get; set; }
    }
}
