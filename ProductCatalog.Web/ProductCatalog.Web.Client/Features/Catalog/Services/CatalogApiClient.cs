using System.Net;
using System.Net.Http.Json;
using ProductCatalog.Web.Client.Features.Catalog.Models;

namespace ProductCatalog.Web.Client.Features.Catalog.Services;

public sealed class CatalogApiClient(HttpClient http, IConfiguration configuration)
{
    private string? ProductsEndpoint => configuration["Catalog:ProductsEndpoint"];

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ProductsEndpoint);

    public async Task<IReadOnlyList<CatalogProduct>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await http.GetFromJsonAsync<CatalogProduct[]>(GetEndpoint(), cancellationToken) ?? [];
    }

    public async Task<CatalogProduct?> FindAsync(string id, CancellationToken cancellationToken = default)
    {
        var endpoint = $"{GetEndpoint().TrimEnd('/')}/{Uri.EscapeDataString(id)}";
        using var response = await http.GetAsync(endpoint, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CatalogProduct>(cancellationToken);
    }

    private string GetEndpoint() => ProductsEndpoint is { Length: > 0 } endpoint
        ? endpoint
        : throw new InvalidOperationException("Configura Catalog:ProductsEndpoint.");
}
