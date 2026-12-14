namespace SistemaGestionLogistica.Models
{
    public static class EstadoPaquete
    {
        public const string Asignado = "Asignado";
        public const string EnCarga = "En carga";
        public const string EnRuta = "En ruta";
        public const string Entregado = "Entregado";

        public static readonly string[] Todos =
        {
            Asignado,
            EnCarga,
            EnRuta,
            Entregado
        };

        public static bool EsValido(string? estado)
        {
            return Normalizar(estado) is not null;
        }

        // Regresa el nombre tal como está definido arriba, o null si no se reconoce
        public static string? Normalizar(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return null;

            string limpio = estado.Trim();
            foreach (string valido in Todos)
            {
                if (string.Equals(limpio, valido, StringComparison.OrdinalIgnoreCase))
                    return valido;
            }

            return null;
        }
    }
}
