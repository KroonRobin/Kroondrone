// menu toggle responsiveness
const menuToggle = document.getElementById('menu-toggle');
const menu = document.getElementById('menu');
const header = document.querySelector('header');

menuToggle.addEventListener('click', () => {
    const isOpen = menu.classList.toggle('open');
    menuToggle.setAttribute('aria-expanded', isOpen);
    menuToggle.classList.toggle('active');
    header.classList.toggle('menu-open', isOpen);
});