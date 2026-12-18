using System;

namespace IAM.STS.Identity.Commons.Models;

public class RevokeTokenModel
{
    public string UserId { get; set; }
    public DateTime CreateDate { get; set; }
}