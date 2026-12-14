using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    // Mueve los paquetes de fase: Asignado, En carga, En ruta y Entregado
    public class ServicioDespacho
    {
        private readonly ServicioGrafoMapa _servicioMapa;
        private readonly ServicioPaquetes _servicioPaquetes;
        private readonly ListaEnlazada<RutaDespacho> _rutasActivas = new();
        private readonly ListaEnlazada<RutaDespacho> _rutasEntregadas = new();
        private int _siguienteNumero = 1;

        public ServicioDespacho(ServicioGrafoMapa servicioMapa, ServicioPaquetes servicioPaquetes)
        {
            _servicioMapa = servicioMapa ?? throw new ArgumentNullException(nameof(servicioMapa));
            _servicioPaquetes = servicioPaquetes ?? throw new ArgumentNullException(nameof(servicioPaquetes));
        }

        // Se guardan para que lo ya entregado se siga viendo en la tabla del grafo
        public RutaDespacho[] ObtenerRutasEntregadas() => _rutasEntregadas.ToArray();

        public RutaDespacho[] ObtenerRutasActivas() => _rutasActivas.ToArray();

        public int ContarPorEstado(string estado)
        {
            int total = 0;
            foreach (Paquete p in _servicioPaquetes.ObtenerTodos())
            {
                if (string.Equals(p.Estado, estado, StringComparison.OrdinalIgnoreCase))
                    total++;
            }

            return total;
        }

        // Selección de paquetes

        // Solo se pueden escoger los Asignados y los que ya están En carga
        public Paquete[] ObtenerSeleccionables()
        {
            var lista = new ListaEnlazada<Paquete>();
            foreach (Paquete p in _servicioPaquetes.ObtenerTodos())
            {
                if (p.Estado == EstadoPaquete.Asignado || p.Estado == EstadoPaquete.EnCarga)
                    lista.AgregarAlFinal(p);
            }

            return lista.ToArray();
        }

        // Los marcados pasan a En carga y los desmarcados regresan a Asignado
        public int ConfirmarSeleccion(int[] idsMarcados, int[] idsDesmarcados)
        {
            int cambios = 0;

            foreach (int id in idsMarcados)
            {
                Paquete? p = _servicioPaquetes.BuscarPorId(id);
                if (p is not null && p.Estado == EstadoPaquete.Asignado &&
                    _servicioPaquetes.CambiarEstado(id, EstadoPaquete.EnCarga))
                {
                    cambios++;
                }
            }

            foreach (int id in idsDesmarcados)
            {
                Paquete? p = _servicioPaquetes.BuscarPorId(id);
                if (p is not null && p.Estado == EstadoPaquete.EnCarga &&
                    _servicioPaquetes.CambiarEstado(id, EstadoPaquete.Asignado))
                {
                    cambios++;
                }
            }

            return cambios;
        }

        // Despacho de rutas (grafo)

        // Despacha todo lo que está En carga. Primero se arman las rutas de los urgentes y después se les
        // suben los demás paquetes del mismo almacén cuyo destino quede sobre ese camino (o que pasen por él).
        // Lo que no tiene destino o camino válido se queda En carga y se avisa.
        public ResultadoDespacho DespacharRutas()
        {
            RutaDespacho[] nuevas = PlanificarRutas(out string[] avisos);
            int despachados = 0;

            foreach (RutaDespacho ruta in nuevas)
            {
                ruta.Numero = _siguienteNumero++;
                foreach (Paquete p in ruta.Paquetes)
                {
                    if (_servicioPaquetes.CambiarEstado(p.Id, EstadoPaquete.EnRuta))
                        despachados++;
                }

                _rutasActivas.AgregarAlFinal(ruta);
            }

            return new ResultadoDespacho
            {
                Rutas = nuevas,
                PaquetesDespachados = despachados,
                Avisos = avisos
            };
        }

        // Arma los viajes con lo que está En carga sin cambiar estados, para poder verlos antes de despachar
        public RutaDespacho[] PlanificarRutas(out string[] mensajes)
        {
            var avisos = new ListaEnlazada<string>();
            var pendientes = new ListaEnlazada<(Paquete Paquete, ResultadoRutaDijkstra Camino)>();

            foreach (Paquete p in _servicioPaquetes.ObtenerTodos())
            {
                if (p.Estado != EstadoPaquete.EnCarga)
                    continue;

                NodoMapa? destino = _servicioMapa.ResolverNodoPorRuta(p.Ruta);
                if (destino is null)
                {
                    avisos.AgregarAlFinal($"Paquete #{p.Id}: el destino '{p.Ruta}' no existe en el mapa; sigue En carga.");
                    continue;
                }

                NodoMapa? origen = _servicioMapa.ResolverNodoPorRuta(p.Origen)
                    ?? _servicioMapa.ObtenerAlmacenMasCercano(destino.Id);

                ResultadoRutaDijkstra? camino = origen is null
                    ? null
                    : _servicioMapa.CalcularRutaMasCorta(origen.Id, destino.Id);

                if (camino is null || !camino.ExisteRuta)
                {
                    avisos.AgregarAlFinal($"Paquete #{p.Id}: no hay camino desde su almacén hasta {destino.Id}; sigue En carga.");
                    continue;
                }

                pendientes.AgregarAlFinal((p, camino));
            }

            // Dentro de cada grupo van primero los viajes largos, así los cortos se acomodan encima de ellos
            var ordenados = pendientes
                .OrderByDescending(x => ServicioPrioridad.EsUrgente(x.Paquete))
                .ThenByDescending(x => x.Camino.DistanciaTotal)
                .ThenBy(x => x.Paquete.Id);

            var nuevas = new ListaEnlazada<RutaDespacho>();

            foreach ((Paquete paquete, ResultadoRutaDijkstra camino) in ordenados)
            {
                RutaDespacho ruta = BuscarRutaCompartida(nuevas, camino) ?? CrearRuta(nuevas, camino);

                ruta.Paquetes.AgregarAlFinal(paquete);
                ruta.PaqueteIds.AgregarAlFinal(paquete.Id);
                ruta.PesoTotalKg += paquete.PesoKg;
                if (ServicioPrioridad.EsUrgente(paquete))
                    ruta.CantidadUrgentes++;
            }

            mensajes = avisos.ToArray();
            return nuevas.ToArray();
        }

        private RutaDespacho? BuscarRutaCompartida(ListaEnlazada<RutaDespacho> rutas, ResultadoRutaDijkstra camino)
        {
            // Caso 1: el destino le queda de paso a un camión que ya sale del mismo almacén
            RutaDespacho? ruta = rutas.Buscar(r =>
                r.OrigenId == camino.OrigenId && r.Camino.CaminoIds.Contains(camino.DestinoId));

            if (ruta is not null)
                return ruta;

            // Caso 2: va más lejos, pero pasa por todas las paradas de esa ruta, así que solo se alarga
            ruta = rutas.Buscar(r =>
                r.OrigenId == camino.OrigenId &&
                r.Paquetes.ToArray().All(p => camino.CaminoIds.Contains(_servicioMapa.ResolverNodoPorRuta(p.Ruta)!.Id)));

            if (ruta is not null)
                ruta.Camino = camino;

            return ruta;
        }

        private RutaDespacho CrearRuta(ListaEnlazada<RutaDespacho> rutas, ResultadoRutaDijkstra camino)
        {
            // El número se asigna hasta que el camión sale
            var ruta = new RutaDespacho
            {
                OrigenId = camino.OrigenId,
                Camino = camino
            };

            rutas.AgregarAlFinal(ruta);
            return ruta;
        }

        // Entrega

        // Entrega lo que lleva la ruta y la quita de las activas
        public int ConfirmarEntrega(int numeroRuta)
        {
            RutaDespacho? ruta = _rutasActivas.Buscar(r => r.Numero == numeroRuta);
            if (ruta is null)
                return 0;

            int entregados = 0;
            foreach (int id in ruta.PaqueteIds.ToArray())
            {
                Paquete? p = _servicioPaquetes.BuscarPorId(id);
                if (p is not null && p.Estado == EstadoPaquete.EnRuta &&
                    _servicioPaquetes.CambiarEstado(id, EstadoPaquete.Entregado))
                {
                    entregados++;
                }
            }

            _rutasActivas.EliminarPrimero(r => r.Numero == numeroRuta);
            _rutasEntregadas.AgregarAlFinal(ruta);
            return entregados;
        }

        public int ConfirmarTodasLasEntregas()
        {
            int total = 0;
            foreach (RutaDespacho ruta in _rutasActivas.ToArray())
            {
                total += ConfirmarEntrega(ruta.Numero);
            }

            return total;
        }
    }
}
