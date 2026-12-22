using System;
using System.Linq;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.BLL.Services
{
    public class YazarService : GenericService<Yazar>
    {
        public YazarService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Yazar> Create(Yazar entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ad) || string.IsNullOrWhiteSpace(entity.Soyad))
                return OperationResult<Yazar>.Fail("Yazar adı ve soyadı zorunludur.");
            if (string.IsNullOrWhiteSpace(entity.TamAdi))
                entity.TamAdi = $"{entity.Ad.Trim()} {entity.Soyad.Trim()}";
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class YayineviService : GenericService<Yayinevi>
    {
        public YayineviService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Yayinevi> Create(Yayinevi entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ad))
                return OperationResult<Yayinevi>.Fail("Yayınevi adı zorunludur.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class KategoriService : GenericService<Kategori>
    {
        public KategoriService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Kategori> Create(Kategori entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ad))
                return OperationResult<Kategori>.Fail("Kategori adı zorunludur.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class KonuService : GenericService<Konu>
    {
        public KonuService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Konu> Create(Konu entity)
        {
            if (string.IsNullOrWhiteSpace(entity.KonuAdi))
                return OperationResult<Konu>.Fail("Konu adı zorunludur.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class AnahtarKelimeService : GenericService<AnahtarKelime>
    {
        public AnahtarKelimeService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<AnahtarKelime> Create(AnahtarKelime entity)
        {
            if (string.IsNullOrWhiteSpace(entity.KelimeMetni))
                return OperationResult<AnahtarKelime>.Fail("Anahtar kelime metni zorunludur.");
            if (Find(a => a.KelimeMetni == entity.KelimeMetni.Trim()).Any())
                return OperationResult<AnahtarKelime>.Fail("Bu anahtar kelime zaten kayıtlı.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class KonumService : GenericService<Konum>
    {
        public KonumService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<Konum> Create(Konum entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Bina))
                return OperationResult<Konum>.Fail("Bina alanı zorunludur.");
            if (!string.IsNullOrWhiteSpace(entity.KonumKodu) && Find(k => k.KonumKodu == entity.KonumKodu).Any())
                return OperationResult<Konum>.Fail("Bu konum kodu zaten kullanılıyor.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class KitapKopyasiService : GenericService<KitapKopyasi>
    {
        public KitapKopyasiService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<KitapKopyasi> Create(KitapKopyasi entity)
        {
            if (entity.KitapId <= 0)
                return OperationResult<KitapKopyasi>.Fail("Geçerli bir kitap seçiniz.");
            if (string.IsNullOrWhiteSpace(entity.Barkod))
                return OperationResult<KitapKopyasi>.Fail("Barkod alanı zorunludur.");
            if (Find(k => k.Barkod == entity.Barkod.Trim()).Any())
                return OperationResult<KitapKopyasi>.Fail("Bu barkod ile kayıtlı bir kopya zaten mevcut.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            return base.Create(entity);
        }
    }

    public class KitapDetayService : GenericService<KitapDetay>
    {
        public KitapDetayService(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public override OperationResult<KitapDetay> Create(KitapDetay entity)
        {
            if (entity.KitapId <= 0 || entity.YayineviId <= 0)
                return OperationResult<KitapDetay>.Fail("Kitap ve Yayınevi seçimi zorunludur.");
            entity.OlusturulmaTarihi ??= DateTime.Now;
            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Create(entity);
        }

        public override OperationResult<KitapDetay> Update(KitapDetay entity)
        {
            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Update(entity);
        }
    }
}
