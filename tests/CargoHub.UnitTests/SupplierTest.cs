namespace CargoHub.UnitTests;

using Moq;
using Models.Suppliers;
using Services.Suppliers;
using Dtos.Suppliers;
using Repositories;

public class SupplierTest
{
    [Fact]
    public async Task CreateSupplierAndSupplierExists()
    {
        // Arrange
        var db = new List<Supplier>();
        var suppliers = new Mock<IRepository<Supplier>>();

        suppliers.Setup(r => r.Add(It.IsAny<Supplier>()))
                 .Callback<Supplier>(s =>
                 {
                     s.Id = db.Count + 1;
                     db.Add(s);
                 });

        suppliers.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        suppliers.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                 .ReturnsAsync((int id) => db.FirstOrDefault(s => s.Id == id));

        var service = new SupplierService(suppliers.Object);

        var dto = new CreateSupplierDTO
        {
            Code = "SUP0001",
            Name = "Leverancier BV",
            Address = "Straat 1",
            City = "Rotterdam",
            ZipCode = "1234AB",
            Province = "Zuid-Holland",
            Country = "Nederland",
            ContactName = "Piet",
            ContactPhone = "0612345678",
            Reference = "REF-001",
        };

        // Act
        var created = await service.CreateAsync(dto);
        var found = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Leverancier BV", found.Name);
        Assert.Equal("SUP0001", found.Code);
        Assert.Equal(created.Id, found.Id);
    }

    [Fact]
    public async Task DeleteSupplierAndSupplierIsGone()
    {
        // Arrange
        var db = new List<Supplier>
        {
            new()
            {
                Id = 1,
                Code = "SUP0001",
                Name = "Leverancier BV",
                Address = "Straat 1",
                City = "Rotterdam",
                ZipCode = "1234AB",
                Province = "Zuid-Holland",
                Country = "Nederland",
                ContactName = "Piet",
                ContactPhone = "0612345678",
                Reference = "REF-001",
            },
        };
        var suppliers = new Mock<IRepository<Supplier>>();

        suppliers.Setup(r => r.Delete(It.IsAny<Supplier>()))
                 .Callback<Supplier>(s => db.Remove(s));

        suppliers.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        suppliers.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                 .ReturnsAsync((int id) => db.FirstOrDefault(s => s.Id == id));

        var service = new SupplierService(suppliers.Object);

        // Act
        var deleted = await service.DeleteAsync(1);
        var found = await service.GetByIdAsync(1);

        // Assert
        Assert.True(deleted);
        Assert.Null(found);
        Assert.Empty(db);
    }
}
