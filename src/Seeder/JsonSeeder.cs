namespace CargoHub.Seeder;

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Models.Auth;
using Models.Clients;
using Models.Suppliers;
using Models.Warehouses;
using Models.Products;
using Models.Orders;
using Models.Shipments;
using Models.Transfers;
using Data;

public static class JsonSeeder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers =
            {
                typeInfo =>
                {
                    if(typeInfo.Kind != JsonTypeInfoKind.Object) return;

                    var idProperty = typeInfo.Properties.FirstOrDefault(p => p.Name == "id");

                    if (idProperty is not null)
                    {
                        typeInfo.Properties.Remove(idProperty);
                    }
                }
            }
        }
    };

    private record Permission(bool Get, bool Post, bool Put, bool Delete);

    private record ApiKeyEntry(string ApiKey, string App, Dictionary<string, Permission> EndpointAccess);

    public static async Task SeedAsync(AppDbContext db, string directory)
    {
        await SeedApiKeysAsync(db, directory);
        await SeedWarehouseAsync(db, directory);
    }

    public static async Task SeedApiKeysAsync(AppDbContext db, string directory)
    {
        if (await db.Set<User>().AnyAsync()) return;

        await using var transaction = await db.Database.BeginTransactionAsync();

        var json = await File.ReadAllTextAsync(Path.Combine(directory, "user.json"));
        var apiKeys = JsonSerializer.Deserialize<List<ApiKeyEntry>>(json, Options)!;

        db.AddRange(apiKeys.Select(entry => new User { ApiKey = entry.ApiKey, App = entry.App }));

        var endpointNames = apiKeys
            .SelectMany(entry => entry.EndpointAccess.Keys)
            .Distinct()
            .ToList();
        db.AddRange(endpointNames.Select(n => new ApiEnd { Name = n }));
        await db.SaveChangesAsync();

        var endpointIds = await db.Set<ApiEnd>().ToDictionaryAsync(apiEnd => apiEnd.Name, apiEnd => apiEnd.Id);

        var access = apiKeys.SelectMany(entry => entry.EndpointAccess.Select(kvp => new Access
        {
            UserId = entry.ApiKey,
            ApiEndId = endpointIds[kvp.Key],
            CanGet = kvp.Value.Get,
            CanPost = kvp.Value.Post,
            CanPut = kvp.Value.Put,
            CanDelete = kvp.Value.Delete
        }));
        db.AddRange(access);

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await transaction.CommitAsync();
    }
    public static async Task SeedWarehouseAsync(AppDbContext db, string directory)
    {
        if (await db.Set<Client>().AnyAsync()) return;

        await using var transaction = await db.Database.BeginTransactionAsync();

        await Load<Client>(db, directory, "client");
        await Load<Supplier>(db, directory, "supplier");
        await Load<Warehouse>(db, directory, "warehouse");
        await Load<ItemLine>(db, directory, "item_line");
        await Load<ItemGroup>(db, directory, "item_group");
        await Load<ItemType>(db, directory, "item_type");
        await Load<Item>(db, directory, "item");
        await Load<Location>(db, directory, "location");
        await Load<Inventory>(db, directory, "inventory");
        await Load<Order>(db, directory, "order");
        await Load<OrderItem>(db, directory, "order_item");
        await Load<Shipment>(db, directory, "shipment");
        await Load<ShipmentItem>(db, directory, "shipment_item");
        await Load<Transfer>(db, directory, "transfer");
        await Load<TransferItem>(db, directory, "transfer_item");

        await transaction.CommitAsync();
    }

    private static async Task Load<T>(AppDbContext db, string directory, string name) where T : class
    {
        var json = await File.ReadAllTextAsync(Path.Combine(directory, name + ".json"));
        json = json.Replace("\"phone_number\"", "\"contact_phone\"").Replace("\"customer_po_number\"", "\"order_number\"");
        db.AddRange(JsonSerializer.Deserialize<List<T>>(json, Options)!);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }
}
