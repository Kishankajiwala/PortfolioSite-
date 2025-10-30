// theme toggle + persistence
(function () {
    const root = document.documentElement;
    const themeToggle = document.getElementById('theme-toggle');

    function applyTheme(theme) {
        if (theme === 'dark') {
            document.documentElement.setAttribute('data-theme', 'dark');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }
    }

    const saved = localStorage.getItem('theme') || (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
    applyTheme(saved);

    if (themeToggle) {
        themeToggle.addEventListener('click', () => {
            const current = document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
            const next = current === 'dark' ? 'light' : 'dark';
            applyTheme(next);
            localStorage.setItem('theme', next);
        });
    }
})();

// mobile nav toggle
(function(){
    const navToggle = document.getElementById('navToggle');
    const navLinks = document.querySelector('.nav-links');
    if(navToggle){
        navToggle.addEventListener('click', ()=>{
            navLinks.classList.toggle('show');
        });
    }

    // Close mobile menu when clicking link
    document.querySelectorAll('.nav-links a').forEach(a => {
        a.addEventListener('click', () => {
            if(navLinks.classList.contains('show')) navLinks.classList.remove('show');
        });
    });
})();
