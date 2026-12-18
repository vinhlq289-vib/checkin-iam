using System;

namespace IAM.STS.Identity.Models;

public class GetUserProfileResponse
{
    public string AccountId { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
}
