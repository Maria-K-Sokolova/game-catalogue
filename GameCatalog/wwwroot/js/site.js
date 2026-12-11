<script>

document.addEventListener("DOMContentLoaded", () => {

    const cards = document.querySelectorAll(
    ".game-card, .release-card"
    );

    cards.forEach(card => {

        card.addEventListener("mousemove", e => {

            const rect = card.getBoundingClientRect();

            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;

            const rotateY =
                ((x / rect.width) - 0.5) * 10;

            const rotateX =
                ((y / rect.height) - 0.5) * -10;

            card.style.transform =
                `perspective(1000px)
                 rotateX(${rotateX}deg)
                 rotateY(${rotateY}deg)
                 scale(1.05)`;

        });

        card.addEventListener("mouseleave", () => {

        card.style.transform =
        "perspective(1000px) rotateX(0) rotateY(0) scale(1)";

        });

    });

});

document.addEventListener("DOMContentLoaded", () => {

    const heroCarousel =
    document.querySelector("#heroCarousel");

    if (heroCarousel) {

        new bootstrap.Carousel(heroCarousel, {
            interval: 4000,
            ride: "carousel",
            pause: false,
            wrap: true
        });

    }

});
</script>