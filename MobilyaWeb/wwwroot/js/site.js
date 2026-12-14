// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const logoThemeToggle = document.getElementById("logoThemeToggle");

function setDarkMode(enabled) {
    document.body.classList.toggle("dark-mode", enabled);
    logoThemeToggle?.setAttribute("aria-pressed", String(enabled));
}

setDarkMode(localStorage.getItem("mobilya-dark-mode") === "true");

logoThemeToggle?.addEventListener("click", () => {
    const enabled = !document.body.classList.contains("dark-mode");
    setDarkMode(enabled);
    localStorage.setItem("mobilya-dark-mode", String(enabled));
});
