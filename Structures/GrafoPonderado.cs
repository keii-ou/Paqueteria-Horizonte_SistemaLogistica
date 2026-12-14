using SistemaGestionLogistica.Models;

namespace SistemaGestionLogistica.Structures
{
    internal sealed class AristaAdyacente
    {
        public string DestinoId { get; }
        public double Peso { get; }

        public AristaAdyacente(string destinoId, double peso)
        {
            DestinoId = destinoId;
            Peso = peso;
        }
    }

    internal sealed class VerticeGrafo
    {
        public NodoMapa Nodo { get; }
        public ListaEnlazada<AristaAdyacente> Adyacentes { get; } = new();

        public VerticeGrafo(NodoMapa nodo)
        {
            Nodo = nodo;
        }
    }

    // Lo que se guarda en la cola mientras corre Dijkstra
    internal readonly struct EstadoDijkstra
    {
        public int IndiceVertice { get; }
        public double Distancia { get; }

        public EstadoDijkstra(int indiceVertice, double distancia)
        {
            IndiceVertice = indiceVertice;
            Distancia = distancia;
        }
    }

    // Grafo no dirigido y con pesos, sin lazos ni aristas repetidas
    public class GrafoPonderado
    {
        private readonly ListaEnlazada<VerticeGrafo> _vertices = new();

        public int CantidadNodos => _vertices.Cantidad;

        public void AgregarNodo(NodoMapa nodo)
        {
            ArgumentNullException.ThrowIfNull(nodo);
            if (string.IsNullOrWhiteSpace(nodo.Id))
                throw new ArgumentException("El identificador del nodo es obligatorio.", nameof(nodo));

            if (BuscarVertice(nodo.Id) is not null)
                throw new InvalidOperationException($"Ya existe un nodo con el identificador '{nodo.Id}'.");

            _vertices.AgregarAlFinal(new VerticeGrafo(nodo));
        }

        public bool ExisteNodo(string id)
        {
            return BuscarVertice(id) is not null;
        }

        public NodoMapa? ObtenerNodo(string id)
        {
            return BuscarVertice(id)?.Nodo;
        }

        public NodoMapa[] ObtenerNodos()
        {
            NodoMapa[] nodos = new NodoMapa[_vertices.Cantidad];
            int i = 0;
            foreach (VerticeGrafo v in _vertices)
            {
                nodos[i++] = v.Nodo;
            }
            return nodos;
        }

        public bool ExisteArista(string origenId, string destinoId)
        {
            VerticeGrafo? origen = BuscarVertice(origenId);
            if (origen is null)
                return false;

            return origen.Adyacentes.Existe(a =>
                string.Equals(a.DestinoId, destinoId, StringComparison.OrdinalIgnoreCase));
        }

