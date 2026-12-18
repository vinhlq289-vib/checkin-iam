// Auth pages: nút hiện/ẩn mật khẩu (.lg-eye) hoạt động trên input nằm cùng .lg-password
document.addEventListener("click", function (e) {
    var btn = e.target.closest(".lg-eye");
    if (!btn) return;

    var input = btn.closest(".lg-password").querySelector("input");
    if (!input) return;

    var show = input.type === "password";
    input.type = show ? "text" : "password";
    btn.setAttribute("aria-pressed", show ? "true" : "false");
    btn.setAttribute("aria-label", show ? "Ẩn mật khẩu" : "Hiện mật khẩu");
});

// Kiểm tra bắt buộc nhập phía client (không cần jQuery).
// Thông báo lấy từ data-val-required do asp-for sinh ra từ [Required(ErrorMessage = ...)] của model,
// hiển thị vào span asp-validation-for ([data-valmsg-for]) tương ứng.
(function () {
    var SELECTOR = 'input[data-val-required]:not([type="checkbox"]):not([type="hidden"])';

    function messageEl(form, input) {
        return form.querySelector('[data-valmsg-for="' + input.name + '"]');
    }

    function setError(form, input, message) {
        var el = messageEl(form, input);
        input.classList.toggle("input-validation-error", !!message);
        if (el) el.textContent = message || "";
    }

    document.addEventListener("submit", function (e) {
        var form = e.target;
        var firstInvalid = null;

        form.querySelectorAll(SELECTOR).forEach(function (input) {
            var empty = input.value.trim() === "";
            setError(form, input, empty ? input.getAttribute("data-val-required") : "");
            if (empty && !firstInvalid) firstInvalid = input;
        });

        if (firstInvalid) {
            e.preventDefault();
            firstInvalid.focus();
        }
    });

    // Xoá lỗi ngay khi người dùng bắt đầu nhập
    document.addEventListener("input", function (e) {
        var input = e.target;
        if (!input.matches || !input.matches(SELECTOR) || input.value.trim() === "") return;
        setError(input.form, input, "");
    });
})();
