// Vista previa del formulario de Crear y Editar. Usa formatearMoneda y plural de site.js.

function campo(formulario, nombre, tipo = '') {
  return formulario.querySelector(`${tipo}[name="Apartamento.${nombre}"]`);
}

// Copia los valores del formulario en la tarjeta de vista previa.
function actualizarVistaPrevia(formulario) {
  const vista = document.querySelector('.preview');
  const numero = campo(formulario, 'Numero').value.trim();
  const habitaciones = Number(campo(formulario, 'Habitaciones').value) || 0;
  const banos = Number(campo(formulario, 'Banos').value) || 0;
  const precio = Number(campo(formulario, 'Precio').value) || 0;
  // El Tag Helper agrega un input oculto con el mismo nombre; aquí se busca la casilla.
  const disponible = campo(formulario, 'Disponible', 'input[type="checkbox"]').checked;
  const residencial = campo(formulario, 'ResidencialId').selectedOptions[0];

  vista.querySelector('[data-vista-numero]').textContent = numero || 'Sin número';
  vista.querySelector('[data-vista-residencial]').textContent =
    residencial && residencial.value !== '0' ? residencial.text : 'Sin residencial';
  vista.querySelector('[data-vista-habitaciones]').textContent = plural(habitaciones, 'habitación', 'habitaciones');
  vista.querySelector('[data-vista-banos]').textContent = plural(banos, 'baño', 'baños');
  vista.querySelector('[data-vista-precio]').textContent = precio > 0 ? formatearMoneda(precio) : 'RD$ —';

  const estado = vista.querySelector('[data-vista-estado]');
  estado.textContent = disponible ? 'Disponible' : 'No disponible';
  estado.classList.toggle('available', disponible);

  // Enciende una ventana por habitación, igual que el bucle @for de _Fachada.cshtml.
  vista.querySelectorAll('.facade-window').forEach((ventana, indice) => {
    ventana.classList.toggle('is-lit', indice < habitaciones);
  });

  // Debajo del campo Precio se lee la cifra con formato: RD$4,500,000.
  formulario.querySelector('[data-precio-texto]').textContent = precio > 0 ? formatearMoneda(precio) : '';
}

const formularioApartamento = document.querySelector('form[data-vista-previa]');
if (formularioApartamento) {
  formularioApartamento.addEventListener('input', () => actualizarVistaPrevia(formularioApartamento));
  formularioApartamento.addEventListener('change', () => actualizarVistaPrevia(formularioApartamento));
  actualizarVistaPrevia(formularioApartamento);
}
