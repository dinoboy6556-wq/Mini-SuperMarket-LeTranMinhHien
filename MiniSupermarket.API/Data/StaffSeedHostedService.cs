using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Data;

public sealed class StaffSeedHostedService(IServiceScopeFactory scopeFactory, IConfiguration configuration) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
        await StaffSeeder.SeedAsync(db);
        if (configuration.GetValue<bool>("DemoData:SeedOnStartup", true))
            await DemoDataSeeder.SeedAsync(db, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
