var isDark = false;

document.addEventListener("DOMContentLoaded", function () {
    const state = localStorage.getItem("state");
    isDark = state === "true";

    UpdateTheme();
    UpdateIcon();
});

function Toggle() {
    isDark = !isDark;
    localStorage.setItem("state", isDark);

    UpdateTheme();
    UpdateIcon();
}

function UpdateIcon() {
    const toggle = document.getElementById("toggle");
    if (!toggle) return;

    toggle.src = isDark
        ? GetIconPath("moon.png")
        : GetIconPath("sun.png");
}

function GetIconPath(file) {
    return window.location.pathname.includes("/pages/")
        ? "../res/" + file
        : "res/" + file;
}

function UpdateTheme() {
    document.body.classList.toggle("dark-mode", isDark);

    document.querySelectorAll(".content-box, p").forEach(el => {
        el.classList.toggle("dark-mode", isDark);
    });
}