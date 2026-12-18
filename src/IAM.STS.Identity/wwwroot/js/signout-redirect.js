// Chuyển về app ngay khi đăng xuất xong. Nếu có iframe front-channel logout thì chờ iframe tải xong
// (tối đa 1.5s) để các app khác kịp xóa phiên, không thì chuyển ngay — không chờ window "load".
(function () {
    var link = document.querySelector("a.PostLogoutRedirectUri");
    if (!link) return;

    var done = false;
    function go() {
        if (done) return;
        done = true;
        window.location.replace(link.href);
    }

    var frame = document.querySelector("iframe.signout");
    if (!frame) {
        go();
        return;
    }
    // đệm ngắn sau khi iframe load để client kịp xóa phiên (giống sun-iam)
    frame.addEventListener("load", function () { setTimeout(go, 250); });
    setTimeout(go, 1500);
})();
