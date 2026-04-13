document.addEventListener('DOMContentLoaded', function () {
    // Smooth scroll animation
    const cards = document.querySelectorAll('.product-card');

    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -100px 0px'
    };

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.animation = 'fadeInUp 0.6s ease-out forwards';
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    cards.forEach(card => {
        card.style.opacity = '0';
        observer.observe(card);
    });

    // Add to cart simulation
    const detailButtons = document.querySelectorAll('.btn-primary');
    detailButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            this.textContent = '✓ Đã Thêm Vào Giỏ';
            this.style.background = '#4CAF50';

            setTimeout(() => {
                this.textContent = 'Đặt Hàng Ngay';
                this.style.background = 'var(--ferrari-red)';
            }, 2000);
        });
    });

    // Contact button
    const contactButtons = document.querySelectorAll('.btn-secondary');
    contactButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            alert('Cảm ơn bạn đã quan tâm! Chúng tôi sẽ liên hệ trong thời gian sớm nhất.');
        });
    });
});