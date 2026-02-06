using Net.Db.LiteDb.Core.Domain.Entities;
using Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

namespace Net.Db.LiteDb.Infrastructure.Persistence.Repositories;

public sealed record ClientRepository(AppLiteDbContext AppLiteDbContext) : IDisposable
{
    public void Dispose() => AppLiteDbContext?.Dispose();

    public Client Get(Guid ClientId) => AppLiteDbContext.Clients.FindById(ClientId);

    public void Add(Client client) => AppLiteDbContext.Clients.Insert(client);
    public bool AddOrUpdate(Client client) => AppLiteDbContext.Clients.Upsert(client);
    public bool Update(Client client) => AppLiteDbContext.Clients.Update(client);

    public bool Delete(Guid ClientId) => AppLiteDbContext.Clients.Delete(ClientId);
    public bool Delete(Client client) => AppLiteDbContext.Clients.Delete(client.ClientId);
}
