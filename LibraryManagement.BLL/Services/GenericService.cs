using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using LibraryManagement.DAL.Repositories;

namespace LibraryManagement.BLL.Services
{
    public class OperationResult
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;

        public static OperationResult Ok(string message = "İşlem başarıyla tamamlandı.") =>
            new() { Success = true, Message = message };

        public static OperationResult Fail(string message) =>
            new() { Success = false, Message = message };
    }

    public class OperationResult<T> : OperationResult
    {
        public T? Data { get; init; }

        public static OperationResult<T> Ok(T data, string message = "İşlem başarıyla tamamlandı.") =>
            new() { Success = true, Data = data, Message = message };

        public new static OperationResult<T> Fail(string message) =>
            new() { Success = false, Message = message };
    }

    public interface IService<T> where T : class
    {
        List<T> GetAll();
        T? GetById(params object[] keyValues);
        List<T> Find(Expression<Func<T, bool>> predicate);
        OperationResult<T> Create(T entity);
        OperationResult<T> Update(T entity);
        OperationResult Delete(params object[] keyValues);
    }

    public class GenericService<T> : IService<T> where T : class
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IRepository<T> _repository;

        public GenericService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<T>();
        }

        public virtual List<T> GetAll() => _repository.GetAll();

        public virtual T? GetById(params object[] keyValues) => _repository.GetById(keyValues);

        public virtual List<T> Find(Expression<Func<T, bool>> predicate) => _repository.Find(predicate);

        public virtual OperationResult<T> Create(T entity)
        {
            try
            {
                _repository.Add(entity);
                _unitOfWork.SaveChanges();
                return OperationResult<T>.Ok(entity, "Kayıt eklendi.");
            }
            catch (Exception ex)
            {
                return OperationResult<T>.Fail($"Ekleme hatası: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public virtual OperationResult<T> Update(T entity)
        {
            try
            {
                _repository.Update(entity);
                _unitOfWork.SaveChanges();
                return OperationResult<T>.Ok(entity, "Kayıt güncellendi.");
            }
            catch (Exception ex)
            {
                return OperationResult<T>.Fail($"Güncelleme hatası: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public virtual OperationResult Delete(params object[] keyValues)
        {
            try
            {
                if (!_repository.DeleteById(keyValues))
                {
                    return OperationResult.Fail("Silinecek kayıt bulunamadı.");
                }
                _unitOfWork.SaveChanges();
                return OperationResult.Ok("Kayıt silindi.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Silme hatası (ilişkili kayıt olabilir): {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
