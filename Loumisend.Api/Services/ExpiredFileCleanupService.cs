using Loumisend.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Loumisend.Api.Services;

public class ExpiredFileCleanupService : BackgroundService
{
    private readonly ILogger<ExpiredFileCleanupService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public ExpiredFileCleanupService(
        ILogger<ExpiredFileCleanupService> logger, 
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope(); //Lav et nyt scope
            var context = scope.ServiceProvider.GetRequiredService<AppDbcontext>(); //bed scoped om en AppDbcontext
            await context.StoredFiles.CountAsync();
            
            var count = await context.StoredFiles.CountAsync(stoppingToken);
            _logger.LogInformation("Cleanup running. {Count} files in database", count);
            
            
        }
    }
}