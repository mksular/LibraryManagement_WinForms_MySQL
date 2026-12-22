using System;
using LibraryManagement.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.DAL.Context
{
    public class LibraryDbContext : DbContext
    {
        public const string DefaultConnectionString =
            "Server=localhost;Port=3306;Database=library_db;Uid=root;Pwd=;CharSet=utf8mb4;";

        private readonly string _connectionString;

        public LibraryDbContext() : this(DefaultConnectionString)
        {
        }

        public LibraryDbContext(string connectionString)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? DefaultConnectionString
                : connectionString;
        }

        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
            _connectionString = DefaultConnectionString;
        }

        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Personel> Personeller => Set<Personel>();
        public DbSet<Yayinevi> Yayinevleri => Set<Yayinevi>();
        public DbSet<Kitap> Kitaplar => Set<Kitap>();
        public DbSet<KitapDetay> KitapDetaylari => Set<KitapDetay>();
        public DbSet<Yazar> Yazarlar => Set<Yazar>();
        public DbSet<Kategori> Kategoriler => Set<Kategori>();
        public DbSet<Konu> Konular => Set<Konu>();
        public DbSet<AnahtarKelime> AnahtarKelimeler => Set<AnahtarKelime>();
        public DbSet<Konum> Konumlar => Set<Konum>();
        public DbSet<KitapKopyasi> KitapKopyalari => Set<KitapKopyasi>();
        public DbSet<KitapYazar> KitapYazarlar => Set<KitapYazar>();
        public DbSet<KitapKategori> KitapKategoriler => Set<KitapKategori>();
        public DbSet<KitapKonu> KitapKonular => Set<KitapKonu>();
        public DbSet<KitapAnahtarKelime> KitapAnahtarKelimeler => Set<KitapAnahtarKelime>();
        public DbSet<OduncIslem> OduncIslemleri => Set<OduncIslem>();
        public DbSet<Yenileme> Yenilemeler => Set<Yenileme>();
        public DbSet<Ceza> Cezalar => Set<Ceza>();
        public DbSet<Odeme> Odemeler => Set<Odeme>();
        public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
        public DbSet<RezervasyonKuyrugu> RezervasyonKuyruklari => Set<RezervasyonKuyrugu>();
        public DbSet<KitapIncelemesi> KitapIncelemeleri => Set<KitapIncelemesi>();
        public DbSet<OkumaListesi> OkumaListeleri => Set<OkumaListesi>();
        public DbSet<OkumaListesiKitap> OkumaListesiKitaplar => Set<OkumaListesiKitap>();
        public DbSet<AramaGecmisi> AramaGecmisleri => Set<AramaGecmisi>();
        public DbSet<BildirimSablonu> BildirimSablonlari => Set<BildirimSablonu>();
        public DbSet<Bildirim> Bildirimler => Set<Bildirim>();
        public DbSet<SistemAyari> SistemAyarlari => Set<SistemAyari>();
        public DbSet<IslemLog> IslemLoglari => Set<IslemLog>();
        public DbSet<KutuphaneRaporu> KutuphaneRaporlari => Set<KutuphaneRaporu>();
        public DbSet<KullanimIstatistigi> KullanimIstatistikleri => Set<KullanimIstatistigi>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    _connectionString,
                    new MySqlServerVersion(new Version(8, 0, 36)),
                    mysqlOptions => mysqlOptions.EnableRetryOnFailure(3));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite Keys
            modelBuilder.Entity<KitapYazar>().HasKey(x => new { x.KitapId, x.YazarId });
            modelBuilder.Entity<KitapKategori>().HasKey(x => new { x.KitapId, x.KategoriId });
            modelBuilder.Entity<KitapKonu>().HasKey(x => new { x.KitapId, x.KonuId });
            modelBuilder.Entity<KitapAnahtarKelime>().HasKey(x => new { x.KitapId, x.AnahtarKelimeId });
            modelBuilder.Entity<OkumaListesiKitap>().HasKey(x => new { x.ListeId, x.KitapId });

            // Unique Indexes
            modelBuilder.Entity<Kullanici>().HasIndex(x => x.Eposta).IsUnique();
            modelBuilder.Entity<Kullanici>().HasIndex(x => x.TcKimlikNo).IsUnique();
            modelBuilder.Entity<Personel>().HasIndex(x => x.PersonelNo).IsUnique();
            modelBuilder.Entity<KitapKopyasi>().HasIndex(x => x.Barkod).IsUnique();
            modelBuilder.Entity<AnahtarKelime>().HasIndex(x => x.KelimeMetni).IsUnique();
            modelBuilder.Entity<Konum>().HasIndex(x => x.KonumKodu).IsUnique();
            modelBuilder.Entity<SistemAyari>().HasIndex(x => x.AyarAnahtari).IsUnique();

            // Self-Referencing Relationships
            modelBuilder.Entity<Personel>()
                .HasOne(p => p.Amir)
                .WithMany(p => p.Astlar)
                .HasForeignKey(p => p.AmirId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Kategori>()
                .HasOne(k => k.UstKategori)
                .WithMany(k => k.AltKategoriler)
                .HasForeignKey(k => k.UstKategoriId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Konu>()
                .HasOne(k => k.UstKonu)
                .WithMany(k => k.AltKonular)
                .HasForeignKey(k => k.UstKonuId)
                .OnDelete(DeleteBehavior.SetNull);

            // Dual Personel FKs on OduncIslem
            modelBuilder.Entity<OduncIslem>()
                .HasOne(o => o.Personel)
                .WithMany()
                .HasForeignKey(o => o.PersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OduncIslem>()
                .HasOne(o => o.IadeEdenPersonel)
                .WithMany()
                .HasForeignKey(o => o.IadeEdenPersonelId)
                .OnDelete(DeleteBehavior.SetNull);

            // Restrict deletes on financial & circulation history
            modelBuilder.Entity<OduncIslem>()
                .HasOne(o => o.Kullanici)
                .WithMany(u => u.OduncIslemleri)
                .HasForeignKey(o => o.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OduncIslem>()
                .HasOne(o => o.Kopya)
                .WithMany(k => k.OduncIslemleri)
                .HasForeignKey(o => o.KopyaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ceza>()
                .HasOne(c => c.Kullanici)
                .WithMany(u => u.Cezalar)
                .HasForeignKey(c => c.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Odeme>()
                .HasOne(o => o.Kullanici)
                .WithMany(u => u.Odemeler)
                .HasForeignKey(o => o.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
