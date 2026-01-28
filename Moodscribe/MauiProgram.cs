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
        
        // Register All Services
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IJournalService, JournalService>();
        builder.Services.AddScoped<IMoodService, MoodService>();
        builder.Services.AddScoped<ITagService, TagService>();
        builder.Services.AddScoped<IStreakService, StreakService>();
        builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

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
            // Check if database schema is current
            var canConnect = context.Database.CanConnect();
            
            if (canConnect)
            {
                // Try to query with new schema
                try
                {
                    _ = context.Users.FirstOrDefault();
                    _ = context.Moods.FirstOrDefault();
                }
                catch
                {
                    // Schema mismatch - recreate
                    Console.WriteLine("Database schema outdated. Recreating database...");
                    context.Database.EnsureDeleted();
                    context.Database.EnsureCreated();
                }
            }
            else
            {
                // Database doesn't exist
                context.Database.EnsureCreated();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database initialization error: {ex.Message}");
            // Try to recreate
            try
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }
            catch (Exception innerEx)
            {
                Console.WriteLine($"Failed to recreate database: {innerEx.Message}");
            }
        }
    }
}