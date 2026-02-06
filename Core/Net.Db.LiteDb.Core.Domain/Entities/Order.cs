using LiteDB;

namespace Net.Db.LiteDb.Core.Domain.Entities;

public sealed record Order
{
    [BsonId]
    public Guid OrderId { get; init; }

    public DateTime OrderDate { get; init; }

    public Client Client { get; init; }

    public IReadOnlyCollection<Product> Products { get; init; }
}
