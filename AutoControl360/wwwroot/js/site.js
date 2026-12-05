// ===== AutoControl 360 - Interacción visual con JavaScript =====
// JavaScript solo se usa para la interfaz; los datos se guardan en SQL Server.

document.addEventListener("DOMContentLoaded", function () {

    // 1. Ocultar automáticamente los mensajes de éxito después de 4 segundos
    const mensajes = document.querySelectorAll(".mensaje-auto");
    mensajes.forEach(function (mensaje) {
        setTimeout(function () {
            const alerta = bootstrap.Alert.getOrCreateInstance(mensaje);
            alerta.close();
        }, 4000);
    });

    // 2. Filtro del listado por texto y por estado
    const txtBuscar = document.getElementById("txtBuscar");
    const cmbFiltroEstado = document.getElementById("cmbFiltroEstado");

    function filtrarTabla() {
        const texto = txtBuscar.value.trim().toLowerCase();
        const estado = cmbFiltroEstado.value;
        const filas = document.querySelectorAll(".fila-mantenimiento");
        let visibles = 0;

        filas.forEach(function (fila) {
            const coincideTexto = fila.textContent.toLowerCase().includes(texto);
            const coincideEstado = estado === "" || fila.dataset.estado === estado;
            const mostrar = coincideTexto && coincideEstado;

            fila.classList.toggle("d-none", !mostrar);
            fila.classList.toggle("fila-resaltada", mostrar && texto !== "");
            if (mostrar) visibles++;
        });

        document.getElementById("lblMostrando").textContent = visibles;
        const filaSinResultados = document.getElementById("filaSinResultados");
        filaSinResultados.classList.toggle("d-none", visibles > 0 || filas.length === 0);
    }

    if (txtBuscar && cmbFiltroEstado) {
        txtBuscar.addEventListener("input", filtrarTabla);
        cmbFiltroEstado.addEventListener("change", filtrarTabla);
    }

    // 3. Contador de caracteres de las observaciones
    const txtObservaciones = document.getElementById("Observaciones");
    const contadorObs = document.getElementById("contadorObs");

    if (txtObservaciones && contadorObs) {
        const actualizarContador = function () {
            contadorObs.textContent = txtObservaciones.value.length;
        };
        txtObservaciones.addEventListener("input", actualizarContador);
        actualizarContador();
    }

    // 4. Confirmación adicional antes de eliminar
    const formEliminar = document.getElementById("formEliminar");
    if (formEliminar) {
        formEliminar.addEventListener("submit", function (evento) {
            if (!confirm("¿Confirma que desea eliminar definitivamente este mantenimiento?")) {
                evento.preventDefault();
            }
        });
    }

    // 5. Confirmar cuando se cancela un mantenimiento desde el listado
    document.querySelectorAll("form[action*='CambiarEstado'] button[value='Cancelado']").forEach(function (boton) {
        boton.addEventListener("click", function (evento) {
            if (!confirm("¿Desea marcar este mantenimiento como Cancelado?")) {
                evento.preventDefault();
            }
        });
    });
});
