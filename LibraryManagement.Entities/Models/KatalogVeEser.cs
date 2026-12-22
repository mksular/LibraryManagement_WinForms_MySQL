using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Entities.Models
{
    [Table("Yayinevi")]
    public class Yayinevi
    {
        [Key]
        [Column("yayinevi_id")]
        public int YayineviId { get; set; }

        [Required, MaxLength(255)]
        [Column("ad")]
        public string Ad { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("kisa_ad")]
        public string? KisaAd { get; set; }

        [Column("adres")]
        public string? Adres { get; set; }

        [MaxLength(20)]
        [Column("telefon")]
        public string? Telefon { get; set; }

        [MaxLength(180)]
        [Column("eposta")]
        public string? Eposta { get; set; }

        [MaxLength(255)]
        [Column("website_url")]
        public string? WebsiteUrl { get; set; }

        [Column("kurulus_yili")]
        public int? KurulusYili { get; set; }

        [MaxLength(40)]
        [Column("yayinevi_tipi")]
        public string? YayineviTipi { get; set; }

        [MaxLength(40)]
        [Column("vergi_no")]
        public string? VergiNo { get; set; }

        [MaxLength(180)]
        [Column("yetkili_kisi")]
        public string? YetkiliKisi { get; set; }

        [Column("notlar")]
        public string? Notlar { get; set; }

        [MaxLength(40)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<KitapDetay> KitapDetaylari { get; set; } = new List<KitapDetay>();
    }

    [Table("Kitap")]
    public class Kitap
    {
        [Key]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [MaxLength(35)]
        [Column("isbn")]
        public string? Isbn { get; set; }

        [Required, MaxLength(180)]
        [Column("baslik")]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("alt_baslik")]
        public string? AltBaslik { get; set; }

        [MaxLength(255)]
        [Column("orjinal_baslik")]
        public string? OrjinalBaslik { get; set; }

        [MaxLength(30)]
        [Column("baski")]
        public string? Baski { get; set; }

        [Column("yayin_yili")]
        public int? YayinYili { get; set; }

        [Column("sayfa_sayisi")]
        public int? SayfaSayisi { get; set; }

        [MaxLength(30)]
        [Column("dil")]
        public string? Dil { get; set; } = "Türkçe";

        [Column("aciklama")]
        public string? Aciklama { get; set; }

        [MaxLength(255)]
        [Column("kapak_resmi_url")]
        public string? KapakResmiUrl { get; set; }

        [MaxLength(255)]
        [Column("ebook_url")]
        public string? EbookUrl { get; set; }

        [MaxLength(40)]
        [Column("telif_durumu")]
        public string? TelifDurumu { get; set; }

        [MaxLength(40)]
        [Column("erisim_kisitlamasi")]
        public string? ErisimKisitlamasi { get; set; } = "Açık Erişim";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Column("guncellenme_tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<KitapDetay> Detaylar { get; set; } = new List<KitapDetay>();
        public virtual ICollection<KitapKopyasi> Kopyalar { get; set; } = new List<KitapKopyasi>();
        public virtual ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
        public virtual ICollection<KitapKategori> KitapKategoriler { get; set; } = new List<KitapKategori>();
        public virtual ICollection<KitapKonu> KitapKonular { get; set; } = new List<KitapKonu>();
        public virtual ICollection<KitapAnahtarKelime> KitapAnahtarKelimeler { get; set; } = new List<KitapAnahtarKelime>();
        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
        public virtual ICollection<KitapIncelemesi> Incelemeler { get; set; } = new List<KitapIncelemesi>();
    }

    [Table("KitapDetay")]
    public class KitapDetay
    {
        [Key]
        [Column("detay_id")]
        public int DetayId { get; set; }

        [Required]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Required]
        [Column("yayinevi_id")]
        public int YayineviId { get; set; }

        [MaxLength(180)]
        [Column("yayin_yeri")]
        public string? YayinYeri { get; set; }

        [Column("fiziksel_tanim")]
        public string? FizikselTanim { get; set; }

        [MaxLength(30)]
        [Column("boyutlar")]
        public string? Boyutlar { get; set; }

        [Column("agirlik", TypeName = "decimal(10,2)")]
        public decimal? Agirlik { get; set; }

        [MaxLength(255)]
        [Column("ek_materyal")]
        public string? EkMateryal { get; set; }

        [MaxLength(255)]
        [Column("seri_bilgisi")]
        public string? SeriBilgisi { get; set; }

        [Column("seri_sirasi")]
        public int? SeriSirasi { get; set; }

        [Column("bibliyografik_bilgi")]
        public string? BibliyografikBilgi { get; set; }

        [Column("fiyat", TypeName = "decimal(12,2)")]
        public decimal? Fiyat { get; set; }

        [MaxLength(10)]
        [Column("para_birimi")]
        public string? ParaBirimi { get; set; } = "TRY";

        [MaxLength(180)]
        [Column("temin_bilgisi")]
        public string? TeminBilgisi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Column("guncellenme_tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(YayineviId))]
        public virtual Yayinevi Yayinevi { get; set; } = null!;
    }

    [Table("Yazar")]
    public class Yazar
    {
        [Key]
        [Column("yazar_id")]
        public int YazarId { get; set; }

        [Required, MaxLength(50)]
        [Column("ad")]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Column("soyad")]
        public string Soyad { get; set; } = string.Empty;

        [MaxLength(151)]
        [Column("tam_adi")]
        public string? TamAdi { get; set; }

        [Column("dogum_tarihi", TypeName = "date")]
        public DateTime? DogumTarihi { get; set; }

        [Column("olum_tarihi", TypeName = "date")]
        public DateTime? OlumTarihi { get; set; }

        [MaxLength(180)]
        [Column("dogum_yeri")]
        public string? DogumYeri { get; set; }

        [MaxLength(40)]
        [Column("uyruk")]
        public string? Uyruk { get; set; }

        [Column("biyografi")]
        public string? Biyografi { get; set; }

        [MaxLength(255)]
        [Column("website_url")]
        public string? WebsiteUrl { get; set; }

        [MaxLength(255)]
        [Column("foto_url")]
        public string? FotoUrl { get; set; }

        [MaxLength(40)]
        [Column("yazar_tipi")]
        public string? YazarTipi { get; set; } = "Asıl Yazar";

        [MaxLength(180)]
        [Column("uluslararasi_id")]
        public string? UluslararasiId { get; set; }

        [MaxLength(30)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
    }

    [Table("KitapKopyasi")]
    public class KitapKopyasi
    {
        [Key]
        [Column("kopya_id")]
        public int KopyaId { get; set; }

        [Required]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Required, MaxLength(50)]
        [Column("barkod")]
        public string Barkod { get; set; } = string.Empty;

        [Column("edinme_tarihi", TypeName = "date")]
        public DateTime? EdinmeTarihi { get; set; }

        [Column("edinme_fiyati", TypeName = "decimal(18,2)")]
        public decimal? EdinmeFiyati { get; set; }

        [MaxLength(40)]
        [Column("edinme_yontemi")]
        public string? EdinmeYontemi { get; set; }

        [Column("mevcut_konum_id")]
        public int? MevcutKonumId { get; set; }

        [MaxLength(30)]
        [Column("kopya_durumu")]
        public string? KopyaDurumu { get; set; } = "Mevcut";

        [Column("durum_puani")]
        public int? DurumPuani { get; set; } = 100;

        [Column("son_kontrol_tarihi", TypeName = "date")]
        public DateTime? SonKontrolTarihi { get; set; }

        [Column("notlar")]
        public string? Notlar { get; set; }

        [MaxLength(40)]
        [Column("envanter_no")]
        public string? EnvanterNo { get; set; }

        [MaxLength(30)]
        [Column("kutuphane_kodu")]
        public string? KutuphaneKodu { get; set; }

        [MaxLength(180)]
        [Column("temin_eden_kisi")]
        public string? TeminEdenKisi { get; set; }

        [Column("garantisi_var_mi")]
        public bool? GarantisiVarMi { get; set; } = false;

        [Column("son_bakim_tarihi", TypeName = "date")]
        public DateTime? SonBakimTarihi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(MevcutKonumId))]
        public virtual Konum? MevcutKonum { get; set; }

        public virtual ICollection<OduncIslem> OduncIslemleri { get; set; } = new List<OduncIslem>();
    }

    [Table("KitapYazar")]
    public class KitapYazar
    {
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("yazar_id")]
        public int YazarId { get; set; }

        [Required]
        [Column("yazar_sirasi")]
        public int YazarSirasi { get; set; } = 1;

        [MaxLength(30)]
        [Column("katki_tipi")]
        public string? KatkiTipi { get; set; } = "Yazar";

        [MaxLength(40)]
        [Column("katki_orani")]
        public string? KatkiOrani { get; set; }

        [Column("notlar")]
        public string? Notlar { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(YazarId))]
        public virtual Yazar Yazar { get; set; } = null!;
    }
}
