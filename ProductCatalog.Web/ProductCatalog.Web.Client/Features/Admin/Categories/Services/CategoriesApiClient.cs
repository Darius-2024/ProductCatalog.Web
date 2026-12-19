using System.Net.Http.Json;
using ProductCatalog.Web.Client.Features.Admin.Categories.Models;

namespace ProductCatalog.Web.Client.Features.Admin.Categories.Services;

public sealed class CategoriesApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> CreateAsync(Uri endpoint, CategoryInput category, CancellationToken cancellationToken = default)
        => http.PostAsJsonAsync(endpoint, category, cancellationToken);

    public Task<HttpResponseMessage> UpdateAsync(Uri endpoint, CategoryInput category, CancellationToken cancellationToken = default)
        => http.PutAsJsonAsync(endpoint, category, cancellationToken);
}
