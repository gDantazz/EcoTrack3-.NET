using EcoTrack.Application.Dtos;
using EcoTrack.Application.Services;
using EcoTrack.Domain.Entities;
using EcoTrack.Domain.Repositories;
using EcoTrack.Tests.Unit.Fixtures;
using FluentAssertions;
using Moq;
using Xunit;

namespace EcoTrack.Tests.Unit.Application;

/// <summary>
/// Unit tests for the ProductService class.
/// All tests follow the AAA (Arrange, Act, Assert) pattern.
/// Uses Moq to mock IProductRepository.
/// </summary>
public class ProductServiceTests : IClassFixture<ProductFixture>
{
    private readonly Mock<IProductRepository> _repoMock;
    private readonly ProductService _service;
    private readonly ProductFixture _fixture;

    public ProductServiceTests(ProductFixture fixture)
    {
        _fixture = fixture;
        _repoMock = new Mock<IProductRepository>();
        _service = new ProductService(_repoMock.Object);
    }

    // ───────────────────────────────────────────────
    // GetAsync
    // ───────────────────────────────────────────────

    [Fact]
    public async Task GetAsync_ExistingId_ShouldReturnProductDto()
    {
        // Arrange
        var product = _fixture.ValidProduct;
        _repoMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _service.GetAsync(product.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(product.Id);
        result.Name.Should().Be(product.Name);
        result.Category.Should().Be(product.Category);
        result.CaloriesPer100g.Should().Be(product.CaloriesPer100g);
        result.Co2PerUnit.Should().Be(product.Co2PerUnit);
        result.Barcode.Should().Be(product.Barcode);
    }

    [Fact]
    public async Task GetAsync_NonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();
        _repoMock
            .Setup(r => r.GetByIdAsync(nonExistingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _service.GetAsync(nonExistingId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    // ───────────────────────────────────────────────
    // CreateAsync
    // ───────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidRequest_ShouldReturnNewGuid()
    {
        // Arrange
        var request = new CreateProductRequest(
            "Maçã Fuji", "Frutas", 52.0m, 0.3m, "7890000000099");
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _repoMock.Verify(
            r => r.AddAsync(It.Is<Product>(p =>
                p.Name == "Maçã Fuji" &&
                p.Category == "Frutas"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ShouldCallRepositoryAdd()
    {
        // Arrange
        var request = new CreateProductRequest("Banana", "Frutas", null, null, null);
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.CreateAsync(request, CancellationToken.None);

        // Assert
        _repoMock.Verify(
            r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ───────────────────────────────────────────────
    // UpdateAsync
    // ───────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingId_ShouldCallRepositoryUpdate()
    {
        // Arrange
        var product = _fixture.ValidProduct;
        _repoMock
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new UpdateProductRequest(
            "Arroz Integral Atualizado", "Grãos", 140.0m, 0.6m, "7891234567890");

        // Act
        await _service.UpdateAsync(product.Id, request, CancellationToken.None);

        // Assert
        _repoMock.Verify(
            r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();
        _repoMock
            .Setup(r => r.GetByIdAsync(nonExistingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var request = new UpdateProductRequest("Test", "Test", null, null, null);

        // Act
        var act = () => _service.UpdateAsync(nonExistingId, request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*not found*");
    }

    // ───────────────────────────────────────────────
    // DeleteAsync
    // ───────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ValidId_ShouldCallRepositoryDelete()
    {
        // Arrange
        var id = Guid.NewGuid();
        _repoMock
            .Setup(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteAsync(id, CancellationToken.None);

        // Assert
        _repoMock.Verify(
            r => r.DeleteAsync(id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ───────────────────────────────────────────────
    // SearchAsync
    // ───────────────────────────────────────────────

    [Fact]
    public async Task SearchAsync_WithParameters_ShouldReturnPagedResults()
    {
        // Arrange
        var products = new List<Product>
        {
            _fixture.ValidProduct,
            _fixture.MinimalProduct
        };

        _repoMock
            .Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((products.AsReadOnly() as IReadOnlyList<Product>, 2));

        // Act
        var (items, total) = await _service.SearchAsync(null, null, "name", "asc", 1, 10, CancellationToken.None);

        // Assert
        items.Should().HaveCount(2);
        total.Should().Be(2);
        items[0].Name.Should().Be(_fixture.ValidProduct.Name);
        items[1].Name.Should().Be(_fixture.MinimalProduct.Name);
    }

    [Fact]
    public async Task SearchAsync_EmptyResults_ShouldReturnEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(r => r.SearchAsync(
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Product>().AsReadOnly() as IReadOnlyList<Product>, 0));

        // Act
        var (items, total) = await _service.SearchAsync("inexistente", null, null, null, 1, 10, CancellationToken.None);

        // Assert
        items.Should().BeEmpty();
        total.Should().Be(0);
    }
}
