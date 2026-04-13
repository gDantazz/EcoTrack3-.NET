using EcoTrack.Domain.Entities;
using EcoTrack.Tests.Unit.Fixtures;
using FluentAssertions;
using Xunit;

namespace EcoTrack.Tests.Unit.Domain;

/// <summary>
/// Unit tests for the Product entity class.
/// All tests follow the AAA (Arrange, Act, Assert) pattern.
/// </summary>
public class ProductTests : IClassFixture<ProductFixture>
{
    private readonly ProductFixture _fixture;

    public ProductTests(ProductFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void Constructor_ValidParameters_ShouldCreateProduct()
    {
        // Arrange
        var name = "Feijão Preto";
        var category = "Grãos";
        var calories = 77.0m;
        var co2 = 0.8m;
        var barcode = "7890000000001";

        // Act
        var product = new Product(name, category, calories, co2, barcode);

        // Assert
        product.Should().NotBeNull();
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be(name);
        product.Category.Should().Be(category);
        product.CaloriesPer100g.Should().Be(calories);
        product.Co2PerUnit.Should().Be(co2);
        product.Barcode.Should().Be(barcode);
    }

    [Fact]
    public void Constructor_EmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var category = "Grãos";

        // Act
        var act = () => new Product(name, category, null, null, null);

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithMessage("*Name*");
    }

    [Fact]
    public void Constructor_NullName_ShouldThrowArgumentException()
    {
        // Arrange
        string name = null!;
        var category = "Grãos";

        // Act
        var act = () => new Product(name, category, null, null, null);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_EmptyCategory_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Feijão";
        var category = "";

        // Act
        var act = () => new Product(name, category, null, null, null);

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithMessage("*Category*");
    }

    [Fact]
    public void Constructor_WhitespaceCategory_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Feijão";
        var category = "   ";

        // Act
        var act = () => new Product(name, category, null, null, null);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_NullOptionalFields_ShouldSetNulls()
    {
        // Arrange & Act
        var product = new Product("Água", "Bebidas", null, null, null);

        // Assert
        product.CaloriesPer100g.Should().BeNull();
        product.Co2PerUnit.Should().BeNull();
        product.Barcode.Should().BeNull();
    }

    [Fact]
    public void Constructor_NameWithSpaces_ShouldTrimName()
    {
        // Arrange
        var nameWithSpaces = "  Arroz Integral  ";

        // Act
        var product = new Product(nameWithSpaces, "Grãos", null, null, null);

        // Assert
        product.Name.Should().Be("Arroz Integral");
    }

    [Fact]
    public void Constructor_CategoryWithSpaces_ShouldTrimCategory()
    {
        // Arrange
        var categoryWithSpaces = "  Grãos  ";

        // Act
        var product = new Product("Arroz", categoryWithSpaces, null, null, null);

        // Assert
        product.Category.Should().Be("Grãos");
    }

    [Fact]
    public void Constructor_BarcodeWithSpaces_ShouldTrimBarcode()
    {
        // Arrange
        var barcodeWithSpaces = "  7890000000001  ";

        // Act
        var product = new Product("Arroz", "Grãos", null, null, barcodeWithSpaces);

        // Assert
        product.Barcode.Should().Be("7890000000001");
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        // Arrange & Act
        var product1 = new Product("Arroz", "Grãos", null, null, null);
        var product2 = new Product("Feijão", "Grãos", null, null, null);

        // Assert
        product1.Id.Should().NotBe(product2.Id);
    }

    [Fact]
    public void Fixture_ValidProduct_ShouldHaveAllFields()
    {
        // Arrange — uses the shared fixture

        // Act
        var product = _fixture.ValidProduct;

        // Assert
        product.Name.Should().Be("Arroz Integral");
        product.Category.Should().Be("Grãos");
        product.CaloriesPer100g.Should().Be(130.0m);
        product.Co2PerUnit.Should().Be(0.5m);
        product.Barcode.Should().Be("7891234567890");
    }
}
