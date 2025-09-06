using System.Collections.Generic;

namespace BackendAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public int Existencia { get; set; }

        // Relación con detalle
        public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
    }
}
