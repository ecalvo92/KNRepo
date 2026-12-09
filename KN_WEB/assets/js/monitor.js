$(function () {

    function crearGrafico(selector, color) {
        const el = document.querySelector(selector);
        if (!el) return;

        const items = JSON.parse(el.dataset.items);

        new ApexCharts(el, {
            series: [{ name: el.dataset.serie, data: items.map(function (i) { return i.Valor; }) }],
            chart: {
                type: 'bar',
                height: 300,
                toolbar: { show: false },
                fontFamily: 'Plus Jakarta Sans, sans-serif'
            },
            colors: [color],
            plotOptions: { bar: { horizontal: true, borderRadius: 4, barHeight: '55%' } },
            dataLabels: { enabled: true },
            xaxis: {
                categories: items.map(function (i) { return i.Nombre; }),
                labels: { formatter: function (val) { return Math.round(val); } },
                stepSize: 1
            },
            yaxis: {
                labels: { maxWidth: 160, style: { colors: '#6C7E75', fontSize: '12px' } }
            },
            grid: { borderColor: '#E9EFEF', strokeDashArray: 4 },
            tooltip: { theme: 'dark' }
        }).render();
    }

    crearGrafico('#grafico-clientes', '#072F1F');
    crearGrafico('#grafico-libros', '#B4F105');

});
