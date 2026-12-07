using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using SwimTrack.Data.Seeding.Utilities;

namespace SwimTrack.Web.Infrastructure.Extensions;

public static class WebApplicationExtension
{
    public static void UseDefaultRoles(this WebApplication app)
    {
        using IServiceScope serviceScope = app.Services.CreateScope();
        IServiceProvider serviceProvider = serviceScope.ServiceProvider;

        IdentitySeeder.SeedRoles(serviceProvider);
    }

    public static void UseAdminSeeding(this WebApplication app)
    {
        string? adminEmail = app.Configuration.GetValue<string>("IdentitySeed:AdminAccount:Email");
        string? adminPassword = app.Configuration.GetValue<string>("IdentitySeed:AdminAccount:Password");

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            app.Logger.LogWarning("Admin user seeding skipped because admin email or password is not configured.");

            return;
        }

        using IServiceScope serviceScope = app.Services.CreateScope();
        IServiceProvider serviceProvider = serviceScope.ServiceProvider;

        IdentitySeeder.SeedAdminUser(serviceProvider, adminEmail, adminPassword);
    }

    public static void UseUserSeeding(this WebApplication app)
    {
        string? userEmail = app.Configuration.GetValue<string>("IdentitySeed:UserAccount:Email");
        string? userPassword = app.Configuration.GetValue<string>("IdentitySeed:UserAccount:Password");

        if (string.IsNullOrWhiteSpace(userEmail) ||
            string.IsNullOrWhiteSpace(userPassword))
        {
            app.Logger.LogWarning("User seeding skipped because user email or password is not configured.");

            return;
        }

        using IServiceScope serviceScope = app.Services.CreateScope();
        IServiceProvider serviceProvider = serviceScope.ServiceProvider;

        IdentitySeeder.SeedUser(serviceProvider, userEmail, userPassword);
    }
}
