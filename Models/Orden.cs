using System;
using System.Collections.Generic;

namespace BackendAPI.Models
{
    public class Orden
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = null!;
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Pendiente"; // default

        // Relaciones
        public Cliente Cliente { get; set; } = null!;
        public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
    }
}
