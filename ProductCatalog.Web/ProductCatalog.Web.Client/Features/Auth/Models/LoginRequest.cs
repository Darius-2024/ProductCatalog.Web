using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Web.Client.Features.Auth.Models;

public sealed class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
