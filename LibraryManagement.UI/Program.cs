using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using LibraryManagement.DAL.Context;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.UI.Forms;

namespace LibraryManagement.UI
{
    internal static class Program
    {
        private static string ReadConnectionString()
        {
            try
            {
                var appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(appSettingsPath))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(appSettingsPath));
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csObj) &&
                        csObj.TryGetProperty("DefaultConnection", out var connEl))
                    {
                        var val = connEl.GetString();
                        if (!string.IsNullOrWhiteSpace(val)) return val;
                    }
                }
            }
            catch
            {
                // Fallback to default connection string
            }
            return LibraryDbContext.DefaultConnectionString;
        }

        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, args) =>
            {
                MessageBox.Show(
                    $"Beklenmeyen bir arayüz hatası oluştu:\n{args.Exception.Message}\n\n{args.Exception.InnerException?.Message}",
                    "Uygulama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    MessageBox.Show(
                        $"Kritik uygulama hatası:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                        "Kritik Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                var connectionString = ReadConnectionString();
                var context = new LibraryDbContext(connectionString);
                try
                {
                    context.Database.EnsureCreated();
                    DatabaseSeeder.SeedIfEmpty(context);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"MySQL sunucusuna (localhost, root, library_db) bağlanılamadı:\n{ex.Message}",
                        "Veritabanı Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                using var unitOfWork = new UnitOfWork(context);
                var authService = new LibraryManagement.BLL.Services.AuthService(unitOfWork);
                authService.EnsureDefaultCredentials();

                using var loginForm = new LoginForm(authService);
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                Application.Run(new MainForm(unitOfWork, loginForm.AuthenticatedUsername));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Uygulama başlatılırken hata oluştu:\n{ex}",
                    "Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
