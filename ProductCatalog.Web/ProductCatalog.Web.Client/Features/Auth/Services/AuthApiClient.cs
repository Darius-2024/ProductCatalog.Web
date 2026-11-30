using System.Net.Http.Json;
using ProductCatalog.Web.Client.Features.Auth.Models;

namespace ProductCatalog.Web.Client.Features.Auth.Services;

public sealed class AuthApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> LoginAsync(Uri endpoint, LoginRequest request, CancellationToken cancellationToken = default)
        => http.PostAsJsonAsync(endpoint, request, cancellationToken);

    public Task<HttpResponseMessage> LogoutAsync(Uri endpoint, CancellationToken cancellationToken = default)
        => http.PostAsync(endpoint, null, cancellationToken);
}
