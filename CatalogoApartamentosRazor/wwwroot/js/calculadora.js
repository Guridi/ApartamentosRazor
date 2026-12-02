// Funciones de la calculadora de cuotas. Calculadora.cshtml las llama sin recargar la página.
// Usa formatearMoneda y plural de site.js.

// Cuota fija mensual (sistema francés): cuota = monto · i / (1 − (1 + i)^−meses)
function calcularCuota(monto, tasaAnual, anios) {
  const meses = anios * 12;
  const tasaMensual = tasaAnual / 100 / 12;
  if (monto <= 0 || meses <= 0) return 0;
  if (tasaMensual === 0) return monto / meses;
  return (monto * tasaMensual) / (1 - Math.pow(1 + tasaMensual, -meses));
}

// Recorre los meses del préstamo y suma por año lo pagado a capital y a intereses.
function generarAmortizacion(monto, tasaAnual, anios) {
  const tasaMensual = tasaAnual / 100 / 12;
  const cuota = calcularCuota(monto, tasaAnual, anios);
  const filas = [];
  let saldo = monto;

  for (let anio = 1; anio <= anios; anio++) {
    let capital = 0;
    let intereses = 0;
    for (let mes = 0; mes < 12; mes++) {
      const interes = saldo * tasaMensual;
      const abono = Math.min(cuota - interes, saldo);
      intereses += interes;
      capital += abono;
      saldo -= abono;
    }
    filas.push({ anio, capital, intereses, saldo: Math.max(saldo, 0) });
  }
  return filas;
}

function leerNumero(id) {
  const valor = Number(document.getElementById(id).value);
  return Number.isFinite(valor) && valor > 0 ? valor : 0;
}

function escribir(id, texto) {
  document.getElementById(id).textContent = texto;
}

// Dibuja una fila por año en la tabla de amortización.
function dibujarTabla(filas) {
  const cuerpo = document.getElementById('tabla-amortizacion');
  if (filas.length === 0 || filas[0].capital === 0) {
    cuerpo.innerHTML = '<tr><td colspan="4">Escribe un precio mayor que el inicial para ver la tabla.</td></tr>';
    return;
  }

  cuerpo.replaceChildren(...filas.map(fila => {
    const tr = document.createElement('tr');
    for (const texto of [fila.anio, formatearMoneda(fila.capital), formatearMoneda(fila.intereses), formatearMoneda(fila.saldo)]) {
      const td = document.createElement('td');
      td.textContent = texto;
      tr.append(td);
    }
    return tr;
  }));
}

// Lee los campos, calcula la cuota y actualiza el resumen, la barra y la tabla.
function actualizarCalculadora() {
  const precio = leerNumero('calc-precio');
  const porcentajeInicial = leerNumero('calc-inicial');
  const tasa = leerNumero('calc-tasa');
  const plazo = leerNumero('calc-plazo') || 1;

  const inicial = (precio * porcentajeInicial) / 100;
  const financiado = precio - inicial;
  const cuota = calcularCuota(financiado, tasa, plazo);
  const totalPagado = cuota * plazo * 12;
  const intereses = Math.max(totalPagado - financiado, 0);

  escribir('salida-inicial', `${porcentajeInicial} %`);
  escribir('salida-plazo', plural(plazo, 'año', 'años'));

  if (financiado <= 0) {
    escribir('resultado-cuota', '—');
    escribir('resultado-resumen', 'Escribe un precio para calcular la cuota.');
  } else {
    escribir('resultado-cuota', formatearMoneda(cuota));
    escribir('resultado-resumen', `${plural(plazo * 12, 'pago', 'pagos')} al ${tasa.toLocaleString('es-DO')} % anual`);
  }
  escribir('resultado-inicial', formatearMoneda(inicial));
  escribir('resultado-financiado', formatearMoneda(financiado));
  escribir('resultado-intereses', formatearMoneda(intereses));
  escribir('resultado-total', formatearMoneda(totalPagado));

  // La barra compara cuánto del total es capital y cuánto son intereses.
  const porcentajeCapital = totalPagado > 0 ? (financiado / totalPagado) * 100 : 100;
  document.getElementById('barra-capital').style.width = `${porcentajeCapital}%`;
  document.getElementById('barra-interes').style.width = `${100 - porcentajeCapital}%`;

  dibujarTabla(generarAmortizacion(financiado, tasa, plazo));
}

// Al elegir un apartamento del catálogo, su precio pasa al campo Precio.
function elegirApartamento(lista) {
  const opcion = lista.selectedOptions[0];
  if (opcion?.dataset.precio) {
    document.getElementById('calc-precio').value = opcion.dataset.precio;
  }
  actualizarCalculadora();
}

// Si se escribe otro precio, la lista pasa a "Otro precio".
function cambiarPrecio() {
  const lista = document.getElementById('calc-apartamento');
  const opcion = lista.selectedOptions[0];
  if (opcion?.dataset.precio && Number(opcion.dataset.precio) !== leerNumero('calc-precio')) {
    lista.value = '';
  }
  actualizarCalculadora();
}

// Botón "Restablecer valores": vuelve a los datos iniciales que escribió el servidor en los data-*.
function restablecerCalculadora() {
  const iniciales = document.getElementById('calculadora').dataset;
  document.getElementById('calc-apartamento').value = iniciales.apartamento ?? '';
  document.getElementById('calc-precio').value = iniciales.precio;
  document.getElementById('calc-inicial').value = iniciales.inicial;
  document.getElementById('calc-tasa').value = iniciales.tasa;
  document.getElementById('calc-plazo').value = iniciales.plazo;
  actualizarCalculadora();
}

document.getElementById('calc-apartamento').addEventListener('change', evento => elegirApartamento(evento.target));
document.getElementById('calc-precio').addEventListener('input', cambiarPrecio);
for (const id of ['calc-inicial', 'calc-tasa', 'calc-plazo']) {
  document.getElementById(id).addEventListener('input', actualizarCalculadora);
}
actualizarCalculadora();
