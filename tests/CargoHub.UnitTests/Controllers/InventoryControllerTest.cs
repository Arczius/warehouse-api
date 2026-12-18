namespace CargoHub.UnitTests.Controllers;

using CargoHub.Controllers;
using CargoHub.Dtos.Warehouses;
using CargoHub.Services.Warehouses;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class InventoryControllerTest
{
    private readonly Mock<IInventoryService> _service = new();
    private readonly InventoryController _controller;

    public InventoryControllerTest() => _controller = new InventoryController(_service.Object);

    [Fact]
    public async Task GetAll_ReturnsOkWithAllInventories()
    {
        // Arrange
        var all = new List<InventoryDTO>
        {
            new() { ItemId = 1, LocationId = 1 },
            new() { ItemId = 2, LocationId = 1 },
        };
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
        Assert.Empty(Assert.IsType<List<InventoryDTO>>(ok.Value));
    }

    [Fact]
    public async Task GetById_ExistingKey_ReturnsOkWithInventory()
    {
        // Arrange
        var dto = new InventoryDTO { ItemId = 1, LocationId = 2 };
        _service.Setup(s => s.GetByIdAsync(1, 2)).ReturnsAsync(dto);

        // Act
        var result = await _controller.GetById(1, 2);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, ok.Value);
    }

    [Fact]
    public async Task GetById_UnknownKey_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.GetByIdAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync((InventoryDTO?)null);

        // Act
        var result = await _controller.GetById(99, 99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtGetById()
    {
        // Arrange
        var input = new CreateInventoryDTO { ItemId = 1, LocationId = 2 };
        var created = new InventoryDTO { ItemId = 1, LocationId = 2 };
        _service.Setup(s => s.CreateAsync(input)).ReturnsAsync(created);

        // Act
        var result = await _controller.Create(input);

        // Assert
        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(InventoryController.GetById), createdAt.ActionName);
        Assert.Equal(1, createdAt.RouteValues!["itemId"]);
        Assert.Equal(2, createdAt.RouteValues!["locationId"]);
        Assert.Same(created, createdAt.Value);
        _service.Verify(s => s.CreateAsync(input), Times.Once);
    }

    [Fact]
    public async Task Update_ExistingKey_ReturnsNoContent()
    {
        // Arrange
        var input = new UpdateInventoryDTO();
        _service.Setup(s => s.UpdateAsync(1, 2, input)).ReturnsAsync(new InventoryDTO { ItemId = 1, LocationId = 2 });

        // Act
        var result = await _controller.Update(1, 2, input);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.UpdateAsync(1, 2, input), Times.Once);
    }

    [Fact]
    public async Task Update_UnknownKey_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UpdateInventoryDTO>())).ReturnsAsync((InventoryDTO?)null);

        // Act
        var result = await _controller.Update(99, 99, new UpdateInventoryDTO());

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingKey_ReturnsNoContent()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(1, 2)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1, 2);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(1, 2), Times.Once);
    }

    [Fact]
    public async Task Delete_UnknownKey_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(99, 99);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
