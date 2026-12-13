namespace CargoHub.Seeder;

using System.Text.Json;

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
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static async Task SeedAsync(AppDbContext db, string directory)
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
        Console.WriteLine("[SEED] ALL DATA SEEDED SUCCESSFULLY");
    }
}
