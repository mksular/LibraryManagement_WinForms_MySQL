using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Entities.Models
{
    [Table("OduncIslem")]
    public class OduncIslem
    {
        [Key]
        [Column("islem_id")]
        public int IslemId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required]
        [Column("kopya_id")]
        public int KopyaId { get; set; }

        [Required]
        [Column("odunc_tarihi")]
        public DateTime OduncTarihi { get; set; } = DateTime.Now;

        [Required]
        [Column("planlanan_iade_tarihi", TypeName = "date")]
        public DateTime PlanlananIadeTarihi { get; set; } = DateTime.Today.AddDays(14);

        [Column("gercek_iade_tarihi")]
        public DateTime? GercekIadeTarihi { get; set; }

        [Column("yenileme_sayisi")]
        public int? YenilemeSayisi { get; set; } = 0;

        [Column("gecikme_cezasi", TypeName = "decimal(18,2)")]
        public decimal? GecikmeCezasi { get; set; } = 0m;

        [MaxLength(40)]
        [Column("islem_durumu")]
        public string? IslemDurumu { get; set; } = "Ödünçte";

        [Required]
        [Column("personel_id")]
        public int PersonelId { get; set; }

        [Column("iade_eden_personel_id")]
        public int? IadeEdenPersonelId { get; set; }

        [Column("odunc_notlari")]
        public string? OduncNotlari { get; set; }

        [Column("iade_notlari")]
        public string? IadeNotlari { get; set; }

        [Column("otomatik_yenileme")]
        public bool? OtomatikYenileme { get; set; } = false;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey(nameof(KopyaId))]
        public virtual KitapKopyasi Kopya { get; set; } = null!;

        [ForeignKey(nameof(PersonelId))]
        public virtual Personel Personel { get; set; } = null!;

        [ForeignKey(nameof(IadeEdenPersonelId))]
        public virtual Personel? IadeEdenPersonel { get; set; }

        public virtual ICollection<Yenileme> Yenilemeler { get; set; } = new List<Yenileme>();
        public virtual ICollection<Ceza> Cezalar { get; set; } = new List<Ceza>();
    }

    [Table("Yenileme")]
    public class Yenileme
    {
        [Key]
        [Column("yenileme_id")]
        public int YenilemeId { get; set; }

        [Required]
        [Column("islem_id")]
        public int IslemId { get; set; }

        [Required]
        [Column("yenileme_tarihi")]
        public DateTime YenilemeTarihi { get; set; } = DateTime.Now;

        [Required]
        [Column("onceki_iade_tarihi", TypeName = "date")]
        public DateTime OncekiIadeTarihi { get; set; }

        [Required]
        [Column("yeni_iade_tarihi", TypeName = "date")]
        public DateTime YeniIadeTarihi { get; set; }

        [MaxLength(40)]
        [Column("yenileme_sebebi")]
        public string? YenilemeSebebi { get; set; }

        [Column("yenileyen_personel_id")]
        public int? YenileyenPersonelId { get; set; }

        [Column("otomatik_mi")]
        public bool? OtomatikMi { get; set; } = false;

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(IslemId))]
        public virtual OduncIslem OduncIslem { get; set; } = null!;

        [ForeignKey(nameof(YenileyenPersonelId))]
        public virtual Personel? YenileyenPersonel { get; set; }
    }

    [Table("Ceza")]
    public class Ceza
    {
        [Key]
        [Column("ceza_id")]
        public int CezaId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Column("islem_id")]
        public int? IslemId { get; set; }

        [Required]
        [Column("ceza_miktari", TypeName = "decimal(18,2)")]
        public decimal CezaMiktari { get; set; }

        [MaxLength(40)]
        [Column("ceza_sebebi")]
        public string? CezaSebebi { get; set; }

        [Required]
        [Column("kesilme_tarihi", TypeName = "date")]
        public DateTime KesilmeTarihi { get; set; } = DateTime.Today;

        [Column("son_odeme_tarihi", TypeName = "date")]
        public DateTime? SonOdemeTarihi { get; set; }

        [Column("odeme_tarihi", TypeName = "date")]
        public DateTime? OdemeTarihi { get; set; }

        [MaxLength(30)]
        [Column("ceza_durumu")]
        public string? CezaDurumu { get; set; } = "Ödenmedi";

        [Column("affedilme_sebebi")]
        public string? AffedilmeSebebi { get; set; }

        [Column("hesaplama_detayi")]
        public string? HesaplamaDetayi { get; set; }

        [Column("guncel_borc", TypeName = "decimal(18,2)")]
        public decimal? GuncelBorc { get; set; }

        [Column("personel_id")]
        public int? PersonelId { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey(nameof(IslemId))]
        public virtual OduncIslem? OduncIslem { get; set; }

        [ForeignKey(nameof(PersonelId))]
        public virtual Personel? Personel { get; set; }

        public virtual ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
    }

    [Table("Odeme")]
    public class Odeme
    {
        [Key]
        [Column("odeme_id")]
        public int OdemeId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required]
        [Column("odeme_tarihi")]
        public DateTime OdemeTarihi { get; set; } = DateTime.Now;

        [Required]
        [Column("odeme_miktari", TypeName = "decimal(18,2)")]
        public decimal OdemeMiktari { get; set; }

        [MaxLength(30)]
        [Column("odeme_yontemi")]
        public string? OdemeYontemi { get; set; } = "Nakit";

        [MaxLength(40)]
        [Column("fis_numarasi")]
        public string? FisNumarasi { get; set; }

        [Column("ilgili_ceza_id")]
        public int? IlgiliCezaId { get; set; }

        [MaxLength(30)]
        [Column("odeme_durumu")]
        public string? OdemeDurumu { get; set; } = "Tamamlandı";

        [MaxLength(180)]
        [Column("banka_adi")]
        public string? BankaAdi { get; set; }

        [MaxLength(40)]
        [Column("hesap_no")]
        public string? HesapNo { get; set; }

        [Column("odeme_notu")]
        public string? OdemeNotu { get; set; }

        [Column("personel_id")]
        public int? PersonelId { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey(nameof(IlgiliCezaId))]
        public virtual Ceza? IlgiliCeza { get; set; }

        [ForeignKey(nameof(PersonelId))]
        public virtual Personel? Personel { get; set; }
    }

    [Table("Rezervasyon")]
    public class Rezervasyon
    {
        [Key]
        [Column("rezervasyon_id")]
        public int RezervasyonId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Required]
        [Column("rezervasyon_tarihi")]
        public DateTime RezervasyonTarihi { get; set; } = DateTime.Now;

        [Column("son_gecerlilik_tarihi", TypeName = "date")]
        public DateTime? SonGecerlilikTarihi { get; set; }

        [Column("oncelik_numarasi")]
        public int? OncelikNumarasi { get; set; } = 1;

        [MaxLength(30)]
        [Column("rezervasyon_durumu")]
        public string? RezervasyonDurumu { get; set; } = "Beklemede";

        [Column("bildirim_gonderim_sayisi")]
        public int? BildirimGonderimSayisi { get; set; } = 0;

        [Column("otomatik_iptal_tarihi")]
        public DateTime? OtomatikIptalTarihi { get; set; }

        [Column("rezervasyon_notu")]
        public string? RezervasyonNotu { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;
    }

    [Table("RezervasyonKuyrugu")]
    public class RezervasyonKuyrugu
    {
        [Key]
        [Column("kuyruk_id")]
        public int KuyrukId { get; set; }

        [Required]
        [Column("kitap_id")]
        public int KitapId { get; set; }

        [Required]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [Required]
        [Column("kuyruk_pozisyonu")]
        public int KuyrukPozisyonu { get; set; }

        [Required]
        [Column("kuyruga_katilma_tarihi")]
        public DateTime KuyrugaKatilmaTarihi { get; set; } = DateTime.Now;

        [Column("tahmini_ulasim_tarihi", TypeName = "date")]
        public DateTime? TahminiUlasimTarihi { get; set; }

        [MaxLength(30)]
        [Column("durum")]
        public string? Durum { get; set; } = "Sırada";

        [Column("iptal_tarihi")]
        public DateTime? IptalTarihi { get; set; }

        [MaxLength(255)]
        [Column("iptal_sebebi")]
        public string? IptalSebebi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KitapId))]
        public virtual Kitap Kitap { get; set; } = null!;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici Kullanici { get; set; } = null!;
    }
}
