using LiteDB;
using Net.Db.LiteDb.Core.Domain.Entities;

namespace Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;

public sealed record AppLiteDbContext(LiteDbContextOptions Options) : LiteDbContext(Options)
{
    public ILiteCollection<Client> Clients => LiteDatabase.GetCollection<Client>(TableNames.Clients);
    public ILiteCollection<Product> Products => LiteDatabase.GetCollection<Product>(TableNames.Products);
    public ILiteCollection<Order> Orders => LiteDatabase.GetCollection<Order>(TableNames.Orders);

    public override void OnConfiguring()
    {
        Orders.EnsureIndex(x => x.Client.ClientId);
    }

    static AppLiteDbContext()
    {
        //BsonMapper.Global.Entity<Order>();

        BsonMapper.Global.Entity<Order>().DbRef(x => x.Client, TableNames.Clients);

        BsonMapper.Global.Entity<Order>().DbRef(x => x.Products, TableNames.Products);
    }
}
