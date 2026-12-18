namespace IAM.STS.Identity.Models;

public class CreateAccountRequest
{
    public string FullName { get; set; }
    /// <summary>Tên đăng nhập; bỏ trống thì dùng email.</summary>
    public string? UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ReturnUrl { get; set; }
}

public class CreateAccountResponse
{
    public string AccountId { get; set; }
    public string Email { get; set; }
    public string ResetPasswordToken { get; set; }
}