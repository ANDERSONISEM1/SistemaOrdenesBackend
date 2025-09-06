using System;
using System.Collections.Generic;

namespace BackendAPI.Models
{
    public class Orden
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = null!;
        public int? ClienteId { get; set; }   // 👈 Hacerlo nullable
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Pendiente";

        // Relaciones
        public Cliente? Cliente { get; set; }  
        public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
    }
}


/*
Crea la migración

dotnet ef migrations add Inicial


Actualiza la base de datos

dotnet ef database update*/