namespace CargoHub.IntegrationTests;

using Xunit;

[CollectionDefinition("Integration Tests")]
public class IntegrationTestCollection : ICollectionFixture<CargoHubFixture>
{
}
