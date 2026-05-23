/**
 * Theme Toggle (Dark/Light Mode)
 * Handles theme switching and persistence across pages
 */

(function() {
    'use strict';

    const THEME_STORAGE_KEY = 'theme-preference';
    const htmlElement = document.documentElement;
    const themeToggle = document.getElementById('theme-toggle');
    const themeIcon = document.getElementById('theme-icon');

    /**
     * Get current theme from localStorage or default to 'light'
     */
    function getTheme() {
        return localStorage.getItem(THEME_STORAGE_KEY) || 'light';
    }

    /**
     * Save theme preference to localStorage
     */
    function saveTheme(theme) {
        localStorage.setItem(THEME_STORAGE_KEY, theme);
    }

    /**
     * Apply theme to the document
     */
    function applyTheme(theme) {
        htmlElement.setAttribute('data-bs-theme', theme);
        updateIcon(theme);
    }

    /**
     * Update the theme icon based on current theme
     */
    function updateIcon(theme) {
        if (!themeIcon) return;
        
        // Remove existing icon classes
        themeIcon.classList.remove('bx-sun', 'bx-moon');
        
        // Add appropriate icon
        if (theme === 'dark') {
            themeIcon.classList.add('bx-moon');
            if (themeToggle) {
                themeToggle.setAttribute('title', 'Switch to Light Mode');
            }
        } else {
            themeIcon.classList.add('bx-sun');
            if (themeToggle) {
                themeToggle.setAttribute('title', 'Switch to Dark Mode');
            }
        }
    }

    /**
     * Toggle between light and dark theme
     */
    function toggleTheme() {
        const currentTheme = getTheme();
        const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
        
        applyTheme(newTheme);
        saveTheme(newTheme);
    }

    /**
     * Initialize theme on page load
     */
    function initTheme() {
        const savedTheme = getTheme();
        applyTheme(savedTheme);
    }

    // Initialize theme when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initTheme);
    } else {
        initTheme();
    }

    // Add click event listener to theme toggle button
    if (themeToggle) {
        themeToggle.addEventListener('click', function(e) {
            e.preventDefault();
            toggleTheme();
        });
    }

    // Expose toggleTheme function globally if needed
    window.toggleTheme = toggleTheme;
    window.getTheme = getTheme;

})();
