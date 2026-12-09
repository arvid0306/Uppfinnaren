// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//Lägger till en eventlistener på knappen med klassen accordion. Sedan togglas klassen "active" på och av på knappen.
//Därefter ändras maxHeight för panel som är närmsta nästa syskon till knappen till den fulla innehållshöjden för panelen. Skulle den redan vara öppen så tas innehållshöjden bort.
document.querySelectorAll(".accordion").forEach((btn) => {
    btn.addEventListener("click", function () {
        this.classList.toggle("active");
        const panel = this.nextElementSibling;
        panel.style.maxHeight = panel.style.maxHeight ? null : `${panel.scrollHeight}px`;
    });
});