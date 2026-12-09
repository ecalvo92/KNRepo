using System.Collections.Generic;

namespace KN_WEB.Models
{
    public class MonitorModel
    {
        public int LibrosVendidos { get; set; }
        public decimal TotalRecaudado { get; set; }
        public List<ItemGrafico> TopClientes { get; set; } = new List<ItemGrafico>();
        public List<ItemGrafico> TopLibros { get; set; } = new List<ItemGrafico>();
    }

    public class ItemGrafico
    {
        public string Nombre { get; set; }
        public int Valor { get; set; }
    }
}
