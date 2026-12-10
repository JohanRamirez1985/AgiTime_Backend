using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Compartido.DTOs
{
    /// <summary>
    /// Desglose de los cortes normales de un barbero (empresa 2) para los informes semanal y de liquidación.
    /// Cada corte cae en una sola línea: sede (propia u otra) + tipo de descuento.
    /// </summary>
    public class DesgloseBarberoDTO
    {
        public string Nombre { get; set; }
        public List<DesgloseLineaDTO> Lineas { get; set; } = new();

        public int TotalCortes => Lineas.Sum(l => l.Cantidad);
        public decimal TotalValor => Lineas.Sum(l => l.Valor);

        /// <summary>
        /// Arma el concepto de la línea según la sede y el descuento de la cita.
        /// - Su sede sin descuento: "Cortes en su sede (Sede)"
        /// - Su sede con descuento: "Cumpleaños" / "Día de la semana promoción" / "Fidelidad X%"
        /// - Otra sede sin descuento: "Otra Sede"
        /// - Otra sede con descuento: "Otra Sede - Cumpleaños" ...
        /// </summary>
        public static (string concepto, int orden) Clasificar(string sedeCorte, string sedeBarbero, bool fidelidad, bool descuento, string tipoDescuento)
        {
            string tipo = TipoDescuento(fidelidad, descuento, tipoDescuento);
            bool otraSede = !string.IsNullOrWhiteSpace(sedeCorte)
                && !string.Equals(sedeCorte.Trim(), (sedeBarbero ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);

            // Orden de impresión: su sede, descuentos en su sede, otras sedes
            if (otraSede)
                return (tipo == null ? sedeCorte.Trim() : $"{sedeCorte.Trim()} - {tipo}", 2);

            return tipo == null ? ($"Cortes en su sede ({sedeBarbero})", 0) : (tipo, 1);
        }

        /// <summary>
        /// Agrupa los cortes (concepto, orden, cantidad, valor) en líneas.
        /// </summary>
        public static DesgloseBarberoDTO Armar(string nombre, IEnumerable<(string concepto, int orden, int cantidad, decimal valor)> cortes)
        {
            return new DesgloseBarberoDTO
            {
                Nombre = nombre,
                Lineas = cortes
                    .GroupBy(c => new { c.concepto, c.orden })
                    .OrderBy(g => g.Key.orden)
                    .ThenBy(g => g.Key.concepto)
                    .Select(g => new DesgloseLineaDTO
                    {
                        Concepto = g.Key.concepto,
                        Cantidad = g.Sum(x => x.cantidad),
                        Valor = g.Sum(x => x.valor)
                    })
                    .ToList()
            };
        }

        private static string TipoDescuento(bool fidelidad, bool descuento, string tipoDescuento)
        {
            var tipo = tipoDescuento?.Trim() ?? string.Empty;

            if (fidelidad)
            {
                var texto = tipo.Replace("%", "").Replace(",", ".").Trim();
                return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out var porcentaje)
                    ? $"Fidelidad {porcentaje.ToString("0.##", CultureInfo.InvariantCulture)}%"
                    : "Fidelidad";
            }

            if (descuento)
            {
                if (tipo.Equals("Cumpleanos", StringComparison.OrdinalIgnoreCase))
                    return "Cumpleaños";

                if (tipo.Contains("promoción", StringComparison.OrdinalIgnoreCase) || tipo.Contains("promocion", StringComparison.OrdinalIgnoreCase))
                    return "Día de la semana promoción";
            }

            return null;
        }
    }

    public class DesgloseLineaDTO
    {
        public string Concepto { get; set; }
        public int Cantidad { get; set; }
        public decimal Valor { get; set; }
    }
}
