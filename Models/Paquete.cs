using System.Text.Json.Serialization;

namespace SistemaGestionLogistica.Models
{
    public class Paquete
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("pesoKg")]
        public double PesoKg { get; set; }

        [JsonPropertyName("claseClave")]
        public string ClaseClave { get; set; } = string.Empty;

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = EstadoPaquete.Asignado;

        [JsonPropertyName("ruta")]
        public string Ruta { get; set; } = string.Empty;

        // Almacén desde donde sale el paquete
        [JsonPropertyName("origen")]
        public string Origen { get; set; } = string.Empty;

        public Paquete()
        {
        }

        public Paquete(int id, double pesoKg, string claseClave, string estado, string ruta, string origen = "")
        {
            Id = id;
            PesoKg = pesoKg;
            ClaseClave = claseClave;
            Estado = estado;
            Ruta = ruta;
            Origen = origen;
        }

        public Paquete Clonar()
        {
            return new Paquete(Id, PesoKg, ClaseClave, Estado, Ruta, Origen);
        }

        public override string ToString()
        {
            return $"#{Id} [{ClaseClave}] - {PesoKg:0.##} kg - {Estado} - {Origen} -> {Ruta}";
        }
    }
}
