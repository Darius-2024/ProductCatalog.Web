namespace ProductCatalog.Web.Client.Features.Catalog.Models;

internal static class SampleCatalog
{
    public static IReadOnlyList<CatalogProduct> Products { get; } =
    [
        new("vestido-niebla", "Vestido Niebla", "Vestido fluido en tono carbón.", "Vestidos", "images/catalog/01.webp", 85, 110, "Línea Norte", ["S", "M", "L"]),
        new("camisa-oliva", "Camisa Oliva", "Camisa de manga corta y corte relajado.", "Camisas", "images/catalog/02.webp", 39, 55, "Estudio Sur", ["S", "M", "XL"]),
        new("gabardina-tierra", "Gabardina Tierra", "Gabardina larga en tono coñac.", "Abrigos", "images/catalog/03.webp", 129, null, "Línea Norte", ["M", "L"]),
        new("punto-marfil", "Punto Marfil", "Camisa de punto ligero en color marfil.", "Camisas", "images/catalog/04.webp", 65, null, "Estudio Sur", ["S", "L", "XL"]),
        new("blazer-nocturno", "Blazer Nocturno", "Blazer de lana con hombro estructurado.", "Abrigos", "images/catalog/05.webp", 98, null, "Línea Norte", ["S", "M", "L"]),
        new("denim-indigo", "Chaqueta Índigo", "Chaqueta de mezclilla en azul índigo.", "Chaquetas", "images/catalog/06.webp", 79, null, "Taller Denim", ["M", "L", "XL"])
    ];
}
