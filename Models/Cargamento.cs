using System.Text.Json.Serialization;

namespace SistemaGestionLogistica.Models
{
    // Así se ve el archivo JSON que se exporta e importa
    public class Cargamento
    {
        [JsonPropertyName("nombreCargamento")]
        public string NombreCargamento { get; set; } = "Cargamento General";

        [JsonPropertyName("fechaExportacion")]
        public DateTime FechaExportacion { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("paquetes")]
        public Paquete[] Paquetes { get; set; } = Array.Empty<Paquete>();
    }
}
