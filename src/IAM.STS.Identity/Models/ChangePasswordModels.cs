using System.Collections.Generic;

namespace IAM.STS.Identity.Models;

/// <summary>Yêu cầu đổi mật khẩu do backend gửi sang (không bao giờ ghi giá trị các trường mật khẩu/token vào log).</summary>
public class ChangePasswordRequest
{
    /// <summary>Id tài khoản (claim "sub" của user) — Backend lấy từ token, không nhận từ client.</summary>
    public string UserId { get; set; }

    public string CurrentPassword { get; set; }

    public string NewPassword { get; set; }

    /// <summary>Access token của chính user — IAM tự kiểm tra và đối chiếu "sub" với UserId, không chỉ tin UserId do backend truyền.</summary>
    public string SubjectToken { get; set; }
}

public class SetAccountPasswordRequest
{
    public string UserId { get; set; }

    public string NewPassword { get; set; }
}

public class ChangePasswordResponse
{
    public bool Status { get; set; }

    /// <summary>Mã lỗi, xem <see cref="ChangePasswordErrorCodes"/>.</summary>
    public string ErrorCode { get; set; }

    /// <summary>Chi tiết lỗi chính sách mật khẩu (mã lỗi của ASP.NET Identity, vd PasswordTooShort).</summary>
    public List<string> Errors { get; set; } = new();
}

public static class ChangePasswordErrorCodes
{
    // Xác thực (401)
    public const string InvalidServiceToken = "INVALID_SERVICE_TOKEN";
    public const string InvalidSubjectToken = "INVALID_SUBJECT_TOKEN";

    // Quyền truy cập (403)
    public const string ForbiddenScope = "FORBIDDEN_SCOPE";
    public const string ForbiddenClient = "FORBIDDEN_CLIENT";
    public const string ProtectedAccount = "PROTECTED_ACCOUNT";

    // Đổi mật khẩu (400/404/423)
    public const string InvalidRequest = "INVALID_REQUEST";
    public const string UserNotFound = "USER_NOT_FOUND";
    public const string InvalidCurrentPassword = "INVALID_CURRENT_PASSWORD";
    public const string AccountLocked = "ACCOUNT_LOCKED";
    public const string SamePassword = "SAME_PASSWORD";
    public const string PasswordPolicyFailed = "PASSWORD_POLICY_FAILED";
}
