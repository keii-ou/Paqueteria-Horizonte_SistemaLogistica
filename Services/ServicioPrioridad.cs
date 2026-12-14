using System.Text;
using System.Text.Json;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    public enum CriterioPrioridad
    {
        ClaseYPeso,
        PesoDescendente,
        ClaseYId,
        Entregados
    }

    // Ordena los paquetes con nuestra cola de prioridad. Esta lista solo se exporta
    public class ServicioPrioridad
    {
        private static readonly JsonSerializerOptions OpcionesJson = new()
        {
            WriteIndented = true
        };

        public Paquete[] ObtenerListaPrioritaria(Paquete[] paquetes, CriterioPrioridad criterio)
        {
            if (paquetes is null || paquetes.Length == 0)
                return Array.Empty<Paquete>();

            Comparison<Paquete> comparador = criterio switch
            {
                CriterioPrioridad.PesoDescendente => CompararPorPesoDescendente,
                CriterioPrioridad.ClaseYId => CompararPorClaseYId,
                _ => CompararPorClaseYPeso
            };

            // Los entregados salen de la lista normal y solo aparecen en el criterio "Entregados"
            bool soloEntregados = criterio == CriterioPrioridad.Entregados;
            var cola = new ColaPrioridad<Paquete>(comparador, paquetes.Length);
            foreach (Paquete p in paquetes)
            {
                bool entregado = p.Estado == EstadoPaquete.Entregado;
                if (entregado != soloEntregados)
                    continue;

                cola.Enqueue(p.Clonar());
            }

            return cola.ObtenerElementosOrdenados();
        }

        public static int ObtenerRangoClase(string? claseClave)
        {
            if (string.IsNullOrWhiteSpace(claseClave))
                return 99;

            string c = claseClave.Trim().ToLowerInvariant();
            if (c.Contains("crit") || c.Contains("urg")) return 1;
            if (c.Contains("exp")) return 2;
            if (c.Contains("frag")) return 3;
            if (c.Contains("est") || c.Contains("norm")) return 4;
            if (c.Contains("econ") || c.Contains("baj")) return 5;
            return 10;
        }

        public static bool EsUrgente(Paquete paquete) => ObtenerRangoClase(paquete.ClaseClave) == 1;

        public static int CompararPorClaseYPeso(Paquete a, Paquete b)
        {
            int cmpClase = ObtenerRangoClase(a.ClaseClave).CompareTo(ObtenerRangoClase(b.ClaseClave));
            if (cmpClase != 0) return cmpClase;

            int cmpPeso = b.PesoKg.CompareTo(a.PesoKg); // Mayor peso primero dentro de la misma clase
            if (cmpPeso != 0) return cmpPeso;

            return a.Id.CompareTo(b.Id);
        }

        private static int CompararPorPesoDescendente(Paquete a, Paquete b)
        {
            int cmpPeso = b.PesoKg.CompareTo(a.PesoKg);
            return cmpPeso != 0 ? cmpPeso : a.Id.CompareTo(b.Id);
        }

        private static int CompararPorClaseYId(Paquete a, Paquete b)
        {
            int cmpClase = ObtenerRangoClase(a.ClaseClave).CompareTo(ObtenerRangoClase(b.ClaseClave));
            return cmpClase != 0 ? cmpClase : a.Id.CompareTo(b.Id);
        }

        public void ExportarJson(string rutaArchivo, Paquete[] paquetesOrdenados)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("Ruta de archivo inválida.");

            var payload = new
            {
                fechaGeneracion = DateTime.UtcNow,
                totalPaquetes = paquetesOrdenados.Length,
                listaPrioritaria = paquetesOrdenados
            };

            string json = JsonSerializer.Serialize(payload, OpcionesJson);
            File.WriteAllText(rutaArchivo, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        public void ExportarCsv(string rutaArchivo, Paquete[] paquetesOrdenados)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("Ruta de archivo inválida.");

            var sb = new StringBuilder();
            sb.AppendLine("OrdenPrioridad,Id,PesoKg,ClaseClave,Estado,Origen,Destino");

            for (int i = 0; i < paquetesOrdenados.Length; i++)
            {
                Paquete p = paquetesOrdenados[i];
                sb.AppendLine(string.Join(",",
                    i + 1,
                    p.Id,
                    p.PesoKg.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                    EscaparCsv(p.ClaseClave),
                    EscaparCsv(p.Estado),
                    EscaparCsv(p.Origen),
                    EscaparCsv(p.Ruta)));
            }

            File.WriteAllText(rutaArchivo, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string EscaparCsv(string? texto)
        {
            string valor = texto ?? string.Empty;
            if (valor.Contains(',') || valor.Contains('"') || valor.Contains('\n') || valor.Contains('\r'))
            {
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            }
            return valor;
        }
    }
}
