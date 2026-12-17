using CargoHub.Security;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CargoHub.Data;

using Models.Auth;
using Models.Orders;
using Models.Warehouses;
using Models.Products;
using Models.Suppliers;
using Models.Transfers;
using Models.Shipments;
using Models.Clients;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ApiEnd> Endpoints => Set<ApiEnd>();
    public DbSet<Access> Accesses => Set<Access>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<ItemGroup> ItemGroups => Set<ItemGroup>();
    public DbSet<ItemLine> ItemLines => Set<ItemLine>();
    public DbSet<ItemType> ItemTypes => Set<ItemType>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<TransferItem> TransferItems => Set<TransferItem>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentItem> ShipmentItems => Set<ShipmentItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiEnd>()
            .HasIndex(e => e.Name)
            .IsUnique(true);

        modelBuilder.Entity<User>()
            .Property(user => user.ApiKey)
            .HasConversion(key => ApiKeyHasher.Hash(key), hash => hash);

        modelBuilder.Entity<Access>()
            .Property(access => access.UserId)
            .HasConversion(key => ApiKeyHasher.Hash(key), hash => hash);

        var encryptedText = new ValueConverter<string, string>(
            plainText => DataEncryptor.Encrypt(plainText),
            encrypted => DataEncryptor.Decrypt(encrypted));

        modelBuilder.Entity<Client>(client =>
        {
            client.Property(c => c.ContactName).HasConversion(encryptedText);
            client.Property(c => c.ContactEmail).HasConversion(encryptedText);
            client.Property(c => c.ContactPhone).HasConversion(encryptedText);
        });

        modelBuilder.Entity<Supplier>(supplier =>
        {
            supplier.Property(s => s.ContactName).HasConversion(encryptedText);
            supplier.Property(s => s.ContactPhone).HasConversion(encryptedText);
        });

        modelBuilder.Entity<Warehouse>(warehouse =>
        {
            warehouse.Property(w => w.ContactName).HasConversion(encryptedText);
            warehouse.Property(w => w.ContactEmail).HasConversion(encryptedText);
            warehouse.Property(w => w.ContactPhone).HasConversion(encryptedText);
        });
    }

}
