namespace CargoHub.UnitTests.Controllers;

using CargoHub.Controllers;
using CargoHub.Dtos.Warehouses;
using CargoHub.Services.Warehouses;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class LocationControllerTest
{
    private readonly Mock<ILocationService> _service = new();
    private readonly LocationController _controller;

    public LocationControllerTest() => _controller = new LocationController(_service.Object);

    [Fact]
    public async Task GetAll_ReturnsOkWithAllLocations()
    {
        // Arrange
        var all = new List<LocationDTO> { new() { Id = 1 }, new() { Id = 2 } };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(all);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(all, ok.Value);
    }

    [Fact]
    public async Task GetAll_NoData_ReturnsOkWithEmptyList()
    {
        // Arrange
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync([]);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty(Assert.IsType<List<LocationDTO>>(ok.Value));
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkWithLocation()
    {
        // Arrange
        var dto = new LocationDTO { Id = 1 };
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, ok.Value);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((LocationDTO?)null);

        // Act
        var result = await _controller.GetById(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }
}
