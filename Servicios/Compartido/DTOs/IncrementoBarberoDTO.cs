using System;
using System.Collections.Generic;

namespace Compartido.DTOs
{
    /// <summary>
    /// Incremento de precios por temporada (ej. diciembre): a ciertos barberos se les pasa un valor fijo
    /// de la cuota de la barbería por cada cita Normal hecha en una sede que subió precios.
    /// Se arma desde los parámetros IncrementoBarbero*.
    /// </summary>
    public class IncrementoBarberoDTO
    {
        public decimal Valor { get; set; }

        // Usuario -> fecha desde la que aplica (null = usa FechaInicio)
        public Dictionary<int, DateTime?> Usuarios { get; set; } = new();

        public HashSet<int> Sedes { get; set; } = new();
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        // Texto de la línea del desglose (ej. "Servicios diciembre")
        public string Nombre { get; set; } = "Incremento servicios";

        public bool Activo => Valor > 0 && Usuarios.Count > 0 && Sedes.Count > 0 && FechaInicio.HasValue;
    }
}
