document.addEventListener("DOMContentLoaded", () => {
    const showMoreButtons = document.querySelectorAll("[data-show-more]");

    showMoreButtons.forEach((button) => {
        const defaultLabel = button.textContent.trim();
        let nextPage = Number.parseInt(button.dataset.nextPage, 10);

        button.addEventListener("click", async () => {
            if (button.disabled) {
                return;
            }

            const baseUrl = button.dataset.url;
            const targetSelector = button.dataset.target;
            const container = document.querySelector(targetSelector);

            if (!baseUrl || !container) {
                return;
            }

            const url = new URL(baseUrl, window.location.origin);
            url.searchParams.set("page", String(nextPage));

            button.disabled = true;
            button.textContent = "Loading...";

            try {
                const response = await fetch(url.toString());

                // If the auth cookie expired, redirect to the login page instead of inserting login HTML
                if (response.redirected) {
                    window.location.href = response.url;
                    return;
                }

                if (!response.ok) {
                    return;
                }

                const html = await response.text();
                container.insertAdjacentHTML("beforeend", html);

                const hasMore = response.headers.get("Has-More") === "true";
                if (!hasMore) {
                    button.parentElement.remove();
                    return;
                }

                nextPage += 1;
            } finally {
                button.disabled = false;
                button.textContent = defaultLabel;
            }
        });
    });
});
