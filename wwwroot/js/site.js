(() => {
    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // 1. Scroll-triggered section & card reveal
    const revealItems = document.querySelectorAll('.reveal');
    if (prefersReducedMotion || !('IntersectionObserver' in window)) {
        revealItems.forEach((el) => el.classList.add('is-visible'));
    } else {
        const observer = new IntersectionObserver(
            (entries, obs) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('is-visible');
                        obs.unobserve(entry.target);
                    }
                });
            },
            { threshold: 0.12, rootMargin: '0px 0px -24px 0px' }
        );
        revealItems.forEach((el) => observer.observe(el));
    }

    // 2. Spotlight hover tracking on cards
    document.querySelectorAll('.spotlight-card').forEach((card) => {
        card.addEventListener('pointermove', (e) => {
            const rect = card.getBoundingClientRect();
            card.style.setProperty('--mouse-x', `${e.clientX - rect.left}px`);
            card.style.setProperty('--mouse-y', `${e.clientY - rect.top}px`);
        });
    });

    // 3. Subtle 3D tilt on portrait frame
    if (!prefersReducedMotion) {
        const tiltEl = document.querySelector('[data-tilt]');
        if (tiltEl) {
            tiltEl.addEventListener('pointermove', (e) => {
                const rect = tiltEl.getBoundingClientRect();
                const x = (e.clientX - rect.left) / rect.width - 0.5;
                const y = (e.clientY - rect.top) / rect.height - 0.5;
                tiltEl.style.transform = `perspective(900px) rotateY(${(x * 7).toFixed(2)}deg) rotateX(${(-y * 7).toFixed(2)}deg)`;
            });
            tiltEl.addEventListener('pointerleave', () => {
                tiltEl.style.transform = '';
            });
        }
    }

    // 4. Project category filtering
    const filterButtons = document.querySelectorAll('[data-filter]');
    const projectCards = document.querySelectorAll('.project-card[data-category]');
    filterButtons.forEach((btn) => {
        btn.addEventListener('click', () => {
            const selected = btn.getAttribute('data-filter');
            filterButtons.forEach((b) => b.classList.remove('is-active'));
            btn.classList.add('is-active');

            projectCards.forEach((card) => {
                const matches = selected === 'all' || card.getAttribute('data-category') === selected;
                card.classList.toggle('is-hidden', !matches);
            });
        });
    });

    // 5. Copy email button
    const copyBtn = document.querySelector('[data-copy]');
    if (copyBtn) {
        copyBtn.addEventListener('click', async () => {
            const value = copyBtn.getAttribute('data-copy');
            if (!value || !navigator.clipboard) return;
            try {
                await navigator.clipboard.writeText(value);
                const original = copyBtn.textContent;
                copyBtn.textContent = 'Copied';
                setTimeout(() => { copyBtn.textContent = original; }, 1800);
            } catch {
                // Ignore clipboard permission errors
            }
        });
    }

    // 6. Mobile nav toggle
    const navToggle = document.querySelector('[data-nav-toggle]');
    const navMenu = document.querySelector('[data-nav-menu]');
    if (navToggle && navMenu) {
        navToggle.addEventListener('click', () => {
            const isOpen = navMenu.classList.toggle('is-open');
            navToggle.setAttribute('aria-expanded', String(isOpen));
        });
        navMenu.querySelectorAll('a').forEach((link) => {
            link.addEventListener('click', () => {
                navMenu.classList.remove('is-open');
                navToggle.setAttribute('aria-expanded', 'false');
            });
        });
    }

    // 7. Live Manila (UTC+8) clock in footer
    const timeEl = document.querySelector('[data-local-time]');
    if (timeEl) {
        const updateTime = () => {
            try {
                timeEl.textContent = new Intl.DateTimeFormat('en-GB', {
                    timeZone: 'Asia/Manila',
                    hour: '2-digit',
                    minute: '2-digit',
                    second: '2-digit',
                    hour12: false
                }).format(new Date());
            } catch {
                timeEl.textContent = new Date().toLocaleTimeString();
            }
        };
        updateTime();
        setInterval(updateTime, 1000);
    }
})();
