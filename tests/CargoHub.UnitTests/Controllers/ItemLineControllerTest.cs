namespace CargoHub.UnitTests.Controllers;

using CargoHub.Controllers;
using CargoHub.Dtos.Products;
using CargoHub.Services.Products;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class ItemLineControllerTest
{
    private readonly Mock<IItemLineService> _service = new();
    private readonly ItemLineController _controller;

    public ItemLineControllerTest() => _controller = new ItemLineController(_service.Object);

    [Fact]
    public async Task GetAll_ReturnsOkWithAllItemLines()
    {
        // Arrange
        var all = new List<ItemLineDTO> { new() { Id = 1 }, new() { Id = 2 } };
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
        Assert.Empty(Assert.IsType<List<ItemLineDTO>>(ok.Value));
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkWithItemLine()
    {
        // Arrange
        var dto = new ItemLineDTO { Id = 1 };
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
        _service.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((ItemLineDTO?)null);

        // Act
        var result = await _controller.GetById(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtGetById()
    {
        // Arrange
        var input = new CreateItemLineDTO();
        var created = new ItemLineDTO { Id = 5 };
        _service.Setup(s => s.CreateAsync(input)).ReturnsAsync(created);

        // Act
        var result = await _controller.Create(input);

        // Assert
        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ItemLineController.GetById), createdAt.ActionName);
        Assert.Equal(5, createdAt.RouteValues!["id"]);
        Assert.Same(created, createdAt.Value);
        _service.Verify(s => s.CreateAsync(input), Times.Once);
    }

    [Fact]
    public async Task Update_ExistingId_ReturnsNoContent()
    {
        // Arrange
        var input = new UpdateItemLineDTO();
        _service.Setup(s => s.UpdateAsync(1, input)).ReturnsAsync(new ItemLineDTO { Id = 1 });

        // Act
        var result = await _controller.Update(1, input);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.UpdateAsync(1, input), Times.Once);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateItemLineDTO>())).ReturnsAsync((ItemLineDTO?)null);

        // Act
        var result = await _controller.Update(99, new UpdateItemLineDTO());

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(It.IsAny<int>())).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(99);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
