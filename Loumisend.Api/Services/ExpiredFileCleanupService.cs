namespace Loumisend.Api.Services;

public class ExpiredFileCleanupService : BackgroundService
{
    private readonly ILogger<ExpiredFileCleanupService> _logger;

    public ExpiredFileCleanupService(ILogger<ExpiredFileCleanupService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            _logger.LogInformation("Cleanup running");
        }
    }
}