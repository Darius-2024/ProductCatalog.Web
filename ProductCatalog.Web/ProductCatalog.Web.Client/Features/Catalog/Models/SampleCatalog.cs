namespace ProductCatalog.Web.Client.Features.Catalog.Models;

internal static class SampleCatalog
{
    public static IReadOnlyList<CatalogProduct> Products { get; } =
    [
        new("bloques-creativos", "Bloques creativos", "Piezas de colores para armar figuras y estructuras.", "Juguetes", null, 18, 24),
        new("rompecabezas-animales", "Rompecabezas de animales", "Rompecabezas ilustrado de 100 piezas.", "Juguetes", null, 12),
        new("cesta-organizadora", "Cesta organizadora", "Cesta con asas para guardar objetos en estantes o armarios.", "Hogar", null, 16),
        new("frasco-hermetico", "Frasco hermético", "Recipiente de vidrio con tapa para guardar alimentos secos.", "Hogar", null, 9),
        new("vela-aromatica", "Vela aromática", "Vela de vainilla en vaso de vidrio.", "Regalos y accesorios", null, 11),
        new("libreta-ilustrada", "Libreta ilustrada", "Libreta de tapa dura para notas, listas y dibujos.", "Regalos y accesorios", null, 8)
    ];
}
