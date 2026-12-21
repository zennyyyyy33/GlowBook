// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Site-wide behaviour. Page-specific scripts live in their own files (for example booking.js).

// Any form with data-confirm="..." asks "are you sure?" before it submits
document.addEventListener("submit", (event) => {
    const form = event.target;
    const message = form instanceof HTMLFormElement ? form.dataset.confirm : null;

    if (message && !window.confirm(message)) {
        event.preventDefault();
    }
});
