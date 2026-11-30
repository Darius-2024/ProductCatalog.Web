using System.Net.Http.Json;
using ProductCatalog.Web.Client.Features.Admin.Products.Models;

namespace ProductCatalog.Web.Client.Features.Admin.Products.Services;

public sealed class ProductsApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> CreateAsync(Uri endpoint, ProductInput product, CancellationToken cancellationToken = default)
        => http.PostAsJsonAsync(endpoint, product, cancellationToken);

    public Task<HttpResponseMessage> UpdateAsync(Uri endpoint, ProductInput product, CancellationToken cancellationToken = default)
        => http.PutAsJsonAsync(endpoint, product, cancellationToken);
}
