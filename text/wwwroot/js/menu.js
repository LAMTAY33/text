// Toggle mega menu
const menuToggle = document.getElementById('menuToggle');
const megaMenu = document.getElementById('megaMenu');
const closeMenu = document.getElementById('closeMenu');

if (menuToggle && megaMenu && closeMenu) {
    // Mở/đóng menu khi click hamburger button
    menuToggle.addEventListener('click', () => {
        megaMenu.classList.toggle('active');
        menuToggle.classList.toggle('active');
    });

    // Đóng menu khi click nút X
    closeMenu.addEventListener('click', () => {
        megaMenu.classList.remove('active');
        menuToggle.classList.remove('active');
    });

    // Đóng menu khi click vào vùng ngoài content
    megaMenu.addEventListener('click', (e) => {
        if (e.target === megaMenu) {
            megaMenu.classList.remove('active');
            menuToggle.classList.remove('active');
        }
    });

    // Đóng menu khi nhấn phím ESC
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && megaMenu.classList.contains('active')) {
            megaMenu.classList.remove('active');
            menuToggle.classList.remove('active');
        }
    });
}