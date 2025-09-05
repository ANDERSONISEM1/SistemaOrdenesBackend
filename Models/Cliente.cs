using System.Collections.Generic;

namespace TuProyecto.Models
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


/*
USE master;

-- Poner la base de datos en modo de un solo usuario y desconectar a todos
ALTER DATABASE Pedido
SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

-- Borrar la base de datos
DROP DATABASE Pedido;
*/

/*
Parallel crear una nueva migracio inicial 

dotnet ef migrations add InitialCreate

aplicar  la migracion a la base de datos nueva 
dotnet ef database update*/