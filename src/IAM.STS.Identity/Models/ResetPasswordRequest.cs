namespace IAM.STS.Identity.Models;

public class ResetPasswordRequest
{
    public string Token { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class ResetPasswordResponse
{
    public string Email { get; set; }
}