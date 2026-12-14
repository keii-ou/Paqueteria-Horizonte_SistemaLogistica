using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    public class ServicioGrafoMapa
    {
        private readonly GrafoPonderado _grafo = new();
        private readonly ListaEnlazada<Camion> _camiones = new();

        public ServicioGrafoMapa()
        {
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            // 3 Almacenes
            _grafo.AgregarNodo(new NodoMapa("ALM-01", "Almacén Norte", TipoNodoMapa.Almacen, 140, 95));
            _grafo.AgregarNodo(new NodoMapa("ALM-02", "Almacén Sur", TipoNodoMapa.Almacen, 175, 420));
            _grafo.AgregarNodo(new NodoMapa("ALM-03", "Almacén Poniente", TipoNodoMapa.Almacen, 75, 255));

            // 2 Centros de envío
            _grafo.AgregarNodo(new NodoMapa("CEN-01", "Centro Envío Central", TipoNodoMapa.CentroEnvio, 390, 240));
            _grafo.AgregarNodo(new NodoMapa("CEN-02", "Centro Envío Oriente", TipoNodoMapa.CentroEnvio, 650, 195));

            // 7 Ubicaciones urbanas de reparto
            _grafo.AgregarNodo(new NodoMapa("UBI-01", "Zona Centro", TipoNodoMapa.Ubicacion, 420, 110));
            _grafo.AgregarNodo(new NodoMapa("UBI-02", "Zona Industrial", TipoNodoMapa.Ubicacion, 290, 80));
            _grafo.AgregarNodo(new NodoMapa("UBI-03", "Zona Universitaria", TipoNodoMapa.Ubicacion, 540, 340));
            _grafo.AgregarNodo(new NodoMapa("UBI-04", "Zona Comercial", TipoNodoMapa.Ubicacion, 360, 395));
            _grafo.AgregarNodo(new NodoMapa("UBI-05", "Terminal Logística", TipoNodoMapa.Ubicacion, 770, 330));
            _grafo.AgregarNodo(new NodoMapa("UBI-06", "Residencial Norte", TipoNodoMapa.Ubicacion, 610, 80));
            _grafo.AgregarNodo(new NodoMapa("UBI-07", "Parque Tecnológico", TipoNodoMapa.Ubicacion, 785, 130));

            // Conexiones iniciales ponderadas (distancia en km)
            _grafo.AgregarArista("ALM-01", "UBI-02", 4.5);
            _grafo.AgregarArista("ALM-01", "ALM-03", 6.2);
            _grafo.AgregarArista("ALM-03", "CEN-01", 7.8);
            _grafo.AgregarArista("ALM-03", "ALM-02", 5.9);
            _grafo.AgregarArista("ALM-02", "UBI-04", 4.1);
            _grafo.AgregarArista("UBI-02", "UBI-01", 3.8);
            _grafo.AgregarArista("UBI-01", "CEN-01", 3.4);
            _grafo.AgregarArista("UBI-01", "UBI-06", 5.2);
            _grafo.AgregarArista("CEN-01", "UBI-04", 4.6);
            _grafo.AgregarArista("CEN-01", "UBI-03", 4.9);
            _grafo.AgregarArista("CEN-01", "CEN-02", 6.5);
            _grafo.AgregarArista("UBI-06", "CEN-02", 3.7);
            _grafo.AgregarArista("UBI-06", "UBI-07", 4.8);
            _grafo.AgregarArista("CEN-02", "UBI-07", 4.0);
            _grafo.AgregarArista("CEN-02", "UBI-05", 5.3);
            _grafo.AgregarArista("UBI-03", "UBI-05", 6.1);
            _grafo.AgregarArista("UBI-04", "UBI-03", 4.4);

            // 5 Camiones precargados cubriendo los 4 estados requeridos
            _camiones.AgregarAlFinal(new Camion(1, "LOG-101", "Freightliner M2", 4500, EstadoCamion.Disponible, "ALM-01"));
            _camiones.AgregarAlFinal(new Camion(2, "LOG-204", "Isuzu ELF 600", 3200, EstadoCamion.EnRuta, "CEN-01"));
            _camiones.AgregarAlFinal(new Camion(3, "LOG-309", "Kenworth T370", 6000, EstadoCamion.Disponible, "ALM-02"));
            _camiones.AgregarAlFinal(new Camion(4, "LOG-412", "Hino Serie 500", 5000, EstadoCamion.NoDisponible, "ALM-03"));
            _camiones.AgregarAlFinal(new Camion(5, "LOG-518", "Mercedes Atego", 4200, EstadoCamion.EnMantenimiento, "CEN-02"));
        }

        public NodoMapa[] ObtenerNodos() => _grafo.ObtenerNodos();

        public AristaMapa[] ObtenerAristas() => _grafo.ObtenerAristasUnicas();

        public Camion[] ObtenerCamiones() => _camiones.ToArray();

        public bool ExisteNodo(string id) => _grafo.ExisteNodo(id);

        public NodoMapa? ObtenerNodo(string id) => _grafo.ObtenerNodo(id);

        // Acepta tanto el código del nodo como su nombre
        public NodoMapa? ResolverNodoPorRuta(string? ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return null;

            string limpia = ruta.Trim();
            foreach (NodoMapa nodo in _grafo.ObtenerNodos())
            {
                if (string.Equals(nodo.Id, limpia, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(nodo.Nombre, limpia, StringComparison.OrdinalIgnoreCase))
                {
                    return nodo;
                }
            }

            return null;
        }

        public NodoMapa[] ObtenerAlmacenes()
        {
            return _grafo.ObtenerNodos().Where(n => n.Tipo == TipoNodoMapa.Almacen).ToArray();
        }

        // Si el destino no existe o ningún almacén llega hasta él, regresa null
        public NodoMapa? ObtenerAlmacenMasCercano(string? rutaDestino)
        {
            NodoMapa? destino = ResolverNodoPorRuta(rutaDestino);
            if (destino is null)
                return null;

            NodoMapa? cercano = null;
            double mejor = double.PositiveInfinity;
            foreach (NodoMapa almacen in ObtenerAlmacenes())
            {
                ResultadoRutaDijkstra res = _grafo.CalcularRutaMasCorta(almacen.Id, destino.Id);
                if (res.ExisteRuta && res.DistanciaTotal < mejor)
                {
                    mejor = res.DistanciaTotal;
                    cercano = almacen;
                }
            }

            return cercano;
        }

        // Texto "código - nombre" para que las tablas se entiendan sin memorizar los códigos
        public string DescribirPunto(string? ruta)
        {
            NodoMapa? nodo = ResolverNodoPorRuta(ruta);
            if (nodo is not null)
                return $"{nodo.Id} - {nodo.Nombre}";

            return string.IsNullOrWhiteSpace(ruta) ? "Sin asignar" : ruta;
        }

        public void DarAltaArista(string origenId, string destinoId, double peso)
        {
            _grafo.AgregarArista(origenId, destinoId, peso);
        }

        public bool DarBajaArista(string origenId, string destinoId)
        {
            return _grafo.EliminarArista(origenId, destinoId);
        }

        // Primero se revisan todas las conexiones, así no queda un nodo a medias si alguna está mal
        public void AgregarUbicacionConConexiones(
            string id,
            string nombre,
            TipoNodoMapa tipo,
            float posX,
            float posY,
            (string DestinoId, double Peso)[] conexiones)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El identificador de la ubicación es obligatorio.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la ubicación es obligatorio.");

            string idLimpio = id.Trim().ToUpperInvariant();
            if (_grafo.ExisteNodo(idLimpio))
                throw new InvalidOperationException($"Ya existe un punto en el mapa con el ID '{idLimpio}'.");

            if (conexiones is null || conexiones.Length == 0)
                throw new ArgumentException("Debe seleccionar al menos una conexión existente para la nueva ubicación.");

            // Validar todas las conexiones antes de insertar el nodo
            for (int i = 0; i < conexiones.Length; i++)
            {
                string dest = conexiones[i].DestinoId;
                double peso = conexiones[i].Peso;

                if (string.Equals(dest, idLimpio, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Una ubicación no puede conectarse consigo misma.");

                if (!_grafo.ExisteNodo(dest))
                    throw new KeyNotFoundException($"El nodo de conexión '{dest}' no existe en el mapa.");

                if (double.IsNaN(peso) || double.IsInfinity(peso) || peso <= 0)
                    throw new ArgumentOutOfRangeException(nameof(conexiones), $"El peso hacia '{dest}' debe ser mayor a 0.");

                // Evitar duplicados dentro de la misma lista de conexiones
                for (int j = i + 1; j < conexiones.Length; j++)
                {
                    if (string.Equals(dest, conexiones[j].DestinoId, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException($"Conexión repetida hacia el nodo '{dest}'.");
                }
            }

            var nuevoNodo = new NodoMapa(idLimpio, nombre.Trim(), tipo, posX, posY);
            _grafo.AgregarNodo(nuevoNodo);

            foreach ((string destinoId, double peso) in conexiones)
            {
                _grafo.AgregarArista(idLimpio, destinoId, peso);
            }
        }

        public ResultadoRutaDijkstra CalcularRutaMasCorta(string origenId, string destinoId)
        {
            return _grafo.CalcularRutaMasCorta(origenId, destinoId);
        }

        // Si el destino no existe o no hay camino, se usa una distancia de castigo
        public double ObtenerDistanciaMinimaDesdeAlmacen(string rutaDestino)
        {
            NodoMapa? destino = ResolverNodoPorRuta(rutaDestino);
            if (destino is null)
                return 25.0; // Penalización si la ruta no corresponde a un nodo existente

            double mejor = double.PositiveInfinity;
            foreach (NodoMapa nodo in _grafo.ObtenerNodos())
            {
                if (nodo.Tipo == TipoNodoMapa.Almacen)
                {
                    ResultadoRutaDijkstra res = _grafo.CalcularRutaMasCorta(nodo.Id, destino.Id);
                    if (res.ExisteRuta && res.DistanciaTotal < mejor)
                        mejor = res.DistanciaTotal;
                }
            }

            return double.IsPositiveInfinity(mejor) ? 25.0 : mejor;
        }

        public void ActualizarCamion(int camionId, string nuevoEstado, string ubicacionId)
        {
            if (!_grafo.ExisteNodo(ubicacionId))
                throw new KeyNotFoundException($"La ubicación '{ubicacionId}' no existe en el mapa.");

            Camion? camion = _camiones.Buscar(c => c.Id == camionId)
                ?? throw new KeyNotFoundException($"No se encontró el camión con ID {camionId}.");

            camion.Estado = nuevoEstado;
            camion.UbicacionActualId = ubicacionId;
        }
    }
}
