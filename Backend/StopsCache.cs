using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Backend;

class CacheDbContext(DbContextOptions<CacheDbContext> options) : DbContext(options)
{
    public DbSet<Stop> Stops { get; init; }
}

class Cache(IServiceProvider sp) : IHostedService
{
    private List<Stop> _stops = null!;
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = sp.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CacheDbContext>();
        _stops = await db.Stops.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask; // noop
    }

    public IReadOnlyCollection<Stop> GetStops() => _stops;

    public async Task<AddStopsResult> AddStopsAsync(IEnumerable<Stop> stops)
    {
        var added = new List<Stop>();
        var updated = new List<Stop>();

        await using var scope = sp.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CacheDbContext>();

        await using var tx = await db.Database.BeginTransactionAsync();

        foreach (var s in stops)
        {
            var existing = await db.Stops.FindAsync(s.Id);
            if (existing is null)
            {
                db.Stops.Add(s);
                added.Add(s);
            }
            else if (existing.Name != s.Name)
            {
                db.Stops.Update(s);
                updated.Add(s);
            }
        }

        await db.SaveChangesAsync();
        await tx.CommitAsync();
        if(added.Count > 0 || updated.Count > 0)
            _stops = await db.Stops.AsNoTracking().ToListAsync();
        return new AddStopsResult(added, updated);
    }
}