namespace SistemaGestionLogistica.Models
{
    public static class EstadoCamion
    {
        public const string Disponible = "Disponible";
        public const string EnRuta = "En ruta";
        public const string NoDisponible = "No disponible";
        public const string EnMantenimiento = "En mantenimiento";

        public static readonly string[] Todos =
        {
            Disponible,
            EnRuta,
            NoDisponible,
            EnMantenimiento
        };
    }

    public class Camion
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public double CapacidadKg { get; set; }
        public string Estado { get; set; }
        public string UbicacionActualId { get; set; }

        public Camion(int id, string placa, string modelo, double capacidadKg, string estado, string ubicacionActualId)
        {
            Id = id;
            Placa = placa;
            Modelo = modelo;
            CapacidadKg = capacidadKg;
            Estado = estado;
            UbicacionActualId = ubicacionActualId;
        }
    }
}
