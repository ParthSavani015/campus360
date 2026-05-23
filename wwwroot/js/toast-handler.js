/**
 * Toast Handler - Centralized toast notification handler
 * Reads TempData from server and displays toast notifications
 * Handles redirects after toast display
 */

'use strict';

(function () {
  'use strict';

  // Wait for DOM and ensure notyf is available
  document.addEventListener('DOMContentLoaded', function () {
    // Check if notyf is available (from ui-toasts.js)
    if (typeof notyf === 'undefined') {
      console.error('Notyf is not loaded. Please ensure ui-toasts.js is loaded before this script.');
      return;
    }

    // Get toast data from server (passed via inline script)
    function getTempData(key) {
      const element = document.getElementById('temp-data-' + key);
      if (element) {
        const value = element.textContent || element.innerText;
        element.remove(); // Clean up
        return value;
      }
      return null;
    }

    // Check for toast data
    const toastType = getTempData('ToastType');
    const toastMessage = getTempData('ToastMessage');
    const redirectUrl = getTempData('RedirectUrl');

    // If no direct toast data, check for legacy TempData keys
    let finalType = toastType;
    let finalMessage = toastMessage;

    if (!finalMessage) {
      // Check for legacy success/error messages
      const successMessage = getTempData('SuccessMessage');
      const errorMessage = getTempData('ErrorMessage');
      const success = getTempData('Success');
      const error = getTempData('Error');
      const message = getTempData('Message');
      const msg = getTempData('msg');

      if (successMessage) {
        finalType = 'success';
        finalMessage = successMessage;
      } else if (errorMessage) {
        finalType = 'error';
        finalMessage = errorMessage;
      } else if (success) {
        finalType = 'success';
        finalMessage = success;
      } else if (error) {
        finalType = 'error';
        finalMessage = error;
      } else if (message) {
        // Try to determine type from message content
        const msgLower = message.toLowerCase();
        if (msgLower.includes('success') || msgLower.includes('successfully')) {
          finalType = 'success';
        } else if (msgLower.includes('error') || msgLower.includes('failed') || msgLower.includes('wrong')) {
          finalType = 'error';
        } else if (msgLower.includes('warning') || msgLower.includes('exists') || msgLower.includes('already')) {
          finalType = 'warning';
        } else {
          finalType = 'info';
        }
        finalMessage = message;
      } else if (msg) {
        // Try to determine type from message content
        const msgLower = msg.toLowerCase();
        if (msgLower.includes('success') || msgLower.includes('successfully')) {
          finalType = 'success';
        } else if (msgLower.includes('error') || msgLower.includes('failed') || msgLower.includes('wrong')) {
          finalType = 'error';
        } else if (msgLower.includes('warning') || msgLower.includes('exists') || msgLower.includes('already')) {
          finalType = 'warning';
        } else {
          finalType = 'info';
        }
        finalMessage = msg;
      }
    }

    // Show toast if message exists
    if (finalMessage && finalType) {
      // Validate toast type
      const validTypes = ['success', 'error', 'warning', 'info'];
      if (!validTypes.includes(finalType)) {
        finalType = 'info'; // Default to info if invalid type
      }

      // Show toast notification
      notyf.open({
        type: finalType,
        message: finalMessage,
        duration: finalType === 'error' ? 4000 : 3000, // Errors show longer
        dismissible: true
      });

      // Handle redirect if specified
      if (redirectUrl) {
        setTimeout(function () {
          window.location.href = redirectUrl;
        }, finalType === 'error' ? 4000 : 3000); // Wait for toast to be visible before redirect
      }
    }
  });
})();
