using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EcoTrack.Application.Dtos;
using EcoTrack.Tests.Integration.Fixtures;
using FluentAssertions;
using Xunit;

namespace EcoTrack.Tests.Integration;

/// <summary>
/// Integration tests for the Products API endpoints.
/// Tests the full HTTP request pipeline using WebApplicationFactory.
/// All tests follow the AAA (Arrange, Act, Assert) pattern.
/// </summary>
[Collection("EcoTrack API Collection")]
public class ProductsApiTests
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public ProductsApiTests(EcoTrackWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    // ───────────────────────────────────────────────
    // POST /api/products
    // ───────────────────────────────────────────────

    [Fact]
    public async Task CreateProduct_ValidRequest_ShouldReturn201()
    {
        // Arrange
        var request = new CreateProductRequest(
            "Arroz Integral", "Grãos", 130.0m, 0.5m, "7891234567890");

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("id").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateProduct_EmptyName_ShouldReturn400()
    {
        // Arrange
        var request = new CreateProductRequest("", "Grãos", null, null, null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ───────────────────────────────────────────────
    // GET /api/products/{id}
    // ───────────────────────────────────────────────

    [Fact]
    public async Task GetProduct_ExistingId_ShouldReturn200WithProduct()
    {
        // Arrange — create a product first
        var createRequest = new CreateProductRequest(
            "Feijão Preto", "Grãos", 77.0m, 0.8m, "7890000000001");
        var createResponse = await _client.PostAsJsonAsync("/api/products", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        // Act
        var response = await _client.GetAsync($"/api/products/{id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("name").GetString().Should().Be("Feijão Preto");
        body.GetProperty("category").GetString().Should().Be("Grãos");
    }

    [Fact]
    public async Task GetProduct_NonExistingId_ShouldReturn404()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/products/{nonExistingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ───────────────────────────────────────────────
    // GET /api/products (Search)
    // ───────────────────────────────────────────────

    [Fact]
    public async Task SearchProducts_ShouldReturn200WithPagination()
    {
        // Arrange — create two products
        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Banana", "Frutas", 89.0m, 0.1m, null));
        await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Maçã", "Frutas", 52.0m, 0.3m, null));

        // Act
        var response = await _client.GetAsync("/api/products?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("items").GetArrayLength().Should().BeGreaterOrEqualTo(2);
        body.GetProperty("total").GetInt32().Should().BeGreaterOrEqualTo(2);
        body.GetProperty("page").GetInt32().Should().Be(1);
        body.GetProperty("pageSize").GetInt32().Should().Be(10);
    }

    // ───────────────────────────────────────────────
    // PUT /api/products/{id}
    // ───────────────────────────────────────────────

    [Fact]
    public async Task UpdateProduct_ExistingId_ShouldReturn204()
    {
        // Arrange — create a product first
        var createResponse = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Tomate", "Hortifrúti", 18.0m, 0.2m, null));
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        var updateRequest = new UpdateProductRequest(
            "Tomate Orgânico", "Hortifrúti", 18.0m, 0.15m, "7899876543210");

        // Act
        var response = await _client.PutAsJsonAsync($"/api/products/{id}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    // ───────────────────────────────────────────────
    // DELETE /api/products/{id}
    // ───────────────────────────────────────────────

    [Fact]
    public async Task DeleteProduct_ExistingId_ShouldReturn204()
    {
        // Arrange — create a product first
        var createResponse = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Produto Temporário", "Teste", null, null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        // Act
        var response = await _client.DeleteAsync($"/api/products/{id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteProduct_ThenGet_ShouldReturn404()
    {
        // Arrange — create and delete
        var createResponse = await _client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Para Deletar", "Teste", null, null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString();

        await _client.DeleteAsync($"/api/products/{id}");

        // Act
        var getResponse = await _client.GetAsync($"/api/products/{id}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
