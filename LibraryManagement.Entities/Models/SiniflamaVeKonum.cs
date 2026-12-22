using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Entities.Models
{
    [Table("Kategori")]
    public class Kategori
    {
        [Key]
        [Column("kategori_id")]
        public int KategoriId { get; set; }

        [Required, MaxLength(180)]
        [Column("ad")]
        public string Ad { get; set; } = string.Empty;

        [Column("aciklama")]
        public string? Aciklama { get; set; }

        [Column("ust_kategori_id")]
        public int? UstKategoriId { get; set; }

        [MaxLength(30)]
        [Column("siniflama_sistemi")]
        public string? SiniflamaSistemi { get; set; } = "Dewey";

        [MaxLength(40)]
        [Column("siniflama_kodu")]
        public string? SiniflamaKodu { get; set; }

        [MaxLength(12)]
        [Column("renk_kodu")]
        public string? RenkKodu { get; set; }

        [Column("sira_no")]
        public int? SiraNo { get; set; } = 0;

        [MaxLength(40)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(UstKategoriId))]
        public virtual Kategori? UstKategori { get; set; }

        public virtual ICollection<Kategori> AltKategoriler { get; set; } = new List<Kategori>();
        public virtual ICollection<KitapKategori> KitapKategoriler { get; set; } = new List<KitapKategori>();
    }

    [Table("Konu")]
    public class Konu
    {
        [Key]
        [Column("konu_id")]
        public int KonuId { get; set; }

        [Required, MaxLength(180)]
        [Column("konu_adi")]
        public string KonuAdi { get; set; } = string.Empty;

        [MaxLength(40)]
        [Column("konu_kodu")]
        public string? KonuKodu { get; set; }

        [Column("ust_konu_id")]
        public int? UstKonuId { get; set; }

        [Column("aciklama")]
        public string? Aciklama { get; set; }

        [Column("ana_konu_mu")]
        public bool? AnaKonuMu { get; set; } = false;

        [MaxLength(30)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(UstKonuId))]
        public virtual Konu? UstKonu { get; set; }

        public virtual ICollection<Konu> AltKonular { get; set; } = new List<Konu>();
        public virtual ICollection<KitapKonu> KitapKonular { get; set; } = new List<KitapKonu>();
    }

    [Table("AnahtarKelime")]
    public class AnahtarKelime
    {
        [Key]
        [Column("anahtarkelime_id")]
        public int AnahtarKelimeId { get; set; }

        [Required, MaxLength(180)]
        [Column("kelime_metni")]
        public string KelimeMetni { get; set; } = string.Empty;

        [MaxLength(40)]
        [Column("kelime_tipi")]
        public string? KelimeTipi { get; set; }

        [Column("kullanim_sayisi")]
        public int? KullanimSayisi { get; set; } = 0;

        [MaxLength(30)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<KitapAnahtarKelime> KitapAnahtarKelimeler { get; set; } = new List<KitapAnahtarKelime>();
    }

    [Table("Konum")]
    public class Konum
    {
        [Key]
        [Column("konum_id")]
        public int KonumId { get; set; }

        [Required, MaxLength(50)]
        [Column("bina")]
        public string Bina { get; set; } = string.Empty;

        [Column("kat")]
        public int? Kat { get; set; }

        [MaxLength(180)]
        [Column("bolum")]
        public string? Bolum { get; set; }

        [MaxLength(40)]
        [Column("raf_no")]
        public string? RafNo { get; set; }

        [MaxLength(40)]
        [Column("sira_no")]
        public string? SiraNo { get; set; }

        [MaxLength(40)]
        [Column("konum_kodu")]
        public string? KonumKodu { get; set; }

        [Column("konum_tanimi")]
        public string? KonumTanimi { get; set; }

        [Column("kapasite")]
        public int? Kapasite { get; set; } = 100;

        [Column("mevcut_adet")]
        public int? MevcutAdet { get; set; } = 0;

        [MaxLength(40)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<KitapKopyasi> KitapKopyalari { get; set; } = new List<KitapKopyasi>();
    }

    [Table("KitapKategori")]
    public class KitapKategori
    {
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("kategori_id")]
        public int KategoriId { get; set; }

        [MaxLength(40)]
        [Column("siniflama_kodu")]
        public string? SiniflamaKodu { get; set; }

        [Column("ana_kategori_mi")]
        public bool? AnaKategoriMi { get; set; } = false;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(KategoriId))]
        public virtual Kategori Kategori { get; set; } = null!;
    }

    [Table("KitapKonu")]
    public class KitapKonu
    {
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("konu_id")]
        public int KonuId { get; set; }

        [Column("ana_konu_mu")]
        public bool? AnaKonuMu { get; set; } = false;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(KonuId))]
        public virtual Konu Konu { get; set; } = null!;
    }

    [Table("KitapAnahtarKelime")]
    public class KitapAnahtarKelime
    {
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Column("anahtarkelime_id")]
        public int AnahtarKelimeId { get; set; }

        [Column("ilgi_puani")]
        public int? IlgiPuani { get; set; } = 100;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(AnahtarKelimeId))]
        public virtual AnahtarKelime AnahtarKelime { get; set; } = null!;
    }
}
