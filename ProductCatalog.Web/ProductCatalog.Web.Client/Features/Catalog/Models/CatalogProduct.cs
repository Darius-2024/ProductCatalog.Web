namespace ProductCatalog.Web.Client.Features.Catalog.Models;

public sealed record CatalogProduct(
    string Id,
    string Name,
    string? Description,
    string? Category,
    string? ImageUrl,
    decimal? Price = null,
    decimal? OriginalPrice = null,
    string? Brand = null,
    IReadOnlyList<string>? Sizes = null)
{
    public static string FormatPrice(decimal price) =>
        price.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
}
