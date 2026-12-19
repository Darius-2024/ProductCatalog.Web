using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using ProductCatalog.Web.Client.Features.Admin.Categories.Services;
using ProductCatalog.Web.Client.Features.Admin.Products.Services;
using ProductCatalog.Web.Client.Features.Auth.Services;
using ProductCatalog.Web.Client.Features.Catalog.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddMudServices();
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<CatalogApiClient>();
builder.Services.AddScoped<AuthApiClient>();
builder.Services.AddScoped<ProductsApiClient>();
builder.Services.AddScoped<CategoriesApiClient>();

await builder.Build().RunAsync();
