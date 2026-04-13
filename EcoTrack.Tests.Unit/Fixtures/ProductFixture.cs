using EcoTrack.Domain.Entities;

namespace EcoTrack.Tests.Unit.Fixtures;

/// <summary>
/// Fixture that provides reusable Product instances for unit tests.
/// Implements IDisposable as required by xUnit fixtures.
/// </summary>
public class ProductFixture : IDisposable
{
    /// <summary>
    /// A valid product with all fields populated.
    /// </summary>
    public Product ValidProduct { get; }

    /// <summary>
    /// A product with only mandatory fields (Name, Category).
    /// </summary>
    public Product MinimalProduct { get; }

    /// <summary>
    /// A product representing an organic food item.
    /// </summary>
    public Product OrganicProduct { get; }

    public ProductFixture()
    {
        ValidProduct = new Product(
            name: "Arroz Integral",
            category: "Grãos",
            caloriesPer100g: 130.0m,
            co2PerUnit: 0.5m,
            barcode: "7891234567890");

        MinimalProduct = new Product(
            name: "Água Mineral",
            category: "Bebidas",
            caloriesPer100g: null,
            co2PerUnit: null,
            barcode: null);

        OrganicProduct = new Product(
            name: "Tomate Orgânico",
            category: "Hortifrúti",
            caloriesPer100g: 18.0m,
            co2PerUnit: 0.2m,
            barcode: "7899876543210");
    }

    public void Dispose()
    {
        // No unmanaged resources to clean up
    }
}
