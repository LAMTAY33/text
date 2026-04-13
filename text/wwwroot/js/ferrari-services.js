document.addEventListener('DOMContentLoaded', function () {
    // Scroll animation for service cards
    const serviceCards = document.querySelectorAll('.service-card');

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

    serviceCards.forEach(card => {
        card.style.opacity = '0';
        observer.observe(card);
    });

    // Book button functionality
    const bookButtons = document.querySelectorAll('.btn-book, .btn-book-now');
    bookButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            const serviceName = this.closest('.service-card')?.querySelector('.service-name')?.textContent ||
                document.querySelector('.detail-header h1')?.textContent ||
                'dịch vụ';

            alert(`Cảm ơn bạn đã quan tâm đến ${serviceName}!\n\nChúng tôi sẽ liên hệ trong vòng 24h để xác nhận lịch hẹn.`);

            // Animation effect
            this.textContent = '✓ Đã Đặt Lịch';
            this.style.background = '#4CAF50';
            this.style.border = 'none';

            setTimeout(() => {
                this.textContent = btn.classList.contains('btn-book-now') ? 'Đặt Lịch Ngay' : 'Đặt Lịch';
                this.style.background = btn.classList.contains('btn-book-now') ? 'var(--ferrari-red)' : 'transparent';
                this.style.border = btn.classList.contains('btn-book-now') ? 'none' : '2px solid var(--ferrari-yellow)';
            }, 2500);
        });
    });

    // Consult button
    const consultButtons = document.querySelectorAll('.btn-consult, .btn-secondary-cta');
    consultButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            alert('📞 Hotline tư vấn: 1900-FERRARI\n\n' +
                '✉️ Email: service@ferrari.vn\n\n' +
                'Chúng tôi sẵn sàng hỗ trợ 24/7!');
        });
    });

    // Primary CTA button
    const primaryCTA = document.querySelector('.btn-primary-cta');
    if (primaryCTA) {
        primaryCTA.addEventListener('click', function () {
            alert('📞 Đang kết nối với tổng đài Ferrari...\n\n' +
                'Hotline: 1900-FERRARI\n' +
                'Thời gian làm việc: 24/7');
        });
    }

    // Animate stats on scroll
    const statBoxes = document.querySelectorAll('.stat-box');
    statBoxes.forEach((box, index) => {
        setTimeout(() => {
            observer.observe(box);
        }, index * 100);
    });

    // Smooth scroll to sections
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
});