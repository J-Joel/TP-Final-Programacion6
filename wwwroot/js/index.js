// Efectos
const elementos = document.querySelectorAll(".nav-link"); // Lee los elementos que tiene la clase: nav-link

elementos.forEach(elemento => { // Por cada elemento del array
    elemento.addEventListener("mousemove", (e) => { // Añade el evento: mousemove
        const { x, y } = elemento.getBoundingClientRect();
        elemento.style.setProperty("--x", (e.clientX - x) + "px");
        elemento.style.setProperty("--y", (e.clientY - y) + "px");
    });
});

const partialViewCache = {};
const tituSpan = document.getElementById("tituSpan");

// Funcion encargada de realizar el llamado de Ajax a las acciones HTTP para la carga de html de forma dinamica
function cargarContenido(endpointUrl, titulo) {
    if (partialViewCache[endpointUrl]) {
        console.log(`Cargando contenido para ${endpointUrl} desde CACHÉ.`);
        // Inyectar el HTML directamente desde el caché
        $('#contenido-dinamico').html(partialViewCache[endpointUrl]);
        cargajs(); // Re inyecta enventos js a elementos
        // Actualizar URL y título (siempre es necesario)
        history.pushState(null, titulo, endpointUrl);
        document.title = titulo;
        tituSpan.textContent = titulo;
        // No hay necesidad de hacer la llamada AJAX
        return;
    }

    $.ajax({
        url: endpointUrl,
        type: 'GET',
        // Al usar ajax, por defecto este le añade encabezados
        beforeSend: function () {
            $('#contenido-dinamico').html('<div class="panel-body panel-eff"><p>Cargando...</p></div>');
        },
        success: function (htmlData) {
            partialViewCache[endpointUrl] = htmlData;
            // Inyectar el HTML en el contenedor principal del DOM
            $('#contenido-dinamico').html(htmlData);
            cargajs()

            history.pushState(null, titulo, endpointUrl);
            document.title = titulo;
            tituSpan.textContent = titulo;
        },
        error: function (xhr, status, error) {
            $('#contenido-dinamico').html('<div class="panel-body panel-eff"><p>Error al cargar la pagina.</p></div>');
        }
    });
    return;
}

// Obtiene un titulo a partir de la url (BUG: se recomienda que el titulo se extraiga de las vistas parciales o mejorar AJAX)
function getTitleFromUrl(url) {
    // Eliminar query strings (ej. ?id=123)
    let path = url.split('?')[0];

    // Extraer el último segmento no vacío
    let segments = path.split('/').filter(s => s.length > 0);
    if (segments.length === 0) return 'Inicio';

    let lastSegment = segments[segments.length - 1];

    // Reemplazar guiones por espacios y capitalizar la primera letra
    let cleanedTitle = lastSegment.replace(/-/g, ' ');

    // Capitalizar (ej. 'detalles-producto' -> 'Detalles producto')
    return cleanedTitle.charAt(0).toUpperCase() + cleanedTitle.slice(1);
}

// Evento que actua al presionar los botones de navegacion: atras (BUG) 
window.addEventListener('popstate', function (event) {
    // Obtiene la URL a la que el navegador está intentando volver
    let urlDestino = window.location.pathname + window.location.search;
    let tituloDestino = document.title;
    if (urlDestino === "/") { // Si es el inicio, se redirecciona directamente
        window.location.href = urlDestino
        document.title = tituloDestino;
        return;
    }
    // Llama a la función principal, que ahora maneja el caché
    cargarContenido(urlDestino, tituloDestino);
});

var modal = $('#dynamicModal');
var modalBody = $('#cuerpoModal');
var modalClose = $('#cierreModal');

