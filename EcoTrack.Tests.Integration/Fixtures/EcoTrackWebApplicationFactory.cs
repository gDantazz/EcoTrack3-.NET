using EcoTrack.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EcoTrack.Tests.Integration.Fixtures;

/// <summary>
/// Custom WebApplicationFactory that replaces the database with a fresh InMemory database
/// for each test run, ensuring test isolation.
/// </summary>
public class EcoTrackWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"EcoTrackTestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove ALL EcoTrackDbContext-related service registrations
            services.RemoveAll(typeof(DbContextOptions<EcoTrackDbContext>));
            services.RemoveAll(typeof(EcoTrackDbContext));

            // Re-register using InMemory
            services.AddDbContext<EcoTrackDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });
        });

        builder.UseEnvironment("Testing");
    }
}
