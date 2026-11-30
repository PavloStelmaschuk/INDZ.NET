document.addEventListener("DOMContentLoaded", () => {
    const currentPath = window.location.pathname.toLowerCase();
    const navLinks = document.querySelectorAll(".nav-links a");

    navLinks.forEach(link => {
        const href = link.getAttribute("href")?.toLowerCase();
        if (href && currentPath.startsWith(href)) {
            link.classList.add("active");
        }
    });
});
