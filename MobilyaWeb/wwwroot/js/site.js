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

const productSearch = document.getElementById("product-search");

if (productSearch) {
    const searchForm = productSearch.form;
    const productsGrid = document.getElementById("products-grid");
    const cards = productsGrid.querySelectorAll(".product-card");
    const emptyMessage = document.getElementById("product-search-empty");

    searchForm.addEventListener("submit", event => {
        event.preventDefault();
        const query = productSearch.value.toLocaleLowerCase("tr");
        let hasMatches = false;

        for (const card of cards) {
            const name = card.querySelector("h2").textContent.toLocaleLowerCase("tr");
            const matches = name.includes(query);
            card.hidden = !matches;
            hasMatches ||= matches;
        }

        const message = query && !hasMatches ? "Aramanıza uygun ürün bulunamadı." : "";
        if (emptyMessage.textContent !== message) {
            emptyMessage.textContent = message;
        }
    });

    searchForm.hidden = false;
}
