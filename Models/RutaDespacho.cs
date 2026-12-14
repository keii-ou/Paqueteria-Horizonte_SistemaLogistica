using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Models
{
    // Un viaje que sale de un almacén y va dejando paquetes por el camino
    public class RutaDespacho
    {
        public int Numero { get; set; }
        public string OrigenId { get; init; } = string.Empty;
        
        // El camino puede alargarse mientras se arma el despacho, si otro paquete va más lejos por la misma ruta
        public ResultadoRutaDijkstra Camino { get; set; } = new();

        public string DestinoId => Camino.DestinoId;

        // Los urgentes se guardan primero porque son los que abren la ruta
        public ListaEnlazada<Paquete> Paquetes { get; } = new();
        public ListaEnlazada<int> PaqueteIds { get; } = new();
        public int CantidadUrgentes { get; set; }
        public bool TieneUrgentes => CantidadUrgentes > 0;
        public double PesoTotalKg { get; set; }

        public int CantidadPaquetes => PaqueteIds.Cantidad;

        public double DistanciaKm => Camino.DistanciaTotal;

        public string CaminoTexto => string.Join(" → ", Camino.CaminoIds);
    }

    public class ResultadoDespacho
    {
        public RutaDespacho[] Rutas { get; set; } = Array.Empty<RutaDespacho>();
        public int PaquetesDespachados { get; set; }
        public string[] Avisos { get; set; } = Array.Empty<string>();
    }
}
