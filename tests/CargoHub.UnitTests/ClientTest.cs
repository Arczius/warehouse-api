namespace CargoHub.UnitTests;

using Moq;
using Models.Clients;
using Services.Clients;
using Dtos.Clients;
using Repositories;

public class ClientTest
{
    [Fact]
    public async Task CreateClientAndClientExists()
    {
        // Arrange
        var db = new List<Client>();
        var clients = new Mock<IRepository<Client>>();

        clients.Setup(r => r.Add(It.IsAny<Client>()))
               .Callback<Client>(c =>
               {
                   c.Id = db.Count + 1;
                   db.Add(c);
               });

        clients.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        clients.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
               .ReturnsAsync((int id) => db.FirstOrDefault(c => c.Id == id));

        var service = new ClientService(clients.Object);

        var dto = new CreateClientDTO
        {
            Name = "Test BV",
            Address = "Straat 1",
            City = "Rotterdam",
            ZipCode = "1234AB",
            Province = "Zuid-Holland",
            Country = "Nederland",
            ContactName = "Jan",
            ContactPhone = "0612345678",
            ContactEmail = "jan@test.nl",
        };

        // Act
        var created = await service.CreateAsync(dto);
        var found = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Test BV", found.Name);
        Assert.Equal(created.Id, found.Id);
    }

    [Fact]
    public async Task DeleteClientAndClientIsGone()
    {
        // Arrange
        var db = new List<Client>
        {
            new()
            {
                Id = 1,
                Name = "Test BV",
                Address = "Straat 1",
                City = "Rotterdam",
                ZipCode = "1234AB",
                Province = "Zuid-Holland",
                Country = "Nederland",
                ContactName = "Jan",
                ContactPhone = "0612345678",
                ContactEmail = "jan@test.nl",
            },
        };
        var clients = new Mock<IRepository<Client>>();

        clients.Setup(r => r.Delete(It.IsAny<Client>()))
               .Callback<Client>(c => db.Remove(c));

        clients.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        clients.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
               .ReturnsAsync((int id) => db.FirstOrDefault(c => c.Id == id));

        var service = new ClientService(clients.Object);

        // Act
        var deleted = await service.DeleteAsync(1);
        var found = await service.GetByIdAsync(1);

        // Assert
        Assert.True(deleted);
        Assert.Null(found);
        Assert.Empty(db);
    }
}