function CierreModal() {
    modal.removeClass('show');
    var transitionDuration = parseFloat(modal.css('transition-duration')) * 1000;
    setTimeout(function () {
        modal.css('display', 'none');
    }, transitionDuration);
    return;
}
function cargarModal(endpointUrl) {
    if (partialViewCache[endpointUrl]) {
        console.log(`Cargando Modal para ${endpointUrl} desde CACHÉ.`);
        $('#cuerpoModal').html(partialViewCache[endpointUrl]);
        modal.css('display', 'flex');
        var triggerReflow = modal[0].offsetHeight;
        modal.addClass('show');
        return;
    }
    $.ajax({
        url: endpointUrl,
        type: 'GET',
        beforeSend: function () {
            $('#cuerpoModal').html('<div class="panel-body panel-eff"><p>Cargando...</p></div>');
        },
        success: function (htmlData) {
            partialViewCache[endpointUrl] = htmlData;
            $('#cuerpoModal').html(htmlData);
            modal.css('display', 'flex');
            modal.addClass('show');
            return;
        },
        error: function (xhr, status, error) {
            $('#cuerpoModal').html('<div class="panel-body panel-eff"><p>Error al cargar la pagina.</p></div>');
            modal.css('display', 'flex');
            modal.addClass('show');
            return;
        }
    });
}

$(document).ready(function () {    
    // Lee la URL que el servidor ya tiene en la barra de direcciones
    let urlInicial = window.location.pathname + window.location.search;

    // Si la URL es diferente a la página principal, carga el contenido dinámico.
    if (urlInicial !== "/") {
        let titulo = getTitleFromUrl(urlInicial);
        cargarContenido(urlInicial, titulo); // Talvez no sea el nombre esperado (BUG logico: mejorar AJAX)
    }
    $('.btn-move').on('click', function (e) {
        e.preventDefault();
        let url = $(this).data("form-url");
        let nuevoTitulo = $(this).text();
        cargarContenido(url, nuevoTitulo);
        $('#central').prop('checked', false);
    });

    $('#login').on('click', function (e) {
        e.preventDefault();
        let url = $(this).data("form-url");
        cargarModal(url);
        $('#central').prop('checked', false);
    });

    $('#logout').on('click', function (e) {
        e.preventDefault();
        let url = $(this).data("form-url");
        $.ajax({
            url: url,
            type: 'GET',
            success: function (response) {
                window.location.href = "/";
                return;
            }
        });
    });

    modalBody.on('click', '#loginARegistro, #registroALogin', function (event) {
        event.preventDefault();
        var formUrl = $(this).data('form-url');
        cargarModal(formUrl);
    });

    // Si se agrega eventos a elementos que todabia no existen, estos deben ser aplicados a sus contenedores (!!! VERIFICAR !!!)
    // Envio de Peticiones Ajax(Afecta al login y registro)
    modalBody.on('submit', 'form', function (event) {
        event.preventDefault();
        var form = $(this);
        var formUrl = form.attr('action');
        var formMethod = form.attr('method') || 'POST';
        if (form.valid && !form.valid()) {
            return;
        }
        var formData = form.serialize();
        $.ajax({
            url: formUrl,
            type: formMethod,
            data: formData,
            success: function (response, textStatus, jqXHR) {
                if (typeof response === 'string' && response.indexOf('<form') > -1) {
                    // Si recibimos HTML que parece un formulario...
                    modalBody.html(response); // Reemplaza el contenido del modal
                    // === Reinicializar validación para el contenido recién cargado ===
                    var updatedForm = modalBody.find('form');
                    if (updatedForm.length > 0) {
                        updatedForm.removeData('validator');
                        updatedForm.removeData('unobtrusiveValidation');
                    }
                    return;
                }
                // Si es JSON (ej: { success: true, redirect: "/dashboard" })
                // Registro exitoso
                if (typeof response === 'object' && response.success === true && response.redirect) {
                    cargarModal(response.redirect);
                    return;
                }
                // Login exitoso
                if (typeof response === 'object' && response.success === true) {
                    window.location.reload(); // recarga en la pagina ubicada
                    return;
                }
                // Respuesta inesperada
                console.error("Respuesta no manejada:", response);
                modalBody.html('<p class="text-danger">Error inesperado. Recargue la página.</p>');
            },
            error: function (jqXHR, textStatus, errorThrown) {
                console.error("Error AJAX:", textStatus, errorThrown);
                modalBody.html('<p class="text-danger">Error de conexión: ' + errorThrown + '</p>');
            }
        });
    });

    modalClose.on('click', function () { CierreModal(); });
    $(window).on('click', function (event) { if ($(event.target).is(modal)) { CierreModal(); } });
    $(document).on('keydown', function (event) {
        if (event.key === "Escape") {
            if (modal.hasClass('show')) { // Verifica si tiene la clase 'show'
                CierreModal();
            }
        }
    });
});