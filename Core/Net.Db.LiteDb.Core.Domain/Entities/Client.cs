using LiteDB;

namespace Net.Db.LiteDb.Core.Domain.Entities;

public sealed record Client
{
    [BsonId]
    public Guid ClientId { get; init; }

    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
}
