using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniJira.Api;
using Npgsql;

namespace MiniJira.Tests.Integration;

public class MiniJiraWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _testDatabaseName = $"minijira_test_{Guid.NewGuid():N}";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            var currentConfig = config.Build();
            var baseConnectionString = currentConfig.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is not configured.");

            var csb = new NpgsqlConnectionStringBuilder(baseConnectionString)
            {
                Database = _testDatabaseName
            };

            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = csb.ConnectionString,
                ["Jwt:Issuer"] = "MiniJira.Tests",
                ["Jwt:Audience"] = "MiniJira.Tests",
                ["Jwt:Key"] = "IntegrationTestSuperSecretKey_AtLeast32Bytes!",
                ["Jwt:ExpiryMinutes"] = "60"
            });
        });
    }

    public async Task PromoteToAdminAsync(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Users
            .Where(u => u.Email == normalizedEmail)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.Role, UserRole.Admin));
    }

    public override async ValueTask DisposeAsync()
    {
        NpgsqlConnection.ClearAllPools();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (db.Database.GetDbConnection().Database == _testDatabaseName)
            {
                await db.Database.EnsureDeletedAsync();
            }
        }

        await base.DisposeAsync();
    }
}