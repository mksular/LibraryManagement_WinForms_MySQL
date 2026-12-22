-- ============================================================================
-- Kütüphane Yönetim Sistemi (Library Management System)
-- Veritabanı: library_db
-- Sunucu     : localhost (Port: 3306)
-- Kullanıcı  : root
-- Şifre      : (Yok)
-- Karakter   : utf8mb4 / utf8mb4_turkish_ci
-- Tablo Sayısı: 31
-- ============================================================================

DROP DATABASE IF EXISTS `library_db`;
CREATE DATABASE `library_db`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

USE `library_db`;

SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------------------------------------------------------
-- 1. Kullanici
-- ----------------------------------------------------------------------------
CREATE TABLE `Kullanici` (
  `kullanici_id`        INT           NOT NULL AUTO_INCREMENT,
  `tc_kimlik_no`        VARCHAR(11)   NULL,
  `ad`                  VARCHAR(50)   NOT NULL,
  `soyad`               VARCHAR(50)   NOT NULL,
  `eposta`              VARCHAR(180)  NOT NULL,
  `telefon`             VARCHAR(15)   NULL,
  `adres`               TEXT          NULL,
  `kullanici_tipi`      VARCHAR(40)   NULL DEFAULT 'Standart Üye',
  `kayit_tarihi`        DATE          NOT NULL,
  `uyelik_bitis_tarihi` DATE          NULL,
  `durum`               VARCHAR(40)   NULL DEFAULT 'Aktif',
  `max_odunc_limit`     INT           NULL DEFAULT 5,
  `kayit_belge_no`      VARCHAR(40)   NULL,
  `dogum_tarihi`        DATE          NULL,
  `cinsiyet`            VARCHAR(20)   NULL,
  `egitim_durumu`       VARCHAR(40)   NULL,
  `calistigi_kurum`     VARCHAR(255)  NULL,
  `unvan`               VARCHAR(50)   NULL,
  `notlar`              TEXT          NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  `guncellenme_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`kullanici_id`),
  UNIQUE KEY `uq_kullanici_eposta` (`eposta`),
  UNIQUE KEY `uq_kullanici_tc` (`tc_kimlik_no`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 2. Personel
-- ----------------------------------------------------------------------------
CREATE TABLE `Personel` (
  `personel_id`         INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT           NULL,
  `personel_no`         VARCHAR(20)   NOT NULL,
  `departman`           VARCHAR(180)  NOT NULL,
  `pozisyon`            VARCHAR(180)  NOT NULL,
  `ise_baslama_tarihi`  DATE          NOT NULL,
  `maas_derecesi`       INT           NULL,
  `amir_id`             INT           NULL,
  `calisma_durumu`      VARCHAR(30)   NULL DEFAULT 'Aktif',
  `gorev_tanimi`        TEXT          NULL,
  `yetki_seviyesi`      VARCHAR(40)   NULL DEFAULT 'Görevli',
  `son_egitim_tarihi`   DATE          NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`personel_id`),
  UNIQUE KEY `uq_personel_no` (`personel_no`),
  KEY `ix_personel_kullanici` (`kullanici_id`),
  KEY `ix_personel_amir` (`amir_id`),
  CONSTRAINT `fk_personel_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_personel_amir`      FOREIGN KEY (`amir_id`)      REFERENCES `Personel` (`personel_id`)  ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 3. Yayinevi
-- ----------------------------------------------------------------------------
CREATE TABLE `Yayinevi` (
  `yayinevi_id`         INT           NOT NULL AUTO_INCREMENT,
  `ad`                  VARCHAR(255)  NOT NULL,
  `kisa_ad`             VARCHAR(100)  NULL,
  `adres`               TEXT          NULL,
  `telefon`             VARCHAR(20)   NULL,
  `eposta`              VARCHAR(180)  NULL,
  `website_url`         VARCHAR(255)  NULL,
  `kurulus_yili`        INT           NULL,
  `yayinevi_tipi`       VARCHAR(40)   NULL,
  `vergi_no`            VARCHAR(40)   NULL,
  `yetkili_kisi`        VARCHAR(180)  NULL,
  `notlar`              TEXT          NULL,
  `durum`               VARCHAR(40)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`yayinevi_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 4. Kitap
-- ----------------------------------------------------------------------------
CREATE TABLE `Kitap` (
  `kitap_id`            INT           NOT NULL AUTO_INCREMENT,
  `isbn`                VARCHAR(35)   NULL,
  `baslik`              VARCHAR(180)  NOT NULL,
  `alt_baslik`          VARCHAR(255)  NULL,
  `orjinal_baslik`      VARCHAR(255)  NULL,
  `baski`               VARCHAR(30)   NULL,
  `yayin_yili`          INT           NULL,
  `sayfa_sayisi`        INT           NULL,
  `dil`                 VARCHAR(30)   NULL DEFAULT 'Türkçe',
  `aciklama`            TEXT          NULL,
  `kapak_resmi_url`     VARCHAR(255)  NULL,
  `ebook_url`           VARCHAR(255)  NULL,
  `telif_durumu`        VARCHAR(40)   NULL,
  `erisim_kisitlamasi`  VARCHAR(40)   NULL DEFAULT 'Açık Erişim',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  `guncellenme_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`kitap_id`),
  KEY `ix_kitap_isbn` (`isbn`),
  KEY `ix_kitap_baslik` (`baslik`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 5. KitapDetay
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapDetay` (
  `detay_id`            INT             NOT NULL AUTO_INCREMENT,
  `kitap_id`            INT             NOT NULL,
  `yayinevi_id`         INT             NOT NULL,
  `yayin_yeri`          VARCHAR(180)    NULL,
  `fiziksel_tanim`      TEXT            NULL,
  `boyutlar`            VARCHAR(30)     NULL,
  `agirlik`             DECIMAL(10,2)   NULL,
  `ek_materyal`         VARCHAR(255)    NULL,
  `seri_bilgisi`        VARCHAR(255)    NULL,
  `seri_sirasi`         INT             NULL,
  `bibliyografik_bilgi` TEXT            NULL,
  `fiyat`               DECIMAL(12,2)   NULL,
  `para_birimi`         VARCHAR(10)     NULL DEFAULT 'TRY',
  `temin_bilgisi`       VARCHAR(180)    NULL,
  `olusturulma_tarihi`  DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  `guncellenme_tarihi`  DATETIME        NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`detay_id`),
  KEY `ix_kitapdetay_kitap` (`kitap_id`),
  KEY `ix_kitapdetay_yayinevi` (`yayinevi_id`),
  CONSTRAINT `fk_kitapdetay_kitap`    FOREIGN KEY (`kitap_id`)    REFERENCES `Kitap` (`kitap_id`)       ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kitapdetay_yayinevi` FOREIGN KEY (`yayinevi_id`) REFERENCES `Yayinevi` (`yayinevi_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 6. Yazar
-- ----------------------------------------------------------------------------
CREATE TABLE `Yazar` (
  `yazar_id`            INT           NOT NULL AUTO_INCREMENT,
  `ad`                  VARCHAR(50)   NOT NULL,
  `soyad`               VARCHAR(50)   NOT NULL,
  `tam_adi`             VARCHAR(151)  NULL,
  `dogum_tarihi`        DATE          NULL,
  `olum_tarihi`         DATE          NULL,
  `dogum_yeri`          VARCHAR(180)  NULL,
  `uyruk`               VARCHAR(40)   NULL,
  `biyografi`           TEXT          NULL,
  `website_url`         VARCHAR(255)  NULL,
  `foto_url`            VARCHAR(255)  NULL,
  `yazar_tipi`          VARCHAR(40)   NULL DEFAULT 'Asıl Yazar',
  `uluslararasi_id`     VARCHAR(180)  NULL,
  `durum`               VARCHAR(30)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`yazar_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 7. Kategori
-- ----------------------------------------------------------------------------
CREATE TABLE `Kategori` (
  `kategori_id`         INT           NOT NULL AUTO_INCREMENT,
  `ad`                  VARCHAR(180)  NOT NULL,
  `aciklama`            TEXT          NULL,
  `ust_kategori_id`     INT           NULL,
  `siniflama_sistemi`   VARCHAR(30)   NULL DEFAULT 'Dewey',
  `siniflama_kodu`      VARCHAR(40)   NULL,
  `renk_kodu`           VARCHAR(12)   NULL,
  `sira_no`             INT           NULL DEFAULT 0,
  `durum`               VARCHAR(40)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kategori_id`),
  KEY `ix_kategori_ust` (`ust_kategori_id`),
  CONSTRAINT `fk_kategori_ust` FOREIGN KEY (`ust_kategori_id`) REFERENCES `Kategori` (`kategori_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 8. Konu
-- ----------------------------------------------------------------------------
CREATE TABLE `Konu` (
  `konu_id`             INT           NOT NULL AUTO_INCREMENT,
  `konu_adi`            VARCHAR(180)  NOT NULL,
  `konu_kodu`           VARCHAR(40)   NULL,
  `ust_konu_id`         INT           NULL,
  `aciklama`            TEXT          NULL,
  `ana_konu_mu`         TINYINT(1)    NULL DEFAULT 0,
  `durum`               VARCHAR(30)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`konu_id`),
  KEY `ix_konu_ust` (`ust_konu_id`),
  CONSTRAINT `fk_konu_ust` FOREIGN KEY (`ust_konu_id`) REFERENCES `Konu` (`konu_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 9. AnahtarKelime
-- ----------------------------------------------------------------------------
CREATE TABLE `AnahtarKelime` (
  `anahtarkelime_id`    INT           NOT NULL AUTO_INCREMENT,
  `kelime_metni`        VARCHAR(180)  NOT NULL,
  `kelime_tipi`         VARCHAR(40)   NULL,
  `kullanim_sayisi`     INT           NULL DEFAULT 0,
  `durum`               VARCHAR(30)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`anahtarkelime_id`),
  UNIQUE KEY `uq_anahtarkelime_metin` (`kelime_metni`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 10. Konum
-- ----------------------------------------------------------------------------
CREATE TABLE `Konum` (
  `konum_id`            INT           NOT NULL AUTO_INCREMENT,
  `bina`                VARCHAR(50)   NOT NULL,
  `kat`                 INT           NULL,
  `bolum`               VARCHAR(180)  NULL,
  `raf_no`              VARCHAR(40)   NULL,
  `sira_no`             VARCHAR(40)   NULL,
  `konum_kodu`          VARCHAR(40)   NULL,
  `konum_tanimi`        TEXT          NULL,
  `kapasite`            INT           NULL DEFAULT 100,
  `mevcut_adet`         INT           NULL DEFAULT 0,
  `durum`               VARCHAR(40)   NULL DEFAULT 'Aktif',
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`konum_id`),
  UNIQUE KEY `uq_konum_kodu` (`konum_kodu`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 11. KitapKopyasi
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapKopyasi` (
  `kopya_id`            INT             NOT NULL AUTO_INCREMENT,
  `kitap_id`            INT             NOT NULL,
  `barkod`              VARCHAR(50)     NOT NULL,
  `edinme_tarihi`       DATE            NULL,
  `edinme_fiyati`       DECIMAL(18,2)   NULL,
  `edinme_yontemi`      VARCHAR(40)     NULL,
  `mevcut_konum_id`     INT             NULL,
  `kopya_durumu`        VARCHAR(30)     NULL DEFAULT 'Mevcut',
  `durum_puani`         INT             NULL DEFAULT 100,
  `son_kontrol_tarihi`  DATE            NULL,
  `notlar`              TEXT            NULL,
  `envanter_no`         VARCHAR(40)     NULL,
  `kutuphane_kodu`      VARCHAR(30)     NULL,
  `temin_eden_kisi`     VARCHAR(180)    NULL,
  `garantisi_var_mi`    TINYINT(1)      NULL DEFAULT 0,
  `son_bakim_tarihi`    DATE            NULL,
  `olusturulma_tarihi`  DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kopya_id`),
  UNIQUE KEY `uq_kopya_barkod` (`barkod`),
  KEY `ix_kopya_kitap` (`kitap_id`),
  KEY `ix_kopya_konum` (`mevcut_konum_id`),
  CONSTRAINT `fk_kopya_kitap` FOREIGN KEY (`kitap_id`)        REFERENCES `Kitap` (`kitap_id`)  ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kopya_konum` FOREIGN KEY (`mevcut_konum_id`) REFERENCES `Konum` (`konum_id`)  ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 12. KitapYazar
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapYazar` (
  `kitap_id`            INT           NOT NULL,
  `yazar_id`            INT           NOT NULL,
  `yazar_sirasi`        INT           NOT NULL DEFAULT 1,
  `katki_tipi`          VARCHAR(30)   NULL DEFAULT 'Yazar',
  `katki_orani`         VARCHAR(40)   NULL,
  `notlar`              TEXT          NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kitap_id`, `yazar_id`),
  KEY `ix_kitapyazar_yazar` (`yazar_id`),
  CONSTRAINT `fk_kitapyazar_kitap` FOREIGN KEY (`kitap_id`) REFERENCES `Kitap` (`kitap_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kitapyazar_yazar` FOREIGN KEY (`yazar_id`) REFERENCES `Yazar` (`yazar_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 13. KitapKategori
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapKategori` (
  `kitap_id`            INT           NOT NULL,
  `kategori_id`         INT           NOT NULL,
  `siniflama_kodu`      VARCHAR(40)   NULL,
  `ana_kategori_mi`     TINYINT(1)    NULL DEFAULT 0,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kitap_id`, `kategori_id`),
  KEY `ix_kitapkategori_kategori` (`kategori_id`),
  CONSTRAINT `fk_kitapkategori_kitap`    FOREIGN KEY (`kitap_id`)    REFERENCES `Kitap` (`kitap_id`)       ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kitapkategori_kategori` FOREIGN KEY (`kategori_id`) REFERENCES `Kategori` (`kategori_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 14. KitapKonu
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapKonu` (
  `kitap_id`            INT         NOT NULL,
  `konu_id`             INT         NOT NULL,
  `ana_konu_mu`         TINYINT(1)  NULL DEFAULT 0,
  `olusturulma_tarihi`  DATETIME    NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kitap_id`, `konu_id`),
  KEY `ix_kitapkonu_konu` (`konu_id`),
  CONSTRAINT `fk_kitapkonu_kitap` FOREIGN KEY (`kitap_id`) REFERENCES `Kitap` (`kitap_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kitapkonu_konu`  FOREIGN KEY (`konu_id`)  REFERENCES `Konu` (`konu_id`)   ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 15. KitapAnahtarKelime
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapAnahtarKelime` (
  `kitap_id`            INT       NOT NULL,
  `anahtarkelime_id`    INT       NOT NULL,
  `ilgi_puani`          INT       NULL DEFAULT 100,
  `olusturulma_tarihi`  DATETIME  NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kitap_id`, `anahtarkelime_id`),
  KEY `ix_kitapanah_kelime` (`anahtarkelime_id`),
  CONSTRAINT `fk_kitapanah_kitap`  FOREIGN KEY (`kitap_id`)         REFERENCES `Kitap` (`kitap_id`)                 ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kitapanah_kelime` FOREIGN KEY (`anahtarkelime_id`) REFERENCES `AnahtarKelime` (`anahtarkelime_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 16. OduncIslem
-- ----------------------------------------------------------------------------
CREATE TABLE `OduncIslem` (
  `islem_id`              INT             NOT NULL AUTO_INCREMENT,
  `kullanici_id`          INT             NOT NULL,
  `kopya_id`              INT             NOT NULL,
  `odunc_tarihi`          DATETIME        NOT NULL,
  `planlanan_iade_tarihi` DATE            NOT NULL,
  `gercek_iade_tarihi`    DATETIME        NULL,
  `yenileme_sayisi`       INT             NULL DEFAULT 0,
  `gecikme_cezasi`        DECIMAL(18,2)   NULL DEFAULT 0.00,
  `islem_durumu`          VARCHAR(40)     NULL DEFAULT 'Ödünçte',
  `personel_id`           INT             NOT NULL,
  `iade_eden_personel_id` INT             NULL,
  `odunc_notlari`         TEXT            NULL,
  `iade_notlari`          TEXT            NULL,
  `otomatik_yenileme`     TINYINT(1)      NULL DEFAULT 0,
  `olusturulma_tarihi`    DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`islem_id`),
  KEY `ix_odunc_kullanici` (`kullanici_id`),
  KEY `ix_odunc_kopya` (`kopya_id`),
  KEY `ix_odunc_personel` (`personel_id`),
  KEY `ix_odunc_iade_personel` (`iade_eden_personel_id`),
  CONSTRAINT `fk_odunc_kullanici`     FOREIGN KEY (`kullanici_id`)          REFERENCES `Kullanici` (`kullanici_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_odunc_kopya`         FOREIGN KEY (`kopya_id`)              REFERENCES `KitapKopyasi` (`kopya_id`)  ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_odunc_personel`      FOREIGN KEY (`personel_id`)           REFERENCES `Personel` (`personel_id`)   ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_odunc_iade_personel` FOREIGN KEY (`iade_eden_personel_id`) REFERENCES `Personel` (`personel_id`)   ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 17. Yenileme
-- ----------------------------------------------------------------------------
CREATE TABLE `Yenileme` (
  `yenileme_id`           INT           NOT NULL AUTO_INCREMENT,
  `islem_id`              INT           NOT NULL,
  `yenileme_tarihi`       DATETIME      NOT NULL,
  `onceki_iade_tarihi`    DATE          NOT NULL,
  `yeni_iade_tarihi`      DATE          NOT NULL,
  `yenileme_sebebi`       VARCHAR(40)   NULL,
  `yenileyen_personel_id` INT           NULL,
  `otomatik_mi`           TINYINT(1)    NULL DEFAULT 0,
  `olusturulma_tarihi`    DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`yenileme_id`),
  KEY `ix_yenileme_islem` (`islem_id`),
  KEY `ix_yenileme_personel` (`yenileyen_personel_id`),
  CONSTRAINT `fk_yenileme_islem`    FOREIGN KEY (`islem_id`)              REFERENCES `OduncIslem` (`islem_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_yenileme_personel` FOREIGN KEY (`yenileyen_personel_id`) REFERENCES `Personel` (`personel_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 18. Ceza
-- ----------------------------------------------------------------------------
CREATE TABLE `Ceza` (
  `ceza_id`             INT             NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT             NOT NULL,
  `islem_id`            INT             NULL,
  `ceza_miktari`        DECIMAL(18,2)   NOT NULL,
  `ceza_sebebi`         VARCHAR(40)     NULL,
  `kesilme_tarihi`      DATE            NOT NULL,
  `son_odeme_tarihi`    DATE            NULL,
  `odeme_tarihi`        DATE            NULL,
  `ceza_durumu`         VARCHAR(30)     NULL DEFAULT 'Ödenmedi',
  `affedilme_sebebi`    TEXT            NULL,
  `hesaplama_detayi`    TEXT            NULL,
  `guncel_borc`         DECIMAL(18,2)   NULL,
  `personel_id`         INT             NULL,
  `olusturulma_tarihi`  DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ceza_id`),
  KEY `ix_ceza_kullanici` (`kullanici_id`),
  KEY `ix_ceza_islem` (`islem_id`),
  KEY `ix_ceza_personel` (`personel_id`),
  CONSTRAINT `fk_ceza_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_ceza_islem`     FOREIGN KEY (`islem_id`)     REFERENCES `OduncIslem` (`islem_id`)  ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_ceza_personel`  FOREIGN KEY (`personel_id`)  REFERENCES `Personel` (`personel_id`)   ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 19. Odeme
-- ----------------------------------------------------------------------------
CREATE TABLE `Odeme` (
  `odeme_id`            INT             NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT             NOT NULL,
  `odeme_tarihi`        DATETIME        NOT NULL,
  `odeme_miktari`       DECIMAL(18,2)   NOT NULL,
  `odeme_yontemi`       VARCHAR(30)     NULL,
  `fis_numarasi`        VARCHAR(40)     NULL,
  `ilgili_ceza_id`      INT             NULL,
  `odeme_durumu`        VARCHAR(30)     NULL DEFAULT 'Tamamlandı',
  `banka_adi`           VARCHAR(180)    NULL,
  `hesap_no`            VARCHAR(40)     NULL,
  `odeme_notu`          TEXT            NULL,
  `personel_id`         INT             NULL,
  `olusturulma_tarihi`  DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`odeme_id`),
  KEY `ix_odeme_kullanici` (`kullanici_id`),
  KEY `ix_odeme_ceza` (`ilgili_ceza_id`),
  KEY `ix_odeme_personel` (`personel_id`),
  CONSTRAINT `fk_odeme_kullanici` FOREIGN KEY (`kullanici_id`)   REFERENCES `Kullanici` (`kullanici_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_odeme_ceza`      FOREIGN KEY (`ilgili_ceza_id`) REFERENCES `Ceza` (`ceza_id`)           ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_odeme_personel`  FOREIGN KEY (`personel_id`)    REFERENCES `Personel` (`personel_id`)   ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 20. Rezervasyon
-- ----------------------------------------------------------------------------
CREATE TABLE `Rezervasyon` (
  `rezervasyon_id`          INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`            INT           NOT NULL,
  `kitap_id`                INT           NOT NULL,
  `rezervasyon_tarihi`      DATETIME      NOT NULL,
  `son_gecerlilik_tarihi`   DATE          NULL,
  `oncelik_numarasi`        INT           NULL DEFAULT 1,
  `rezervasyon_durumu`      VARCHAR(30)   NULL DEFAULT 'Beklemede',
  `bildirim_gonderim_sayisi` INT          NULL DEFAULT 0,
  `otomatik_iptal_tarihi`   DATETIME      NULL,
  `rezervasyon_notu`        TEXT          NULL,
  `olusturulma_tarihi`      DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`rezervasyon_id`),
  KEY `ix_rezervasyon_kullanici` (`kullanici_id`),
  KEY `ix_rezervasyon_kitap` (`kitap_id`),
  CONSTRAINT `fk_rezervasyon_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_rezervasyon_kitap`     FOREIGN KEY (`kitap_id`)     REFERENCES `Kitap` (`kitap_id`)         ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 21. RezervasyonKuyrugu
-- ----------------------------------------------------------------------------
CREATE TABLE `RezervasyonKuyrugu` (
  `kuyruk_id`               INT           NOT NULL AUTO_INCREMENT,
  `kitap_id`                INT           NOT NULL,
  `kullanici_id`            INT           NOT NULL,
  `kuyruk_pozisyonu`        INT           NOT NULL,
  `kuyruga_katilma_tarihi`  DATETIME      NOT NULL,
  `tahmini_ulasim_tarihi`   DATE          NULL,
  `durum`                   VARCHAR(30)   NULL DEFAULT 'Sırada',
  `iptal_tarihi`            DATETIME      NULL,
  `iptal_sebebi`            VARCHAR(255)  NULL,
  `olusturulma_tarihi`      DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`kuyruk_id`),
  KEY `ix_kuyruk_kitap` (`kitap_id`),
  KEY `ix_kuyruk_kullanici` (`kullanici_id`),
  CONSTRAINT `fk_kuyruk_kitap`     FOREIGN KEY (`kitap_id`)     REFERENCES `Kitap` (`kitap_id`)         ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_kuyruk_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 22. KitapIncelemesi
-- ----------------------------------------------------------------------------
CREATE TABLE `KitapIncelemesi` (
  `inceleme_id`           INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`          INT           NOT NULL,
  `kitap_id`              INT           NOT NULL,
  `puan`                  INT           NULL,
  `inceleme_metni`        TEXT          NULL,
  `inceleme_tarihi`       DATETIME      NOT NULL,
  `faydali_oy_sayisi`     INT           NULL DEFAULT 0,
  `inceleme_durumu`       VARCHAR(40)   NULL DEFAULT 'Onaylandı',
  `editor_notu`           TEXT          NULL,
  `son_duzenleme_tarihi`  DATETIME      NULL,
  `olusturulma_tarihi`    DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`inceleme_id`),
  KEY `ix_inceleme_kullanici` (`kullanici_id`),
  KEY `ix_inceleme_kitap` (`kitap_id`),
  CONSTRAINT `fk_inceleme_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_inceleme_kitap`     FOREIGN KEY (`kitap_id`)     REFERENCES `Kitap` (`kitap_id`)         ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 23. OkumaListesi
-- ----------------------------------------------------------------------------
CREATE TABLE `OkumaListesi` (
  `liste_id`            INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT           NOT NULL,
  `liste_adi`           VARCHAR(180)  NOT NULL,
  `aciklama`            TEXT          NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  `durum`               VARCHAR(40)   NULL DEFAULT 'Aktif',
  `gizlilik_ayari`      VARCHAR(40)   NULL DEFAULT 'Özel',
  `kapak_resmi_url`     VARCHAR(255)  NULL,
  PRIMARY KEY (`liste_id`),
  KEY `ix_okumalistesi_kullanici` (`kullanici_id`),
  CONSTRAINT `fk_okumalistesi_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 24. OkumaListesiKitap
-- ----------------------------------------------------------------------------
CREATE TABLE `OkumaListesiKitap` (
  `liste_id`        INT         NOT NULL,
  `kitap_id`        INT         NOT NULL,
  `eklenme_tarihi`  DATETIME    NULL DEFAULT CURRENT_TIMESTAMP,
  `sira_no`         INT         NULL DEFAULT 1,
  `okundu_mu`       TINYINT(1)  NULL DEFAULT 0,
  `okuma_tarihi`    DATETIME    NULL,
  `notlar`          TEXT        NULL,
  PRIMARY KEY (`liste_id`, `kitap_id`),
  KEY `ix_okumalistekitap_kitap` (`kitap_id`),
  CONSTRAINT `fk_okumalistekitap_liste` FOREIGN KEY (`liste_id`) REFERENCES `OkumaListesi` (`liste_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_okumalistekitap_kitap` FOREIGN KEY (`kitap_id`) REFERENCES `Kitap` (`kitap_id`)         ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 25. AramaGecmisi
-- ----------------------------------------------------------------------------
CREATE TABLE `AramaGecmisi` (
  `arama_id`            INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT           NULL,
  `arama_sorgusu`       VARCHAR(255)  NOT NULL,
  `arama_filtreleri`    TEXT          NULL,
  `arama_tarihi`        DATETIME      NOT NULL,
  `sonuc_sayisi`        INT           NULL DEFAULT 0,
  `arama_tipi`          VARCHAR(40)   NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`arama_id`),
  KEY `ix_arama_kullanici` (`kullanici_id`),
  CONSTRAINT `fk_arama_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 26. BildirimSablonu
-- ----------------------------------------------------------------------------
CREATE TABLE `BildirimSablonu` (
  `sablon_id`           INT           NOT NULL AUTO_INCREMENT,
  `sablon_adi`          VARCHAR(180)  NOT NULL,
  `sablon_konu`         VARCHAR(255)  NULL,
  `sablon_icerik`       TEXT          NOT NULL,
  `bildirim_tipi`       VARCHAR(30)   NULL,
  `aktif_mi`            TINYINT(1)    NULL DEFAULT 1,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  `guncellenme_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`sablon_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 27. Bildirim
-- ----------------------------------------------------------------------------
CREATE TABLE `Bildirim` (
  `bildirim_id`         INT           NOT NULL AUTO_INCREMENT,
  `kullanici_id`        INT           NOT NULL,
  `bildirim_tipi`       VARCHAR(40)   NOT NULL,
  `baslik`              VARCHAR(180)  NULL,
  `mesaj`               TEXT          NOT NULL,
  `gonderim_tarihi`     DATETIME      NOT NULL,
  `okunma_tarihi`       DATETIME      NULL,
  `bildirim_kanali`     VARCHAR(30)   NULL DEFAULT 'E-Posta',
  `ilgili_varlik_tipi`  VARCHAR(30)   NULL,
  `ilgili_varlik_id`    INT           NULL,
  `gonderim_durumu`     VARCHAR(40)   NULL DEFAULT 'Gönderildi',
  `hata_mesaji`         TEXT          NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`bildirim_id`),
  KEY `ix_bildirim_kullanici` (`kullanici_id`),
  CONSTRAINT `fk_bildirim_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 28. SistemAyari
-- ----------------------------------------------------------------------------
CREATE TABLE `SistemAyari` (
  `ayar_id`                  INT           NOT NULL AUTO_INCREMENT,
  `ayar_anahtari`            VARCHAR(180)  NOT NULL,
  `ayar_degeri`              TEXT          NULL,
  `aciklama`                 TEXT          NULL,
  `ayar_tipi`                VARCHAR(40)   NULL,
  `guncellenme_tarihi`       DATETIME      NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `guncelleyen_kullanici_id` INT           NULL,
  PRIMARY KEY (`ayar_id`),
  UNIQUE KEY `uq_sistemayari_anahtar` (`ayar_anahtari`),
  KEY `ix_sistemayari_kullanici` (`guncelleyen_kullanici_id`),
  CONSTRAINT `fk_sistemayari_kullanici` FOREIGN KEY (`guncelleyen_kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 29. IslemLog
-- ----------------------------------------------------------------------------
CREATE TABLE `IslemLog` (
  `log_id`              INT           NOT NULL AUTO_INCREMENT,
  `islem_tipi`          VARCHAR(180)  NOT NULL,
  `islem_detayi`        TEXT          NULL,
  `kullanici_id`        INT           NULL,
  `personel_id`         INT           NULL,
  `islem_tarihi`        DATETIME      NOT NULL,
  `ip_adresi`           VARCHAR(45)   NULL,
  `tarayici_bilgisi`    VARCHAR(255)  NULL,
  `basarili_mi`         TINYINT(1)    NULL DEFAULT 1,
  `hata_mesaji`         TEXT          NULL,
  `ilgili_tablo`        VARCHAR(40)   NULL,
  `ilgili_kayit_id`     INT           NULL,
  `olusturulma_tarihi`  DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`log_id`),
  KEY `ix_log_kullanici` (`kullanici_id`),
  KEY `ix_log_personel` (`personel_id`),
  CONSTRAINT `fk_log_kullanici` FOREIGN KEY (`kullanici_id`) REFERENCES `Kullanici` (`kullanici_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_log_personel`  FOREIGN KEY (`personel_id`)  REFERENCES `Personel` (`personel_id`)   ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 30. KutuphaneRaporu
-- ----------------------------------------------------------------------------
CREATE TABLE `KutuphaneRaporu` (
  `rapor_id`             INT           NOT NULL AUTO_INCREMENT,
  `rapor_tipi`           VARCHAR(180)  NOT NULL,
  `rapor_adi`            VARCHAR(255)  NULL,
  `olusturma_tarihi`     DATETIME      NOT NULL,
  `donem_baslangic`      DATE          NULL,
  `donem_bitis`          DATE          NULL,
  `parametreler`         TEXT          NULL,
  `olusturan_personel_id` INT          NULL,
  `rapor_verisi`         TEXT          NULL,
  `indirme_sayisi`       INT           NULL DEFAULT 0,
  `rapor_durumu`         VARCHAR(40)   NULL DEFAULT 'Hazır',
  `otomatik_mi`          TINYINT(1)    NULL DEFAULT 0,
  `olusturulma_tarihi`   DATETIME      NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`rapor_id`),
  KEY `ix_rapor_personel` (`olusturan_personel_id`),
  CONSTRAINT `fk_rapor_personel` FOREIGN KEY (`olusturan_personel_id`) REFERENCES `Personel` (`personel_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

-- ----------------------------------------------------------------------------
-- 31. KullanimIstatistigi
-- ----------------------------------------------------------------------------
CREATE TABLE `KullanimIstatistigi` (
  `istatistik_id`               INT             NOT NULL AUTO_INCREMENT,
  `istatistik_tarihi`           DATE            NOT NULL,
  `toplam_odunc`                INT             NULL DEFAULT 0,
  `toplam_iade`                 INT             NULL DEFAULT 0,
  `aktif_kullanici_sayisi`      INT             NULL DEFAULT 0,
  `yeni_kayit_sayisi`           INT             NULL DEFAULT 0,
  `ortalama_odunc_suresi`       INT             NULL DEFAULT 0,
  `en_cok_odunc_alan_kitap_id`  INT             NULL,
  `en_aktif_kullanici_id`       INT             NULL,
  `toplam_ceza_miktari`         DECIMAL(12,2)   NULL DEFAULT 0.00,
  `olusturulma_tarihi`          DATETIME        NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`istatistik_id`),
  KEY `ix_istatistik_kitap` (`en_cok_odunc_alan_kitap_id`),
  KEY `ix_istatistik_kullanici` (`en_aktif_kullanici_id`),
  CONSTRAINT `fk_istatistik_kitap`     FOREIGN KEY (`en_cok_odunc_alan_kitap_id`) REFERENCES `Kitap` (`kitap_id`)         ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_istatistik_kullanici` FOREIGN KEY (`en_aktif_kullanici_id`)      REFERENCES `Kullanici` (`kullanici_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

SET FOREIGN_KEY_CHECKS = 1;

-- ============================================================================
-- Örnek Başlangıç Verileri (Seed Data)
-- ============================================================================
INSERT INTO `Kullanici` (`tc_kimlik_no`, `ad`, `soyad`, `eposta`, `telefon`, `kullanici_tipi`, `kayit_tarihi`, `durum`, `max_odunc_limit`)
VALUES
  ('11111111110', 'Ahmet', 'Yılmaz', 'ahmet.yilmaz@kutuphane.local', '05321001010', 'Personel', '2024-01-10', 'Aktif', 10),
  ('22222222220', 'Zeynep', 'Demir', 'zeynep.demir@kutuphane.local', '05332002020', 'Öğrenci', '2025-02-15', 'Aktif', 5),
  ('33333333330', 'Mehmet', 'Kaya', 'mehmet.kaya@kutuphane.local', '05443003030', 'Akademisyen', '2025-03-01', 'Aktif', 12);

INSERT INTO `Personel` (`kullanici_id`, `personel_no`, `departman`, `pozisyon`, `ise_baslama_tarihi`, `calisma_durumu`, `yetki_seviyesi`)
VALUES
  (1, 'PRS-001', 'Ödünç ve Danışma', 'Baş Kütüphaneci', '2024-01-10', 'Aktif', 'Yönetici');

INSERT INTO `Yayinevi` (`ad`, `kisa_ad`, `telefon`, `eposta`, `kurulus_yili`, `durum`)
VALUES
  ('Türkiye İş Bankası Kültür Yayınları', 'İş Kültür', '02122523991', 'iletisim@iskultur.com.tr', 1956, 'Aktif'),
  ('Can Yayınları', 'Can', '02122525675', 'info@canyayinlari.com', 1981, 'Aktif');

INSERT INTO `Yazar` (`ad`, `soyad`, `tam_adi`, `uyruk`, `yazar_tipi`, `durum`)
VALUES
  ('Sabahattin', 'Ali', 'Sabahattin Ali', 'T.C.', 'Asıl Yazar', 'Aktif'),
  ('Fyodor', 'Dostoyevski', 'Fyodor Mihayloviç Dostoyevski', 'Rus', 'Asıl Yazar', 'Aktif');

INSERT INTO `Kategori` (`ad`, `siniflama_sistemi`, `siniflama_kodu`, `sira_no`, `durum`)
VALUES
  ('Türk Edebiyatı', 'Dewey', '813', 1, 'Aktif'),
  ('Dünya Klasikleri', 'Dewey', '808', 2, 'Aktif'),
  ('Bilgisayar Bilimleri', 'Dewey', '004', 3, 'Aktif');

INSERT INTO `Konum` (`bina`, `kat`, `bolum`, `raf_no`, `sira_no`, `konum_kodu`, `kapasite`, `mevcut_adet`, `durum`)
VALUES
  ('Merkez Bina', 1, 'Edebiyat Salonu', 'R-104', 'S-02', 'MB-1-R104', 150, 2, 'Aktif'),
  ('Merkez Bina', 2, 'Bilim ve Teknoloji', 'R-201', 'S-01', 'MB-2-R201', 120, 0, 'Aktif');

INSERT INTO `Kitap` (`isbn`, `baslik`, `yayin_yili`, `sayfa_sayisi`, `dil`, `erisim_kisitlamasi`)
VALUES
  ('9789753638029', 'Kürk Mantolu Madonna', 2023, 160, 'Türkçe', 'Açık Erişim'),
  ('9786053609964', 'Suç ve Ceza', 2022, 687, 'Türkçe', 'Açık Erişim');

INSERT INTO `KitapDetay` (`kitap_id`, `yayinevi_id`, `yayin_yeri`, `fiyat`, `para_birimi`)
VALUES
  (1, 1, 'İstanbul', 120.00, 'TRY'),
  (2, 1, 'İstanbul', 240.00, 'TRY');

INSERT INTO `KitapYazar` (`kitap_id`, `yazar_id`, `yazar_sirasi`, `katki_tipi`)
VALUES
  (1, 1, 1, 'Yazar'),
  (2, 2, 1, 'Yazar');

INSERT INTO `KitapKategori` (`kitap_id`, `kategori_id`, `siniflama_kodu`, `ana_kategori_mi`)
VALUES
  (1, 1, '813.42', 1),
  (2, 2, '891.73', 1);

INSERT INTO `KitapKopyasi` (`kitap_id`, `barkod`, `edinme_tarihi`, `edinme_fiyati`, `mevcut_konum_id`, `kopya_durumu`, `envanter_no`)
VALUES
  (1, 'BRK-2025-0001', '2025-01-15', 110.00, 1, 'Ödünçte', 'ENV-1001'),
  (2, 'BRK-2025-0002', '2025-01-20', 220.00, 1, 'Mevcut', 'ENV-1002');

INSERT INTO `OduncIslem` (`kullanici_id`, `kopya_id`, `odunc_tarihi`, `planlanan_iade_tarihi`, `islem_durumu`, `personel_id`)
VALUES
  (2, 1, NOW(), DATE_ADD(CURDATE(), INTERVAL 14 DAY), 'Ödünçte', 1);

INSERT INTO `SistemAyari` (`ayar_anahtari`, `ayar_degeri`, `aciklama`, `ayar_tipi`, `guncelleyen_kullanici_id`)
VALUES
  ('gunluk_gecikme_cezasi_tl', '5.00', 'Gün başına uygulanan gecikme cezası (TL)', 'Finans', 1),
  ('varsayilan_odunc_suresi_gun', '14', 'Standart ödünç süresi (gün)', 'Dolaşım', 1),
  ('sistem_giris_kullanici_adi', 'admin', 'Sistem yönetici giriş kullanıcı adı', 'Güvenlik', 1),
  ('sistem_giris_sifre_hash', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Sistem yönetici giriş şifresi (SHA-256)', 'Güvenlik', 1);
