# Kütüphane Yönetim Sistemi — Visual Studio 2019 & .NET 9 WinForms (Katmanlı Mimari + EF Core 9 Code First + MySQL)

## Katmanlar
1. **LibraryManagement.Entities**: 31 MySQL tablosunun tamamını temsil eden Entity sınıfları ve DataAnnotation kuralları (`net9.0`, C# 9.0 uyumlu).
2. **LibraryManagement.DAL**: `LibraryDbContext` (Entity Framework Core 9.0 Code First + `Pomelo.EntityFrameworkCore.MySql` 9.0.0), `Repository<T>` ve `UnitOfWork`.
3. **LibraryManagement.BLL**: İş kuralları, doğrulamalar, ödünç/iade/ceza hesaplamaları ve servis katmanı.
4. **LibraryManagement.UI**: Windows Forms masaüstü arayüzü ve CRUD formları (`net9.0-windows`).

## Kurulum ve Çalıştırma
1. Bilgisayarınızda **MySQL Server** (`localhost:3306`, `Uid=root`, `Pwd=`) ve **.NET 9.0 SDK** kurulu olduğundan emin olun.
2. İsteğe bağlı olarak önce `database/library_db.sql` dosyasını MySQL Workbench veya CLI üzerinden çalıştırın:
   ```bash
   mysql -h localhost -u root < database/library_db.sql
   ```
   veya EF Core 9 Code First migration uygulayın:
   ```powershell
   dotnet ef migrations add InitialCreate --project LibraryManagement.DAL --startup-project LibraryManagement.UI
   dotnet ef database update --project LibraryManagement.DAL --startup-project LibraryManagement.UI
   ```
3. **Visual Studio 2019 & .NET 9 Notu**:
   - Çözüm dosyası (`LibraryManagement.sln`) Visual Studio 2019 (`v16`) biçiminde ve tüm C# dosyaları C# 9.0 uyumlu (blok `namespace` ve açık `using`) olarak hazırlanmıştır.
   - Visual Studio 2019 yerleşik IDE aracı resmi olarak en fazla .NET 5'i desteklediği için, .NET 9 SDK ile derleme veya çalıştırma sırasında VS 2019 hedef sürüm uyarısı verirse doğrudan terminalden aşağıdaki komutla çalıştırabilirsiniz:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project LibraryManagement.UI
   ```

4. **VS Code C# Dev Kit (`MSB4062 / System.Runtime, Version=10.0.0.0`) Hatası Çözümü**:
   - Projeyi **VS Code** entegre terminalinde derlerken `Microsoft.NET.ProjectData.Tasks.GetProjectDataCachePathTask` / `System.Runtime, Version=10.0.0.0` hatası alırsanız, bu durum VS Code'daki **C# Dev Kit** eklentisinin (.NET 10 hedefli) terminal ortamına enjekte ettiği ön bellekleme görevlerinden kaynaklanır.
   - Çözümde yer alan `Directory.Build.props` dosyası bunu otomatik devre dışı bırakır; eğer mevcut terminalde hâlâ hata alırsanız komutu aşağıdaki gibi çalıştırın veya PowerShell'de ortam değişkenini kapatın:
   ```powershell
   $env:EnableProjectDataOnBuild = "false"
   dotnet build -p:EnableProjectDataOnBuild=false
   dotnet run --project LibraryManagement.UI -p:EnableProjectDataOnBuild=false
   ```
   - Alternatif olarak VS Code dışından (Windows Terminal / CMD / PowerShell veya Visual Studio) `dotnet build` çalıştırabilirsiniz.

5. **`.NET 9` Başlangıç Çökmesi (`Exited with error code -1073740286` / `0xC0000602`)**:
   - `.NET 9` ile uygulama çalıştırılabilir dosyaları (`apphost`) varsayılan olarak Intel CET (Shadow Stack) uyumluluğu açık derlenir; bazı Windows Server / LTSC sürümlerinde veya hata ayıklama kancalarında bu durum başlangıçta `0xC0000602` (`-1073740286`) hatasına yol açar.
   - `LibraryManagement.UI.csproj` içine `<CETCompat>false</CETCompat>` eklendi; eski önbelleğin temizlenmesi için yeniden çalıştırmadan önce mutlaka `dotnet clean` uygulayın:
   ```powershell
   dotnet clean
   dotnet build
   dotnet run --project LibraryManagement.UI
   ```
