using Loumisend.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Loumisend.Api.Services;

public class ExpiredFileCleanupService : BackgroundService
{
    private readonly ILogger<ExpiredFileCleanupService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;

    public ExpiredFileCleanupService(
        ILogger<ExpiredFileCleanupService> logger, 
        IServiceScopeFactory scopeFactory,
        IConfiguration config)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = _config.GetValue<int>("CleanupIntervalMinutes", 60);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMinutes));
        

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {

                using var scope = _scopeFactory.CreateScope(); //Lav et nyt scope
                var context = scope.ServiceProvider.GetRequiredService<AppDbcontext>(); //bed scopet om en AppDbcontext
                var expiredFiles = await context.StoredFiles.Where(f => f.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync(stoppingToken);


                foreach (var storedFile in expiredFiles)
                {
                    var filePath = Path.Combine(_config["StoredFilesPath"], storedFile.Id);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }

                context.StoredFiles.RemoveRange(expiredFiles);
                await context.SaveChangesAsync(stoppingToken);
                if (expiredFiles.Count > 0)
                {
                    _logger.LogInformation("Deleted {Count} expired files", expiredFiles.Count);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cleanup failed");
            }
        }
    }
}