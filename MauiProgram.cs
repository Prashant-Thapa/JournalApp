using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Services;

namespace MauiApp1;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		// Configure SQLite Database
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
		builder.Services.AddDbContext<JournalDbContext>(options =>
			options.UseSqlite($"Data Source={dbPath}"));

		// Register Services
		builder.Services.AddSingleton<AuthStateService>(); // Singleton for auth state
		builder.Services.AddScoped<DatabaseInitializer>();
		builder.Services.AddScoped<IStreakService, StreakService>();
		builder.Services.AddScoped<IJournalService, JournalService>();
		builder.Services.AddScoped<IMoodService, MoodService>();
		builder.Services.AddScoped<ITagService, TagService>();
		builder.Services.AddScoped<IAuthService, AuthService>();
		builder.Services.AddScoped<ISettingsService, SettingsService>();
		builder.Services.AddScoped<IExportService, ExportService>();
		builder.Services.AddSingleton<PdfExportService>();


#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
		builder.Logging.SetMinimumLevel(LogLevel.Debug);
		// Optional console logging for VS Code terminal. To enable, add the Microsoft.Extensions.Logging.Console NuGet package:
		// dotnet add package Microsoft.Extensions.Logging.Console
		// Then you can uncomment the following line:
		// builder.Logging.AddConsole();

#endif

		var app = builder.Build();

		// Initialize database
		try
		{
			Task.Run(async () =>
			{
				using var scope = app.Services.CreateScope();
				var dbContext = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
				await dbContext.Database.EnsureCreatedAsync();
				
				var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
				await initializer.InitializeAsync();
			}).Wait();
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"FATAL: Database initialization failed: {ex.Message}");
			System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
		}

		return app;
	}
}
