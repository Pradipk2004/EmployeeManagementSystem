namespace EmployeeManagement.Web.ViewModels.Authentication;

public class AuthApiResponseViewModel
{
    public string? Message { get; set; }

    public string? Token { get; set; }

    public DateTime? Expiration { get; set; }

    public string? UserId { get; set; }

    public string? Email { get; set; }

    public List<string> Roles { get; set; } = new();
}