        public void AgregarArista(string origenId, string destinoId, double peso)
        {
            if (string.IsNullOrWhiteSpace(origenId) || string.IsNullOrWhiteSpace(destinoId))
                throw new ArgumentException("Debe especificar el nodo origen y el nodo destino.");

            if (string.Equals(origenId.Trim(), destinoId.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("No se permiten lazos (un nodo conectado consigo mismo) en un grafo simple.");

            if (double.IsNaN(peso) || double.IsInfinity(peso) || peso <= 0)
                throw new ArgumentOutOfRangeException(nameof(peso), "El peso/distancia de la arista debe ser mayor a 0.");

            VerticeGrafo? vOrigen = BuscarVertice(origenId)
                ?? throw new KeyNotFoundException($"El nodo origen '{origenId}' no existe en el grafo.");

            VerticeGrafo? vDestino = BuscarVertice(destinoId)
                ?? throw new KeyNotFoundException($"El nodo destino '{destinoId}' no existe en el grafo.");

            if (ExisteArista(vOrigen.Nodo.Id, vDestino.Nodo.Id))
                throw new InvalidOperationException(
                    $"Ya existe una arista entre '{vOrigen.Nodo.Id}' y '{vDestino.Nodo.Id}'. No se permiten aristas repetidas.");

            // Grafo no dirigido: se registra la adyacencia en ambos sentidos.
            vOrigen.Adyacentes.AgregarAlFinal(new AristaAdyacente(vDestino.Nodo.Id, peso));
            vDestino.Adyacentes.AgregarAlFinal(new AristaAdyacente(vOrigen.Nodo.Id, peso));
        }

        public bool EliminarArista(string origenId, string destinoId)
        {
            VerticeGrafo? vOrigen = BuscarVertice(origenId);
            VerticeGrafo? vDestino = BuscarVertice(destinoId);
            if (vOrigen is null || vDestino is null)
                return false;

            bool elimOrigen = vOrigen.Adyacentes.EliminarPrimero(a =>
                string.Equals(a.DestinoId, vDestino.Nodo.Id, StringComparison.OrdinalIgnoreCase));
            bool elimDestino = vDestino.Adyacentes.EliminarPrimero(a =>
                string.Equals(a.DestinoId, vOrigen.Nodo.Id, StringComparison.OrdinalIgnoreCase));

            return elimOrigen || elimDestino;
        }

        public AristaMapa[] ObtenerAristasUnicas()
        {
            var lista = new ListaEnlazada<AristaMapa>();

            foreach (VerticeGrafo v in _vertices)
            {
                foreach (AristaAdyacente ady in v.Adyacentes)
                {
                    // Se compara lexicográficamente para emitir cada par no dirigido una sola vez.
                    if (string.Compare(v.Nodo.Id, ady.DestinoId, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        lista.AgregarAlFinal(new AristaMapa(v.Nodo.Id, ady.DestinoId, ady.Peso));
                    }
                }
            }

            return lista.ToArray();
        }

        // Dijkstra apoyado en nuestra cola de prioridad
        public ResultadoRutaDijkstra CalcularRutaMasCorta(string origenId, string destinoId)
        {
            int total = _vertices.Cantidad;
            if (total == 0)
            {
                return new ResultadoRutaDijkstra
                {
                    OrigenId = origenId,
                    DestinoId = destinoId,
                    ExisteRuta = false,
                    Mensaje = "El grafo no contiene nodos."
                };
            }

            VerticeGrafo[] tablaVertices = _vertices.ToArray();
            int idxOrigen = BuscarIndice(tablaVertices, origenId);
            int idxDestino = BuscarIndice(tablaVertices, destinoId);

            if (idxOrigen < 0 || idxDestino < 0)
            {
                return new ResultadoRutaDijkstra
                {
                    OrigenId = origenId,
                    DestinoId = destinoId,
                    ExisteRuta = false,
                    Mensaje = "Uno o ambos nodos especificados no existen en el mapa."
                };
            }

            if (idxOrigen == idxDestino)
            {
                return new ResultadoRutaDijkstra
                {
                    OrigenId = tablaVertices[idxOrigen].Nodo.Id,
                    DestinoId = tablaVertices[idxDestino].Nodo.Id,
                    ExisteRuta = true,
                    DistanciaTotal = 0,
                    CaminoIds = new[] { tablaVertices[idxOrigen].Nodo.Id },
                    Mensaje = "El origen y destino son el mismo nodo (0 km)."
                };
            }

            double[] distancias = new double[total];
            int[] previos = new int[total];
            bool[] visitados = new bool[total];

            for (int i = 0; i < total; i++)
            {
                distancias[i] = double.PositiveInfinity;
                previos[i] = -1;
            }

            distancias[idxOrigen] = 0;
            var cola = new ColaPrioridad<EstadoDijkstra>((a, b) => a.Distancia.CompareTo(b.Distancia));
            cola.Enqueue(new EstadoDijkstra(idxOrigen, 0));

            while (!cola.EstaVacia)
            {
                EstadoDijkstra actual = cola.Dequeue();
                int u = actual.IndiceVertice;

                if (visitados[u])
                    continue;
                visitados[u] = true;

                if (u == idxDestino)
                    break;

                foreach (AristaAdyacente ady in tablaVertices[u].Adyacentes)
                {
                    int v = BuscarIndice(tablaVertices, ady.DestinoId);
                    if (v < 0 || visitados[v])
                        continue;

                    double nuevaDist = distancias[u] + ady.Peso;
                    if (nuevaDist < distancias[v])
                    {
                        distancias[v] = nuevaDist;
                        previos[v] = u;
                        cola.Enqueue(new EstadoDijkstra(v, nuevaDist));
                    }
                }
            }

            if (double.IsPositiveInfinity(distancias[idxDestino]))
            {
                return new ResultadoRutaDijkstra
                {
                    OrigenId = tablaVertices[idxOrigen].Nodo.Id,
                    DestinoId = tablaVertices[idxDestino].Nodo.Id,
                    ExisteRuta = false,
                    Mensaje = $"No existe una ruta conectada entre {origenId} y {destinoId}."
                };
            }

            // Reconstrucción del camino usando nuestra PilaPersonalizada manual.
            var pilaCamino = new PilaPersonalizada<string>();
            int cursor = idxDestino;
            while (cursor != -1)
            {
                pilaCamino.Push(tablaVertices[cursor].Nodo.Id);
                cursor = previos[cursor];
            }

            string[] camino = pilaCamino.ToArray();
            return new ResultadoRutaDijkstra
            {
                OrigenId = tablaVertices[idxOrigen].Nodo.Id,
                DestinoId = tablaVertices[idxDestino].Nodo.Id,
                ExisteRuta = true,
                DistanciaTotal = distancias[idxDestino],
                CaminoIds = camino,
                Mensaje = $"Ruta óptima encontrada: {string.Join(" -> ", camino)} ({distancias[idxDestino]:0.##} km)."
            };
        }

        private VerticeGrafo? BuscarVertice(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            string limpio = id.Trim();
            return _vertices.Buscar(v => string.Equals(v.Nodo.Id, limpio, StringComparison.OrdinalIgnoreCase));
        }

        private static int BuscarIndice(VerticeGrafo[] vertices, string id)
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                if (string.Equals(vertices[i].Nodo.Id, id, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
    }
}
