function DeleteCierre() {
    // Elimina la clase 'show' para activar la transición de opacidad de 1 a 0
    $('#deleteModal').removeClass('show');

    // Espera a que la transición de CSS finalice antes de poner display: none
    var transitionDuration = parseFloat($('#deleteModal').css('transition-duration')) * 1000; // Obtiene duración en ms
    //console.log("Duración de transición:", transitionDuration, "ms");

    setTimeout(function () {
        $('#deleteModal').css('display', 'none'); // Oculta el modal completamente después de la transición
    }, transitionDuration);
    //return;
}
function DeleteAbrir() {
    $('#deleteModal').css('display', 'flex');
    var triggerReflow = $('#deleteModal')[0].offsetHeight;
    $('#deleteModal').addClass('show');
    //return;
}
function cargajs() {
    $('input[name="selectedID"]').change(function () {
        var idUsuario = $(this).val(); // Obtenemos el ID del usuario seleccionado
        var urlDetalles = $('#btnDetalle').data("form-url"); // Reutilizo la url almacenada en su respectiva vista
        var urlEdit = $('#btnEditar').data("form-url");
        var urlDelete = $('#btnEliminar').data("form-url");

        $('#btnDetalle').attr("data-form-url", urlDetalles + '/' + idUsuario);
        $('#btnEditar').attr("data-form-url", urlEdit + '/' + idUsuario);
        $('#btnEliminar').attr("data-form-url", urlDelete + '/' + idUsuario);

        // Mostrar el div con los enlaces de acción
        // Por alguna razon el checked lo esta tomando de forma inversa (sin el !)
        if (!($(this).prop('checked'))) {
            $('#conteAction').css('display', 'none');
            $('#actionActivo').prop('checked', false);
        }
        else {
            $('#conteAction').css('display', 'flex');
            $('#actionActivo').prop('checked', true);
        }
    });
    // Hace que la fila entera sea clickeable para seleccionar el radio button
    $('.filaget').on('click',function () {
        $('.filaget').css('background-color', '') // Quita el color del fondo de las demas filas
        if (!($(this).find('input[name="selectedID"]').prop('checked'))) {
            $(this).find('input[name="selectedID"]').prop('checked', true).trigger('change');
            $(this).css('background-color', 'rgba(0,0,0,0.8)');
        }
        else {
            $(this).find('input[name="selectedID"]').prop('checked', false).trigger('change');
        }
    });

    $('.accion-link').on('click', function (e) {
        e.preventDefault();
        let url = $(this).attr("data-form-url");
        let nuevoTitulo = $(this).text();
        cargarContenido(url, nuevoTitulo);
    });

    $('#openBorrar').on('click', function (e) { e.preventDefault(); DeleteAbrir(); });
    $('#deleteCancel').on('click', function (e) { e.preventDefault(); DeleteCierre(); });
    $('#cancelDelete').on('click', function (e) { e.preventDefault(); DeleteCierre(); });
    $(window).on('click', function (event) { if ($(event.target).is($('#deleteModal'))) { DeleteCierre(); } });
    $(document).on('keydown', function (event) {
        if (event.key === "Escape") {
            if ($('#deleteModal').hasClass('show')) { // Verifica si tiene la clase 'show'
                DeleteCierre();
            }
        }
    });
    //return;
}