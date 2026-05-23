/**
 * UI Toasts
 */

'use strict';

document.addEventListener('DOMContentLoaded', function (e) {
  // Bootstrap toasts example
  // --------------------------------------------------------------------
  const toastPlacementExample = document.querySelector('.toast-placement-ex'),
    toastPlacementBtn = document.querySelector('#showToastPlacement');
  let selectedType, selectedPlacement, toastPlacement;

  // Dispose toast when open another
  function toastDispose(toast) {
    if (toast && toast._element !== null) {
      if (toastPlacementExample) {
        toastPlacementExample.classList.remove(selectedType);
        DOMTokenList.prototype.remove.apply(toastPlacementExample.classList, selectedPlacement);
      }
      toast.dispose();
    }
  }
  // Placement Button click
  if (toastPlacementBtn) {
    toastPlacementBtn.onclick = function () {
      if (toastPlacement) {
        toastDispose(toastPlacement);
      }
      selectedType = document.querySelector('#selectTypeOpt').value;
      selectedPlacement = document.querySelector('#selectPlacement').value.split(' ');

      toastPlacementExample.classList.add(selectedType);
      DOMTokenList.prototype.add.apply(toastPlacementExample.classList, selectedPlacement);
      toastPlacement = new bootstrap.Toast(toastPlacementExample);
      toastPlacement.show();
    };
  }
});

class CustomNotyf extends Notyf {
  _renderNotification(notification) {
    const card = super._renderNotification(notification);
    if (notification.message) {
      card.message.innerHTML = notification.message;
    }
    return card;
  }
}

const notyf = new CustomNotyf({
  duration: 3000,
  ripple: true,
  dismissible: false,
  position: {
    x: 'right',
    y: 'top'
  },
  types: [
    {
      type: 'success',
      background: '#28c76f',
      icon: {
        className: 'icon-base bx bxs-check-circle icon-md text-white',
        tagName: 'i'
      }
    },
    {
      type: 'error',
      background: '#ea5455',
      icon: {
        className: 'icon-base bx bxs-x-circle icon-md text-white',
        tagName: 'i'
      }
    },
    {
      type: 'warning',
      background: '#ff9f43',
      icon: {
        className: 'icon-base bx bxs-error icon-md text-white',
        tagName: 'i'
      }
    },
    {
      type: 'info',
      background: '#00cfe8',
      icon: {
        className: 'icon-base bx bxs-info-circle icon-md text-white',
        tagName: 'i'
      }
    }
  ]
});
