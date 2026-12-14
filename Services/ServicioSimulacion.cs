using System.Diagnostics;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    // Reparte el mismo cargamento con una pila y con una cola para comparar tiempos
    public class ServicioSimulacion
    {
        private readonly ServicioGrafoMapa _servicioMapa;

        public ServicioSimulacion(ServicioGrafoMapa servicioMapa)
        {
            _servicioMapa = servicioMapa ?? throw new ArgumentNullException(nameof(servicioMapa));
        }

        public ResultadoSimulacion SimularReparticion(Paquete[] paquetes)
        {
            if (paquetes is null || paquetes.Length == 0)
                throw new InvalidOperationException("No hay paquetes cargados para simular la repartición.");

            // Las distancias se calculan antes para que las dos estructuras partan de lo mismo
            double[] distancias = new double[paquetes.Length];
            for (int i = 0; i < paquetes.Length; i++)
            {
                distancias[i] = _servicioMapa.ObtenerDistanciaMinimaDesdeAlmacen(paquetes[i].Ruta);
            }

            // Simulación con PILA (LIFO)
            var pila = new PilaPersonalizada<Paquete>();
            var swCpuPila = Stopwatch.StartNew();
            for (int i = 0; i < paquetes.Length; i++)
            {
                pila.Push(paquetes[i].Clonar());
            }

            var pasosPila = new PasoSimulacion[paquetes.Length];
            double acumuladoPila = 0;
            int ordenPila = 0;

            while (!pila.EstaVacia)
            {
                long tickInicio = Stopwatch.GetTimestamp();
                Paquete actual = pila.Pop();
                double distKm = _servicioMapa.ObtenerDistanciaMinimaDesdeAlmacen(actual.Ruta);

                // Con pila hay que mover cajas para sacar las de abajo, por eso cada paso cuesta un poco más
                double tiempoManejo = 2.0 + (actual.PesoKg * 0.22) + (ordenPila * 0.35);
                double tiempoViaje = distKm * 1.85;
                double tiempoPaso = Math.Round(tiempoManejo + tiempoViaje, 2);
                acumuladoPila = Math.Round(acumuladoPila + tiempoPaso, 2);

                long tickFin = Stopwatch.GetTimestamp();
                double microSeg = (tickFin - tickInicio) * 1_000_000.0 / Stopwatch.Frequency;

                pasosPila[ordenPila] = new PasoSimulacion
                {
                    Orden = ordenPila + 1,
                    PaqueteId = actual.Id,
                    ClaseClave = actual.ClaseClave,
                    Ruta = actual.Ruta,
                    TiempoPasoMin = tiempoPaso,
                    TiempoAcumuladoMin = acumuladoPila,
                    TiempoCpuMicrosegundos = Math.Round(microSeg, 2)
                };
                ordenPila++;
            }
            swCpuPila.Stop();

            // Simulación con COLA (FIFO)
            var cola = new ColaPersonalizada<Paquete>();
            var swCpuCola = Stopwatch.StartNew();
            for (int i = 0; i < paquetes.Length; i++)
            {
                cola.Enqueue(paquetes[i].Clonar());
            }

            var pasosCola = new PasoSimulacion[paquetes.Length];
            double acumuladoCola = 0;
            int ordenCola = 0;

            while (!cola.EstaVacia)
            {
                long tickInicio = Stopwatch.GetTimestamp();
                Paquete actual = cola.Dequeue();
                double distKm = distancias[ordenCola];

                // Con cola salen en el mismo orden en que se subieron
                double tiempoManejo = 1.5 + (actual.PesoKg * 0.16);
                double tiempoViaje = distKm * 1.55;
                double tiempoPaso = Math.Round(tiempoManejo + tiempoViaje, 2);
                acumuladoCola = Math.Round(acumuladoCola + tiempoPaso, 2);

                long tickFin = Stopwatch.GetTimestamp();
                double microSeg = (tickFin - tickInicio) * 1_000_000.0 / Stopwatch.Frequency;

                pasosCola[ordenCola] = new PasoSimulacion
                {
                    Orden = ordenCola + 1,
                    PaqueteId = actual.Id,
                    ClaseClave = actual.ClaseClave,
                    Ruta = actual.Ruta,
                    TiempoPasoMin = tiempoPaso,
                    TiempoAcumuladoMin = acumuladoCola,
                    TiempoCpuMicrosegundos = Math.Round(microSeg, 2)
                };
                ordenCola++;
            }
            swCpuCola.Stop();

            return new ResultadoSimulacion
            {
                CantidadPaquetes = paquetes.Length,
                TiempoCpuPilaMs = Math.Round(swCpuPila.Elapsed.TotalMilliseconds, 4),
                TiempoCpuColaMs = Math.Round(swCpuCola.Elapsed.TotalMilliseconds, 4),
                TiempoTotalSimuladoPilaMin = acumuladoPila,
                TiempoTotalSimuladoColaMin = acumuladoCola,
                PasosPila = pasosPila,
                PasosCola = pasosCola
            };
        }
    }
}
