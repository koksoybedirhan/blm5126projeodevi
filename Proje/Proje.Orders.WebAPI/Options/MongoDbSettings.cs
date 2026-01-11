namespace Proje.Orders.WebAPI.Options;
public sealed record MongoDbSettings
{
    public string ConnectionString { get; init; } = default!;
    public string DatabaseName { get; init; } = default!;
}

