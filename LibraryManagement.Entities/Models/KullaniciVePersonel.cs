using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Entities.Models
{
    [Table("Kullanici")]
    public class Kullanici
    {
        [Key]
        [Column("kullanici_id")]
        public int KullaniciId { get; set; }

        [MaxLength(11)]
        [Column("tc_kimlik_no")]
        public string? TcKimlikNo { get; set; }

        [Required, MaxLength(50)]
        [Column("ad")]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Column("soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required, MaxLength(180)]
        [Column("eposta")]
        public string Eposta { get; set; } = string.Empty;

        [MaxLength(15)]
        [Column("telefon")]
        public string? Telefon { get; set; }

        [Column("adres")]
        public string? Adres { get; set; }

        [MaxLength(40)]
        [Column("kullanici_tipi")]
        public string? KullaniciTipi { get; set; } = "Standart Üye";

        [Required]
        [Column("kayit_tarihi", TypeName = "date")]
        public DateTime KayitTarihi { get; set; } = DateTime.Today;

        [Column("uyelik_bitis_tarihi", TypeName = "date")]
        public DateTime? UyelikBitisTarihi { get; set; }

        [MaxLength(40)]
        [Column("durum")]
        public string? Durum { get; set; } = "Aktif";

        [Column("max_odunc_limit")]
        public int? MaxOduncLimit { get; set; } = 5;

        [MaxLength(40)]
        [Column("kayit_belge_no")]
        public string? KayitBelgeNo { get; set; }

        [Column("dogum_tarihi", TypeName = "date")]
        public DateTime? DogumTarihi { get; set; }

        [MaxLength(20)]
        [Column("cinsiyet")]
        public string? Cinsiyet { get; set; }

        [MaxLength(40)]
        [Column("egitim_durumu")]
        public string? EgitimDurumu { get; set; }

        [MaxLength(255)]
        [Column("calistigi_kurum")]
        public string? CalistigiKurum { get; set; }

        [MaxLength(50)]
        [Column("unvan")]
        public string? Unvan { get; set; }

        [Column("notlar")]
        public string? Notlar { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Column("guncellenme_tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;

        public virtual ICollection<Personel> Personeller { get; set; } = new List<Personel>();
        public virtual ICollection<OduncIslem> OduncIslemleri { get; set; } = new List<OduncIslem>();
        public virtual ICollection<Ceza> Cezalar { get; set; } = new List<Ceza>();
        public virtual ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
        public virtual ICollection<RezervasyonKuyrugu> RezervasyonKuyruklari { get; set; } = new List<RezervasyonKuyrugu>();
        public virtual ICollection<KitapIncelemesi> KitapIncelemeleri { get; set; } = new List<KitapIncelemesi>();
        public virtual ICollection<OkumaListesi> OkumaListeleri { get; set; } = new List<OkumaListesi>();
        public virtual ICollection<AramaGecmisi> AramaGecmisleri { get; set; } = new List<AramaGecmisi>();
        public virtual ICollection<Bildirim> Bildirimler { get; set; } = new List<Bildirim>();
        public virtual ICollection<IslemLog> IslemLoglari { get; set; } = new List<IslemLog>();
    }

    [Table("Personel")]
    public class Personel
    {
        [Key]
        [Column("personel_id")]
        public int PersonelId { get; set; }

        [Column("kullanici_id")]
        public int? KullaniciId { get; set; }

        [Required, MaxLength(20)]
        [Column("personel_no")]
        public string PersonelNo { get; set; } = string.Empty;

        [Required, MaxLength(180)]
        [Column("departman")]
        public string Departman { get; set; } = string.Empty;

        [Required, MaxLength(180)]
        [Column("pozisyon")]
        public string Pozisyon { get; set; } = string.Empty;

        [Required]
        [Column("ise_baslama_tarihi", TypeName = "date")]
        public DateTime IseBaslamaTarihi { get; set; } = DateTime.Today;

        [Column("maas_derecesi")]
        public int? MaasDerecesi { get; set; }

        [Column("amir_id")]
        public int? AmirId { get; set; }

        [MaxLength(30)]
        [Column("calisma_durumu")]
        public string? CalismaDurumu { get; set; } = "Aktif";

        [Column("gorev_tanimi")]
        public string? GorevTanimi { get; set; }

        [MaxLength(40)]
        [Column("yetki_seviyesi")]
        public string? YetkiSeviyesi { get; set; } = "Görevli";

        [Column("son_egitim_tarihi", TypeName = "date")]
        public DateTime? SonEgitimTarihi { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime? OlusturulmaTarihi { get; set; } = DateTime.Now;

        [ForeignKey(nameof(KullaniciId))]
        public virtual Kullanici? Kullanici { get; set; }

        [ForeignKey(nameof(AmirId))]
        public virtual Personel? Amir { get; set; }

        public virtual ICollection<Personel> Astlar { get; set; } = new List<Personel>();
    }
}
