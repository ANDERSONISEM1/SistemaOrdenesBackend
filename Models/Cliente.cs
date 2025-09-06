using System.Collections.Generic;

namespace BackendAPI.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        // Obligatorios
        public string PrimerNombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Nit { get; set; } = null!;

        // Opcionales
        public string? SegundoNombre { get; set; }
        public string? SegundoApellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }

        // Relación 1 - N
        public ICollection<Orden> Ordenes { get; set; } = new List<Orden>();
    }
}
