using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Web.Client.Features.Admin.Categories.Models;

public sealed class CategoryInput
{
    [Required] public string Name { get; set; } = "";
}
