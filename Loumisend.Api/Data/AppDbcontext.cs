using Loumisend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Loumisend.Api.Data;

public class AppDbcontext : DbContext
{
    public AppDbcontext(DbContextOptions<AppDbcontext> options)
        : base(options)
    {

    }

    public DbSet<StoredFile> StoredFiles { get; set; }
    public DbSet<PendingUpload>  PendingUploads { get; set; }
}