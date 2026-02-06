namespace Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

public sealed record LiteDbContextOptions
{
    public string ConnectionString { get; init; }
}
