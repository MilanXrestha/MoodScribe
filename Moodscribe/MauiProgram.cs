// MauiProgram.cs
using Microsoft.Extensions.Logging;
using Moodscribe.Data;
using Moodscribe.Services;

namespace Moodscribe;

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
        
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Register DbContext
        builder.Services.AddDbContext<AppDbContext>();
        
        // Register Auth State (Singleton for app-wide state)
        builder.Services.AddSingleton<AuthState>();
        
        // Register Services
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        var app = builder.Build();

        // Initialize Database
        InitializeDatabase(app.Services);

        return app;
    }

    private static void InitializeDatabase(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        try
        {
            // Try to access the Users table with new columns
            // This will throw if schema is outdated
            var testQuery = context.Users.FirstOrDefault();
        }
        catch
        {
            // Schema mismatch - delete and recreate
            Console.WriteLine("Database schema outdated. Recreating database...");
            context.Database.EnsureDeleted();
        }
        
        // Ensure database is created with current schema
        context.Database.EnsureCreated();
    }
}