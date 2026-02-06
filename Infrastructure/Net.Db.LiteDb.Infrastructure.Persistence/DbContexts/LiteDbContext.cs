using LiteDB;

namespace Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

public abstract record LiteDbContext(LiteDbContextOptions Options) : IDisposable
{
    protected readonly LiteDatabase LiteDatabase = new LiteDatabase(Options.ConnectionString);

    public void Dispose() => LiteDatabase?.Dispose();

    public abstract void OnConfiguring();
}
