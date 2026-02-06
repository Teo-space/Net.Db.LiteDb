using Net.Db.LiteDb.Core.Domain.Entities;
using Net.Db.LiteDb.Infrastructure.Persistence.DbContexts;
using Net.Db.LiteDb.Infrastructure.Persistence.Repositories;

Console.WriteLine("Start");

LiteDbContextOptions options = new LiteDbContextOptions
{
    ConnectionString = @"MyData.db"
};

using AppLiteDbContext dbContext = new AppLiteDbContext(options);

dbContext.OnConfiguring();

using ClientRepository clientRepository = new ClientRepository(dbContext);

Client client = new Client
{
    ClientId = Guid.NewGuid(),
    Name = "Name",
    Phone = "+79871234567",
    Email = "name@gmail.com"
};

clientRepository.Add(client);

using ProductRepository productRepository = new ProductRepository(dbContext);

Product product = new Product
{
    ProductId = Guid.NewGuid(),
    Name = "Product1"
};

productRepository.Add(product);

using OrderRepository orderRepository = new OrderRepository(dbContext);

Order order = new Order
{
    OrderId = Guid.NewGuid(),
    OrderDate = DateTime.Now,

    Client = client,

    Products = new Product[]
    {
        product,
    }
};

orderRepository.Add(order);

Order orderLoaded = orderRepository.Get(order.OrderId);

Console.WriteLine("orderLoaded");
Console.WriteLine(orderLoaded.ToString());

foreach (var p in orderLoaded.Products)
{
    Console.WriteLine(p);
}