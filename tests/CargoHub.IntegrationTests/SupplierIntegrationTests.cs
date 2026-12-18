namespace CargoHub.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using Dtos.Suppliers;
using Xunit;

[Collection("Integration Tests")]
public class SupplierIntegrationTests
{
    private readonly HttpClient _client;

    public SupplierIntegrationTests(CargoHubFixture fixture) => _client = fixture.Client;

    [Fact]
    public async Task CreateClient_ReturnsCreated()
    {
        var dto = new CreateSupplierDTO()
        {
            Code = "integration",
            Name = "Integration Test",
            Address = "Integration Street",
            City = "Integration",
            ZipCode = "1234AB",
            Province = "South-Integration",
            Country = "Integration",
            ContactName = "Int",
            ContactPhone = "0612345678",
            Reference = "integration"
        };

        var response = await _client.PostAsJsonAsync("/api/v2/Suppliers", dto, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<SupplierDTO>(TestContext.Current.CancellationToken);

        Assert.NotNull(created);
        Assert.Equal(dto.Name, created.Name);

        var get = await _client.GetFromJsonAsync<SupplierDTO>($"/api/v2/Suppliers/{created.Id}", TestContext.Current.CancellationToken);

        Assert.Equivalent(dto, get);
    }
}
