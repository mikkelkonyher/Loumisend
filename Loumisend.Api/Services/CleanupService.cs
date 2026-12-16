using Loumisend.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Loumisend.Api.Services;

public class CleanupService : BackgroundService
{
    private readonly ILogger<CleanupService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;

    public CleanupService(
        ILogger<CleanupService> logger, 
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
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbcontext>();

                await CleanupExpiredFilesAsync(context, stoppingToken);
                await CleanupAbandonedUploadsAsync(context, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cleanup failed");
            }
        }
    }

    private async Task CleanupExpiredFilesAsync(AppDbcontext context, CancellationToken stoppingToken)
    {
        var expiredFiles = await context.StoredFiles
            .Where(f => f.ExpiresAt < DateTime.UtcNow)
            .ToListAsync(stoppingToken);

        foreach (var storedFile in expiredFiles)
        {
            var filePath = Path.Combine(_config["StoredFilesPath"]!, storedFile.Id);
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

    private async Task CleanupAbandonedUploadsAsync(AppDbcontext context, CancellationToken stoppingToken)
    {
        
        var expiryHours = _config.GetValue<int>("PendingUploadExpiryHours", 24);
        var cutoff = DateTime.UtcNow.AddHours(-expiryHours);
        
        var abandonedUploads = await context.PendingUploads
                .Where(p => p.CreatedAt < cutoff)
                .ToListAsync(stoppingToken);
        
        foreach (var pendingUpload in abandonedUploads)
        {
            var chunkDirectory = Path.Combine(_config["ChunkStoragePath"]!, pendingUpload.Id.ToString());
            if (Directory.Exists(chunkDirectory))
            {
                Directory.Delete(chunkDirectory, recursive: true);
            }
        }
        
        context.PendingUploads.RemoveRange(abandonedUploads);
        await context.SaveChangesAsync(stoppingToken);
        
        if (abandonedUploads.Count > 0)
        {
            _logger.LogInformation("Deleted {Count} abandoned uploads", abandonedUploads.Count);
        }
    }
}