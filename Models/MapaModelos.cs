namespace SistemaGestionLogistica.Models
{
    public enum TipoNodoMapa
    {
        Almacen,
        CentroEnvio,
        Ubicacion
    }

    public class NodoMapa
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public TipoNodoMapa Tipo { get; set; }
        public float PosicionX { get; set; }
        public float PosicionY { get; set; }

        public NodoMapa(string id, string nombre, TipoNodoMapa tipo, float posicionX, float posicionY)
        {
            Id = id;
            Nombre = nombre;
            Tipo = tipo;
            PosicionX = posicionX;
            PosicionY = posicionY;
        }

        public string TipoTexto => Tipo switch
        {
            TipoNodoMapa.Almacen => "Almacén",
            TipoNodoMapa.CentroEnvio => "Centro de Envío",
            _ => "Ubicación"
        };

        public override string ToString()
        {
            return $"{Id} - {Nombre} ({TipoTexto})";
        }
    }

    public class AristaMapa
    {
        public string OrigenId { get; }
        public string DestinoId { get; }
        public double Peso { get; }

        public AristaMapa(string origenId, string destinoId, double peso)
        {
            OrigenId = origenId;
            DestinoId = destinoId;
            Peso = peso;
        }

        public override string ToString()
        {
            return $"{OrigenId} <-> {DestinoId} ({Peso:0.##} km)";
        }
    }
}
