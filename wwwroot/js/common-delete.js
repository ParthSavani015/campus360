//// Reusable SweetAlert Delete Function (GLOBAL)
//window.confirmDelete = function (options) {

//  const settings = {
//    title: options.title || 'Are you sure?',
//    text: options.text || "This record will be deleted!",
//    icon: options.icon || 'warning',
//    confirmButtonText: options.confirmText || 'Yes, delete it!',
//    cancelButtonText: options.cancelText || 'Cancel',
//    confirmButtonColor: options.confirmColor || '#d33',
//    cancelButtonColor: options.cancelColor || '#3085d6',
//    url: options.url,           // REQUIRED
//    method: options.method || 'POST'
//  };

//  Swal.fire({
//    title: settings.title,
//    text: settings.text,
//    icon: settings.icon,
//    showCancelButton: true,
//    confirmButtonColor: settings.confirmButtonColor,
//    cancelButtonColor: settings.cancelButtonColor,
//    confirmButtonText: settings.confirmButtonText,
//    cancelButtonText: settings.cancelButtonText
//  }).then((result) => {
//    if (result.isConfirmed) {

//      const form = document.createElement("form");
//      form.method = settings.method;
//      form.action = settings.url;

//      document.body.appendChild(form);
//      form.submit();
//    }
//  });
//};

// Reusable SweetAlert Delete Function (GLOBAL)
window.confirmDelete = function (options) {

  const settings = {
    title: options.title || 'Are you sure?',
    text: options.text || "This record will be deleted!",
    icon: options.icon || 'warning',
    confirmButtonText: options.confirmText || 'Yes, delete it!',
    cancelButtonText: options.cancelText || 'Cancel',
    confirmButtonColor: options.confirmColor || '#d33',
    cancelButtonColor: options.cancelColor || '#3085d6',
    url: options.url,           // REQUIRED
    method: options.method || 'POST',
    id: options.id              // ✅ REQUIRED
  };

  Swal.fire({
    title: settings.title,
    text: settings.text,
    icon: settings.icon,
    showCancelButton: true,
    confirmButtonColor: settings.confirmButtonColor,
    cancelButtonColor: settings.cancelButtonColor,
    confirmButtonText: settings.confirmButtonText,
    cancelButtonText: settings.cancelButtonText
  }).then((result) => {
    if (result.isConfirmed) {

      const form = document.createElement("form");
      form.method = settings.method;
      form.action = settings.url;

      // ✅ SEND ID
      const input = document.createElement("input");
      input.type = "hidden";
      input.name = "id";
      input.value = settings.id;

      form.appendChild(input);
      document.body.appendChild(form);
      form.submit();
    }
  });
};
