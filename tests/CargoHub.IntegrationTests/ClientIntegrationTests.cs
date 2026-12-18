namespace CargoHub.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using Dtos.Clients;
using Xunit;


[Collection("Integration Tests")]
public class ClientIntegrationTests
{
    private readonly HttpClient _client;

    public ClientIntegrationTests(CargoHubFixture fixture) => _client = fixture.Client;

    [Fact]
    public async Task CreateClient_ReturnsCreated()
    {
        var dto = new CreateClientDTO
        {
            Name = "Integration Test",
            Address = "Integration Street",
            City = "Integration",
            ZipCode = "1234AB",
            Province = "South-Integration",
            Country = "Integration",
            ContactName = "Int",
            ContactPhone = "0612345678",
            ContactEmail = "integrasion@test.nl"
        };

        var response = await _client.PostAsJsonAsync("/api/v2/Clients", dto, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ClientDTO>(TestContext.Current.CancellationToken);

        Assert.NotNull(created);
        Assert.Equal(dto.Name, created.Name);

        var get = await _client.GetFromJsonAsync<ClientDTO>($"/api/v2/Clients/{created.Id}", TestContext.Current.CancellationToken);

        Assert.Equivalent(dto, get);
    }
}
