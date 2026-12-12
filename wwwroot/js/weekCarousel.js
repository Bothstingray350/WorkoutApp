document.addEventListener("DOMContentLoaded", () => {

    const container = document.getElementById("weekScroll");
    if (!container) return;

    const cards = [...container.querySelectorAll(".day-card")];
    const label = document.getElementById("selectedDayLabel");

    let selectedCard = null;
    let scrollTimer;

    function selectCard(card) {
        if (!card || card === selectedCard) return;

        selectedCard?.classList.remove("selected");
        selectedCard?.setAttribute("aria-pressed", "false");

        card.classList.add("selected");
        card.setAttribute("aria-pressed", "true");
        selectedCard = card;

        if (label) {
            label.textContent = card.querySelector("h3").textContent;
        }

        // Notify other parts of the application.
        container.dispatchEvent(new CustomEvent("dayChanged", {
            detail: {
                day: Number(card.dataset.day)
            }
        }));
    }

    function centerCard(card, smooth = true) {
        if (!card) return;

        card.scrollIntoView({
            behavior: smooth ? "smooth" : "instant",
            block: "nearest",
            inline: "center"
        });

        selectCard(card);
    }

    function getCenteredCard() {
        const center =
            container.getBoundingClientRect().left +
            container.clientWidth / 2;

        return cards.reduce((closest, card) => {
            const rect = card.getBoundingClientRect();
            const cardCenter = rect.left + rect.width / 2;

            const distance = Math.abs(cardCenter - center);

            return distance < closest.distance
                ? { card, distance }
                : closest;
        }, { card: null, distance: Infinity }).card;
    }

    // Detect the centered card after scrolling settles.
    container.addEventListener("scroll", () => {
        clearTimeout(scrollTimer);

        scrollTimer = setTimeout(() => {
            selectCard(getCenteredCard());
        }, 100);
    }, { passive: true });

    // Click and keyboard selection.
    cards.forEach(card => {
        card.addEventListener("click", () => centerCard(card));

        card.addEventListener("keydown", event => {
            if (event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                centerCard(card);
            }
        });
    });

    document.getElementById("previousDay")
        ?.addEventListener("click", () => {
            const index = cards.indexOf(selectedCard);
            centerCard(cards[Math.max(0, index - 1)]);
        });

    document.getElementById("nextDay")
        ?.addEventListener("click", () => {
            const index = cards.indexOf(selectedCard);
            centerCard(cards[Math.min(cards.length - 1, index + 1)]);
        });
    
    // Day Selection
    document.querySelectorAll(".day-select-button")
        .forEach(button => {
            button.addEventListener("click", event => {
                event.stopPropagation();
                window.location.href = `/daylogger?day=${button.id}`;
            });
        });

    // Automatically select today's day.
    // JavaScript: Sunday = 0, Monday = 1, ... Saturday = 6.
    const today = new Date().getDay();

    const todayCard = cards.find(
        card => Number(card.dataset.day) === today
    );

    centerCard(todayCard, false);
});