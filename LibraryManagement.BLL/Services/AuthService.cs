using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.BLL.Services
{
    public class AuthService
    {
        public const string UsernameSettingKey = "sistem_giris_kullanici_adi";
        public const string PasswordHashSettingKey = "sistem_giris_sifre_hash";
        private const string DefaultUsername = "admin";
        private const string DefaultPasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"; // SHA-256("123456")

        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public static string ComputeSha256(string plainText)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText ?? string.Empty));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        public void EnsureDefaultCredentials()
        {
            try
            {
                var repo = _unitOfWork.Repository<SistemAyari>();
                var changed = false;

                if (!repo.Find(a => a.AyarAnahtari == UsernameSettingKey).Any())
                {
                    repo.Add(new SistemAyari
                    {
                        AyarAnahtari = UsernameSettingKey,
                        AyarDegeri = DefaultUsername,
                        Aciklama = "Sistem yönetici giriş kullanıcı adı",
                        AyarTipi = "Güvenlik",
                        GuncellenmeTarihi = DateTime.Now
                    });
                    changed = true;
                }

                if (!repo.Find(a => a.AyarAnahtari == PasswordHashSettingKey).Any())
                {
                    repo.Add(new SistemAyari
                    {
                        AyarAnahtari = PasswordHashSettingKey,
                        AyarDegeri = DefaultPasswordHash,
                        Aciklama = "Sistem yönetici giriş şifresi (SHA-256)",
                        AyarTipi = "Güvenlik",
                        GuncellenmeTarihi = DateTime.Now
                    });
                    changed = true;
                }

                if (changed)
                {
                    _unitOfWork.SaveChanges();
                }
            }
            catch
            {
                // Veritabanı bağlantısı henüz hazır değilse varsayılan kimlik doğrulamaya düşülür
            }
        }

        public string GetCurrentUsername()
        {
            try
            {
                var setting = _unitOfWork.Repository<SistemAyari>()
                    .Find(a => a.AyarAnahtari == UsernameSettingKey)
                    .FirstOrDefault();
                if (setting != null && !string.IsNullOrWhiteSpace(setting.AyarDegeri))
                {
                    return setting.AyarDegeri.Trim();
                }
            }
            catch
            {
                // Fallback to default username
            }
            return DefaultUsername;
        }

        public OperationResult<string> VerifyLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return OperationResult<string>.Fail("Kullanıcı adı ve şifre zorunludur.");
            }

            var inputUser = username.Trim();
            var inputHash = ComputeSha256(password);

            try
            {
                EnsureDefaultCredentials();
                var repo = _unitOfWork.Repository<SistemAyari>();
                var storedUser = repo.Find(a => a.AyarAnahtari == UsernameSettingKey).FirstOrDefault()?.AyarDegeri?.Trim() ?? DefaultUsername;
                var storedHash = repo.Find(a => a.AyarAnahtari == PasswordHashSettingKey).FirstOrDefault()?.AyarDegeri?.Trim() ?? DefaultPasswordHash;

                var ok = string.Equals(inputUser, storedUser, StringComparison.OrdinalIgnoreCase)
                         && string.Equals(inputHash, storedHash, StringComparison.OrdinalIgnoreCase);

                TryLogAuth(ok ? "GirisBasarili" : "GirisBasarisiz",
                    ok ? $"'{storedUser}' kullanıcısı sisteme giriş yaptı." : $"Hatalı giriş denemesi: '{inputUser}'.",
                    ok);

                return ok
                    ? OperationResult<string>.Ok(storedUser, "Giriş başarılı.")
                    : OperationResult<string>.Fail("Kullanıcı adı veya şifre hatalı.");
            }
            catch
            {
                // Veritabanı kapalıysa başlangıç admin/123456 ile girişe izin ver
                if (string.Equals(inputUser, DefaultUsername, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(inputHash, DefaultPasswordHash, StringComparison.OrdinalIgnoreCase))
                {
                    return OperationResult<string>.Ok(DefaultUsername, "Giriş başarılı (çevrimdışı doğrulama).");
                }
                return OperationResult<string>.Fail("Kullanıcı adı veya şifre hatalı.");
            }
        }

        public OperationResult<string> UpdateCredentials(string currentPassword, string newUsername, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
                return OperationResult<string>.Fail("Mevcut şifreyi girmelisiniz.");

            if (string.IsNullOrWhiteSpace(newUsername) || newUsername.Trim().Length < 3)
                return OperationResult<string>.Fail("Yeni kullanıcı adı en az 3 karakter olmalıdır.");

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 4)
                return OperationResult<string>.Fail("Yeni şifre en az 4 karakter olmalıdır.");

            if (newPassword != confirmPassword)
                return OperationResult<string>.Fail("Yeni şifre ve tekrarı eşleşmiyor.");

            try
            {
                EnsureDefaultCredentials();
                var repo = _unitOfWork.Repository<SistemAyari>();
                var userSetting = repo.Find(a => a.AyarAnahtari == UsernameSettingKey).FirstOrDefault();
                var passSetting = repo.Find(a => a.AyarAnahtari == PasswordHashSettingKey).FirstOrDefault();

                var storedHash = passSetting?.AyarDegeri?.Trim() ?? DefaultPasswordHash;
                if (!string.Equals(ComputeSha256(currentPassword), storedHash, StringComparison.OrdinalIgnoreCase))
                {
                    return OperationResult<string>.Fail("Mevcut şifre doğrulanamadı.");
                }

                var trimmedUser = newUsername.Trim();
                var newHash = ComputeSha256(newPassword);

                if (userSetting == null)
                {
                    repo.Add(new SistemAyari
                    {
                        AyarAnahtari = UsernameSettingKey,
                        AyarDegeri = trimmedUser,
                        Aciklama = "Sistem yönetici giriş kullanıcı adı",
                        AyarTipi = "Güvenlik",
                        GuncellenmeTarihi = DateTime.Now
                    });
                }
                else
                {
                    userSetting.AyarDegeri = trimmedUser;
                    userSetting.GuncellenmeTarihi = DateTime.Now;
                    repo.Update(userSetting);
                }

                if (passSetting == null)
                {
                    repo.Add(new SistemAyari
                    {
                        AyarAnahtari = PasswordHashSettingKey,
                        AyarDegeri = newHash,
                        Aciklama = "Sistem yönetici giriş şifresi (SHA-256)",
                        AyarTipi = "Güvenlik",
                        GuncellenmeTarihi = DateTime.Now
                    });
                }
                else
                {
                    passSetting.AyarDegeri = newHash;
                    passSetting.GuncellenmeTarihi = DateTime.Now;
                    repo.Update(passSetting);
                }

                _unitOfWork.SaveChanges();
                TryLogAuth("KimlikBilgisiGuncellendi", $"Giriş kullanıcı adı '{trimmedUser}' ve şifre güncellendi.", true);
                return OperationResult<string>.Ok(trimmedUser, "Kullanıcı adı ve şifre güncellendi.");
            }
            catch (Exception ex)
            {
                return OperationResult<string>.Fail($"Güncelleme hatası: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void TryLogAuth(string tip, string detay, bool basarili)
        {
            try
            {
                _unitOfWork.Repository<IslemLog>().Add(new IslemLog
                {
                    IslemTipi = tip,
                    IslemDetayi = detay,
                    IslemTarihi = DateTime.Now,
                    IpAdresi = "127.0.0.1",
                    TarayiciBilgisi = "WinForms Masaüstü",
                    BasariliMi = basarili,
                    IlgiliTablo = "SistemAyari",
                    OlusturulmaTarihi = DateTime.Now
                });
                _unitOfWork.SaveChanges();
            }
            catch
            {
                // Log kaydı başarısız olursa kimlik doğrulama akışını kesme
            }
        }
    }
}
