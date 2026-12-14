namespace SistemaGestionLogistica.Models
{
    public class ResultadoRutaDijkstra
    {
        public string OrigenId { get; set; } = string.Empty;
        public string DestinoId { get; set; } = string.Empty;
        public bool ExisteRuta { get; set; }
        public double DistanciaTotal { get; set; }
        public string[] CaminoIds { get; set; } = Array.Empty<string>();
        public string Mensaje { get; set; } = string.Empty;
    }

    public class ResultadoImportacion
    {
        public int TotalLeidos { get; set; }
        public int Agregados { get; set; }
        public int OmitidosDuplicados { get; set; }
        public int OmitidosInvalidos { get; set; }
        public string[] MensajesDetalle { get; set; } = Array.Empty<string>();
    }

    public class PasoSimulacion
    {
        public int Orden { get; set; }
        public int PaqueteId { get; set; }
        public string ClaseClave { get; set; } = string.Empty;
        public string Ruta { get; set; } = string.Empty;
        public double TiempoPasoMin { get; set; }
        public double TiempoAcumuladoMin { get; set; }
        public double TiempoCpuMicrosegundos { get; set; }
    }

    public class ResultadoSimulacion
    {
        public int CantidadPaquetes { get; set; }
        public double TiempoCpuPilaMs { get; set; }
        public double TiempoCpuColaMs { get; set; }
        public double TiempoTotalSimuladoPilaMin { get; set; }
        public double TiempoTotalSimuladoColaMin { get; set; }
        public PasoSimulacion[] PasosPila { get; set; } = Array.Empty<PasoSimulacion>();
        public PasoSimulacion[] PasosCola { get; set; } = Array.Empty<PasoSimulacion>();
    }

    // Una medición: un algoritmo de ordenamiento aplicado a una cantidad de paquetes
    public class MedicionOrdenamiento
    {
        public string Algoritmo { get; set; } = string.Empty;
        public int CantidadDatos { get; set; }
        public double TiempoPromedioMs { get; set; }
        public double TiempoMinimoMs { get; set; }
        public double TiempoMaximoMs { get; set; }
        public long Comparaciones { get; set; }
        public double MemoriaKb { get; set; }
        public bool Verificado { get; set; }
    }

    public class ResultadoBenchmark
    {
        public DateTime Fecha { get; set; }
        public int[] Tamanos { get; set; } = Array.Empty<int>();
        public string[] Algoritmos { get; set; } = Array.Empty<string>();
        public int Repeticiones { get; set; }
        public int Semilla { get; set; }
        public double DuracionTotalMs { get; set; }
        public MedicionOrdenamiento[] Mediciones { get; set; } = Array.Empty<MedicionOrdenamiento>();

        public MedicionOrdenamiento? Obtener(string algoritmo, int cantidad)
        {
            return Array.Find(Mediciones, m => m.Algoritmo == algoritmo && m.CantidadDatos == cantidad);
        }
    }

    public class ProgresoBenchmark
    {
        public int Porcentaje { get; set; }
        public string Etapa { get; set; } = string.Empty;
    }
}
