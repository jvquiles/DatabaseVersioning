using DatabaseVersioning.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DatabaseVersionWorker;

public class DatabaseWorker(
    ILogger<DatabaseWorker> logger,
    IServiceScopeFactory serviceScopeFactory)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var databaseContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var migrations = await databaseContext.Database.GetPendingMigrationsAsync(stoppingToken);
            if (migrations.Any())
            {
                logger.LogInformation("Start database migration versions '{versions}'", string.Join(',', migrations));
                await databaseContext.Database.MigrateAsync(stoppingToken);
                logger.LogInformation("Finished database migration");
            }
        }
        catch (Exception ex) 
        {
            logger.LogError("Couldn't migrate database, {message}", ex.Message);
        }
    }
}