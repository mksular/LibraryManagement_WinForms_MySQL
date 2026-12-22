using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.BLL.Services
{
    public class KitapService : GenericService<Kitap>
    {
        public KitapService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public List<Kitap> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();
            var q = query.Trim().ToLower();
            return Find(k =>
                k.Baslik.ToLower().Contains(q) ||
                (k.Isbn != null && k.Isbn.ToLower().Contains(q)) ||
                (k.Dil != null && k.Dil.ToLower().Contains(q)));
        }

        public override OperationResult<Kitap> Create(Kitap entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Baslik))
                return OperationResult<Kitap>.Fail("Kitap başlığı boş bırakılamaz.");

            if (entity.YayinYili.HasValue && (entity.YayinYili < 1400 || entity.YayinYili > DateTime.Now.Year + 1))
                return OperationResult<Kitap>.Fail("Geçerli bir yayın yılı giriniz.");

            entity.OlusturulmaTarihi ??= DateTime.Now;
            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Create(entity);
        }

        public override OperationResult<Kitap> Update(Kitap entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Baslik))
                return OperationResult<Kitap>.Fail("Kitap başlığı boş bırakılamaz.");

            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Update(entity);
        }

        public OperationResult<Kitap> SaveWithRelations(Kitap entity, int? yazarId, int? kategoriId, int? yayineviId, int? konuId = null, bool isUpdate = false)
        {
            var result = isUpdate ? Update(entity) : Create(entity);
            if (!result.Success || result.Data == null) return result;

            var kitapId = result.Data.KitapId;

            try
            {
                if (yazarId.HasValue && yazarId.Value > 0)
                {
                    var kyRepo = _unitOfWork.Repository<KitapYazar>();
                    var mevcutlar = kyRepo.Find(x => x.KitapId == kitapId).ToList();
                    if (!mevcutlar.Any(x => x.YazarId == yazarId.Value))
                    {
                        var eskiBirincil = mevcutlar.FirstOrDefault(x => x.YazarSirasi == 1);
                        if (eskiBirincil != null)
                        {
                            kyRepo.DeleteById(eskiBirincil.KitapId, eskiBirincil.YazarId);
                        }
                        kyRepo.Add(new KitapYazar
                        {
                            KitapId = kitapId,
                            YazarId = yazarId.Value,
                            YazarSirasi = 1,
                            KatkiTipi = "Yazar",
                            OlusturulmaTarihi = DateTime.Now
                        });
                    }
                }

                if (kategoriId.HasValue && kategoriId.Value > 0)
                {
                    var kkRepo = _unitOfWork.Repository<KitapKategori>();
                    var mevcutlar = kkRepo.Find(x => x.KitapId == kitapId).ToList();
                    if (!mevcutlar.Any(x => x.KategoriId == kategoriId.Value))
                    {
                        var eskiAna = mevcutlar.FirstOrDefault(x => x.AnaKategoriMi == true);
                        if (eskiAna != null)
                        {
                            kkRepo.DeleteById(eskiAna.KitapId, eskiAna.KategoriId);
                        }
                        kkRepo.Add(new KitapKategori
                        {
                            KitapId = kitapId,
                            KategoriId = kategoriId.Value,
                            AnaKategoriMi = true,
                            OlusturulmaTarihi = DateTime.Now
                        });
                    }
                }

                if (yayineviId.HasValue && yayineviId.Value > 0)
                {
                    var kdRepo = _unitOfWork.Repository<KitapDetay>();
                    var detay = kdRepo.Find(x => x.KitapId == kitapId).FirstOrDefault();
                    if (detay == null)
                    {
                        kdRepo.Add(new KitapDetay
                        {
                            KitapId = kitapId,
                            YayineviId = yayineviId.Value,
                            ParaBirimi = "TRY",
                            OlusturulmaTarihi = DateTime.Now,
                            GuncellenmeTarihi = DateTime.Now
                        });
                    }
                    else if (detay.YayineviId != yayineviId.Value)
                    {
                        detay.YayineviId = yayineviId.Value;
                        detay.GuncellenmeTarihi = DateTime.Now;
                        kdRepo.Update(detay);
                    }
                }

                if (konuId.HasValue && konuId.Value > 0)
                {
                    var kkoRepo = _unitOfWork.Repository<KitapKonu>();
                    var mevcutlar = kkoRepo.Find(x => x.KitapId == kitapId).ToList();
                    if (!mevcutlar.Any(x => x.KonuId == konuId.Value))
                    {
                        var eskiAna = mevcutlar.FirstOrDefault(x => x.AnaKonuMu == true);
                        if (eskiAna != null)
                        {
                            kkoRepo.DeleteById(eskiAna.KitapId, eskiAna.KonuId);
                        }
                        kkoRepo.Add(new KitapKonu
                        {
                            KitapId = kitapId,
                            KonuId = konuId.Value,
                            AnaKonuMu = true,
                            OlusturulmaTarihi = DateTime.Now
                        });
                    }
                }

                _unitOfWork.SaveChanges();
                return OperationResult<Kitap>.Ok(result.Data,
                    isUpdate ? "Kitap ve ilişkili yazar/tür/yayınevi bilgileri güncellendi." : "Kitap, yazar, tür ve yayınevi bilgileriyle birlikte eklendi.");
            }
            catch (Exception ex)
            {
                return OperationResult<Kitap>.Fail($"Kitap kaydedildi ancak ilişki kaydında hata oluştu: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }

    public class KullaniciService : GenericService<Kullanici>
    {
        public KullaniciService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public List<Kullanici> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();
            var q = query.Trim().ToLower();
            return Find(u =>
                u.Ad.ToLower().Contains(q) ||
                u.Soyad.ToLower().Contains(q) ||
                u.Eposta.ToLower().Contains(q) ||
                (u.TcKimlikNo != null && u.TcKimlikNo.Contains(q)));
        }

        public override OperationResult<Kullanici> Create(Kullanici entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ad) || string.IsNullOrWhiteSpace(entity.Soyad))
                return OperationResult<Kullanici>.Fail("Ad ve soyad alanları zorunludur.");

            if (string.IsNullOrWhiteSpace(entity.Eposta) || !entity.Eposta.Contains('@'))
                return OperationResult<Kullanici>.Fail("Geçerli bir e-posta adresi giriniz.");

            if (!string.IsNullOrWhiteSpace(entity.TcKimlikNo) && entity.TcKimlikNo.Length != 11)
                return OperationResult<Kullanici>.Fail("TC Kimlik Numarası 11 haneli olmalıdır.");

            if (Find(u => u.Eposta == entity.Eposta).Any())
                return OperationResult<Kullanici>.Fail("Bu e-posta adresi ile kayıtlı bir kullanıcı zaten var.");

            entity.OlusturulmaTarihi ??= DateTime.Now;
            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Create(entity);
        }

        public override OperationResult<Kullanici> Update(Kullanici entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ad) || string.IsNullOrWhiteSpace(entity.Soyad))
                return OperationResult<Kullanici>.Fail("Ad ve soyad alanları zorunludur.");

            entity.GuncellenmeTarihi = DateTime.Now;
            return base.Update(entity);
        }
    }
}
