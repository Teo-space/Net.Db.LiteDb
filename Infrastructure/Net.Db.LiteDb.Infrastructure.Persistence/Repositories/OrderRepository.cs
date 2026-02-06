using Net.Db.LiteDb.Core.Domain.Entities;
using Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

namespace Net.Db.LiteDb.Infrastructure.Persistence.Repositories;

public sealed record OrderRepository(AppLiteDbContext AppLiteDbContext) : IDisposable
{
    public void Dispose() => AppLiteDbContext?.Dispose();

    public Order Get(Guid OrderId) => AppLiteDbContext
        .Orders
        .Include(x => x.Client)
        .Include(x => x.Products)
        .FindById(OrderId);

    public void Add(Order order) => AppLiteDbContext.Orders.Insert(order);
    public bool AddOrUpdate(Order order) => AppLiteDbContext.Orders.Upsert(order);
    public bool Update(Order order) => AppLiteDbContext.Orders.Update(order);

    public bool Delete(Guid OrderId) => AppLiteDbContext.Orders.Delete(OrderId);
    public bool Delete(Order order) => AppLiteDbContext.Orders.Delete(order.OrderId);
}
