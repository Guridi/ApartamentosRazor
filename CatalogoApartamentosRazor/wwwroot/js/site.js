// Funciones que usan todas las páginas. _Layout.cshtml carga este archivo al final de <body>.

const formatoMoneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
});

// 4500000 → "RD$4,500,000"
function formatearMoneda(valor) {
  return formatoMoneda.format(valor);
}

// plural(1, 'baño', 'baños') → "1 baño"; plural(2, 'baño', 'baños') → "2 baños"
function plural(cantidad, singular, varios) {
  return `${cantidad} ${cantidad === 1 ? singular : varios}`;
}

// Cambia entre el tema claro y el oscuro y recuerda la elección en el navegador.
function alternarTema() {
  const nuevo = document.documentElement.dataset.theme === 'oscuro' ? 'claro' : 'oscuro';
  aplicarTema(nuevo);
  try {
    localStorage.setItem('catalogo:tema', nuevo);
  } catch {
    // Si el navegador bloquea localStorage, el tema solo dura hasta recargar.
  }
}

function aplicarTema(tema) {
  document.documentElement.dataset.theme = tema;
  document.getElementById('boton-tema')
    ?.setAttribute('aria-label', tema === 'oscuro' ? 'Usar tema claro' : 'Usar tema oscuro');
}

// Abre y cierra el menú en pantallas pequeñas.
function alternarMenu() {
  const menu = document.getElementById('menu-principal');
  const abierto = menu.classList.toggle('is-open');
  document.getElementById('boton-menu').setAttribute('aria-expanded', String(abierto));
}

// Detalle.cshtml la llama con onsubmit. Si devuelve false, el formulario no se envía.
function confirmarEliminacion(formulario) {
  return confirm(`¿Eliminar el apartamento ${formulario.dataset.numero}? Esta acción no se puede deshacer.`);
}

// Oculta el aviso verde que muestra el layout después de guardar o eliminar.
function cerrarAviso(aviso) {
  aviso.classList.add('is-leaving');
  setTimeout(() => aviso.remove(), 250);
}

function iniciarSitio() {
  aplicarTema(document.documentElement.dataset.theme);
  document.getElementById('boton-tema')?.addEventListener('click', alternarTema);
  document.getElementById('boton-menu')?.addEventListener('click', alternarMenu);

  const aviso = document.querySelector('[data-aviso]');
  if (aviso) {
    aviso.querySelector('button').addEventListener('click', () => cerrarAviso(aviso));
    setTimeout(() => cerrarAviso(aviso), 6000);
  }

  // Los filtros de Apartamentos se aplican en cuanto cambia un campo.
  document.querySelectorAll('form[data-envio-automatico]').forEach(formulario => {
    formulario.addEventListener('change', () => formulario.requestSubmit());

    // Quita de la URL los filtros vacíos: ?Habitaciones=2 en lugar de ?ResidencialId=&Habitaciones=2…
    formulario.addEventListener('formdata', evento => {
      for (const [nombre, valor] of [...evento.formData]) {
        if (valor === '') evento.formData.delete(nombre);
      }
    });
  });
}

iniciarSitio();
