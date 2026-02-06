using Net.Db.LiteDb.Core.Domain.Entities;
using Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

namespace Net.Db.LiteDb.Infrastructure.Persistence.Repositories;

public sealed record ProductRepository(AppLiteDbContext AppLiteDbContext) : IDisposable
{
    public void Dispose() => AppLiteDbContext?.Dispose();

    public Product Get(Guid ProductId) => AppLiteDbContext.Products.FindById(ProductId);

    public void Add(Product product) => AppLiteDbContext.Products.Insert(product);
    public bool AddOrUpdate(Product product) => AppLiteDbContext.Products.Upsert(product);
    public bool Update(Product product) => AppLiteDbContext.Products.Update(product);

    public bool Delete(Guid ProductId) => AppLiteDbContext.Products.Delete(ProductId);
    public bool Delete(Product product) => AppLiteDbContext.Products.Delete(product.ProductId);
}
