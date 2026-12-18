using System.Collections.Generic;

namespace IAM.STS.Identity.Configuration;

/// <summary>
/// Cấu hình cho nhóm API nội bộ gọi bằng service token (OAuth2 client credentials): đổi mật khẩu, tạo / tra cứu tài khoản.
/// Section: "ServiceApi".
/// </summary>
public class ServiceApiConfiguration
{
    public const string SectionName = "ServiceApi";

    /// <summary>Audience (ApiResource) mà service token phải có, vd "iam-management-api". Bỏ trống = không kiểm tra audience.</summary>
    public string Audience { get; set; }

    /// <summary>
    /// Scope → danh sách client_id (backend) được phép gọi API cần scope đó, vd
    /// "iam.users.create": ["oms-api-service"]. Scope không có trong danh sách hoặc rỗng = từ chối tất cả.
    /// </summary>
    public Dictionary<string, List<string>> Scopes { get; set; } = new();
}

/// <summary>Tên các scope của service token (phải trùng ApiScope tạo trong IAM Admin).</summary>
public static class ServiceScopes
{
    public const string ChangePassword = "iam.users.change-password";
    public const string UsersCreate = "iam.users.create";
    public const string UsersRead = "iam.users.read";
    public const string SetPassword = "iam.users.set-password";
}
