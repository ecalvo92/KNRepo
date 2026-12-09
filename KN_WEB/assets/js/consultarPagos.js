$(function () {

    $('#tablaPagos').DataTable({
        pageLength: 10,
        order: [[0, 'asc']],
        columnDefs: [{ targets: 3, orderable: false, searchable: false }],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.13.8/i18n/es-ES.json'
        }
    });

    const modalDetalle = new bootstrap.Modal(document.getElementById('modalDetallePago'));

    const tablaDetalle = $('#tablaDetallePago').DataTable({
        pageLength: 10,
        order: [[0, 'asc']],
        columns: [
            { data: 'Titulo' },
            { data: 'Autor' },
            { data: 'Cantidad', className: 'text-end' },
            { data: 'Precio', className: 'text-end', render: formatearMonto }
        ],
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.13.8/i18n/es-ES.json'
        }
    });

    function formatearMonto(data, type) {
        return type === 'display' ? '₡' + Number(data).toLocaleString('es-CR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : data;
    }

    $('#tablaPagos').on('click', '.btn-detalle-pago', function () {
        const boton = $(this);

        $('#detallePagoId').text(boton.data('id'));
        $('#detallePagoError').addClass('d-none');
        tablaDetalle.clear().draw();
        modalDetalle.show();

        $.get(boton.data('url'))
            .done(function (data) {
                tablaDetalle.clear().rows.add(data).draw();
            })
            .fail(function () {
                $('#detallePagoError').removeClass('d-none');
            });
    });

});
