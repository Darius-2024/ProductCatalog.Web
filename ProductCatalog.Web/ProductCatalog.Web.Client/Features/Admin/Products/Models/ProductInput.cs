using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Web.Client.Features.Admin.Products.Models;

public sealed class ProductInput
{
    [Required] public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? CategoryId { get; set; }
    public string? ImageUrl { get; set; }
}
