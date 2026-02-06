using LiteDB;

namespace Net.Db.LiteDb.Core.Domain.Entities;

public sealed record Product
{
    [BsonId]
    public Guid ProductId { get; init; }
    public string Name { get; init; }
}
