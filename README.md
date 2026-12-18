# TodoApp (ASP.NET Core MVC, .NET 8)

## Як запустити:
1. Відкрий `TodoApp.csproj` у Visual Studio 2022.
2. За потреби зміни рядок підключення `DefaultConnection` у файлі `appsettings.json` (за замовчуванням налаштовано під SQL Server LocalDB).
3. Відкрий **Package Manager Console** (`Tools -> NuGet Package Manager -> Package Manager Console`) і виконай:
   ```powershell
   Add-Migration InitTodoApp
   Update-Database
   ```
4. Натисни `F5` для запуску.
