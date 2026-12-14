using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    // Compara tres algoritmos de ordenamiento sobre paquetes simulados (10k, 50k y 100k).
    // Todos ordenan con la misma regla de la lista prioritaria: clase, luego mayor peso, luego Id.
    public class ServicioBenchmark
    {
        public const string AlgoritmoHeap = "Heap Sort (ColaPrioridad)";
        public const string AlgoritmoMerge = "Merge Sort";
        public const string AlgoritmoQuick = "Quick Sort";

        public static readonly int[] TamanosPredeterminados = { 10_000, 50_000, 100_000 };

        private const int Repeticiones = 5;
        private const int Semilla = 2026;
        private const int TamanoCalentamiento = 20_000;

        private static readonly string[] Clases = { "Urgente", "Express", "Fragil", "Estandar", "Economica" };
        private static readonly string[] Destinos = { "UBI-01", "UBI-02", "UBI-03", "UBI-04", "UBI-05", "UBI-06", "UBI-07" };

        private static readonly (string Nombre, Func<Paquete[], Comparison<Paquete>, Paquete[]> Ordenar)[] Algoritmos =
        {
            (AlgoritmoHeap, OrdenarConHeap),
            (AlgoritmoMerge, OrdenarConMerge),
            (AlgoritmoQuick, OrdenarConQuick)
        };

        // Corre en segundo plano para que la ventana no se congele
        public async Task<ResultadoBenchmark> EjecutarBenchmarkAsync(
            IProgress<ProgresoBenchmark>? progreso = null,
            CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                var swTotal = Stopwatch.StartNew();
                int[] tamanos = TamanosPredeterminados;
                var mediciones = new List<MedicionOrdenamiento>();
                Comparison<Paquete> comparador = CompararClaseYPeso;

                progreso?.Report(new ProgresoBenchmark { Porcentaje = 2, Etapa = "Calentando el compilador JIT..." });
                Calentar(comparador, cancellationToken);

                int totalUnidades = tamanos.Length * Algoritmos.Length;
                int unidad = 0;

                foreach (int n in tamanos)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    progreso?.Report(new ProgresoBenchmark
                    {
                        Porcentaje = 5 + (int)(unidad * 93.0 / totalUnidades),
                        Etapa = $"Generando {n:N0} paquetes simulados..."
                    });

                    Paquete[] datos = GenerarPaquetes(n, Semilla + n);

                    // Orden de referencia con la regla oficial del sistema (no se cronometra)
                    Paquete[] referencia = (Paquete[])datos.Clone();
                    Array.Sort(referencia, ServicioPrioridad.CompararPorClaseYPeso);

                    foreach (var (nombre, ordenar) in Algoritmos)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        progreso?.Report(new ProgresoBenchmark
                        {
                            Porcentaje = 5 + (int)(unidad * 93.0 / totalUnidades),
                            Etapa = $"{nombre} con {n:N0} paquetes ({unidad + 1}/{totalUnidades})..."
                        });

                        mediciones.Add(Medir(nombre, ordenar, datos, referencia, comparador, cancellationToken));
                        unidad++;
                    }
                }

                swTotal.Stop();
                progreso?.Report(new ProgresoBenchmark { Porcentaje = 100, Etapa = "Benchmark finalizado." });

                return new ResultadoBenchmark
                {
                    Fecha = DateTime.Now,
                    Tamanos = tamanos,
                    Algoritmos = Array.ConvertAll(Algoritmos, a => a.Nombre),
                    Repeticiones = Repeticiones,
                    Semilla = Semilla,
                    DuracionTotalMs = Math.Round(swTotal.Elapsed.TotalMilliseconds, 1),
                    Mediciones = mediciones.ToArray()
                };
            }, cancellationToken);
        }

        // Mediciones

        private static void Calentar(Comparison<Paquete> comparador, CancellationToken ct)
        {
            Paquete[] muestra = GenerarPaquetes(TamanoCalentamiento, 7);
            foreach (var (_, ordenar) in Algoritmos)
            {
                for (int i = 0; i < 2; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    ordenar((Paquete[])muestra.Clone(), comparador);
                }
            }
        }

        private static MedicionOrdenamiento Medir(
            string nombre,
            Func<Paquete[], Comparison<Paquete>, Paquete[]> ordenar,
            Paquete[] datos,
            Paquete[] referencia,
            Comparison<Paquete> comparador,
            CancellationToken ct)
        {
            var tiempos = new double[Repeticiones];
            long memoriaBytes = 0;
            Paquete[] ultimo = Array.Empty<Paquete>();

            for (int r = 0; r < Repeticiones; r++)
            {
                ct.ThrowIfCancellationRequested();

                // La copia de entrada y el GC quedan fuera del cronómetro
                Paquete[] entrada = (Paquete[])datos.Clone();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                long memoriaAntes = GC.GetAllocatedBytesForCurrentThread();
                long inicio = Stopwatch.GetTimestamp();
                ultimo = ordenar(entrada, comparador);
                long fin = Stopwatch.GetTimestamp();
                memoriaBytes = GC.GetAllocatedBytesForCurrentThread() - memoriaAntes;

                tiempos[r] = Stopwatch.GetElapsedTime(inicio, fin).TotalMilliseconds;
            }

            // Pasada aparte solo para contar comparaciones (el contador no afecta los tiempos de arriba)
            long comparaciones = 0;
            Comparison<Paquete> contador = (a, b) =>
            {
                comparaciones++;
                return comparador(a, b);
            };
            ordenar((Paquete[])datos.Clone(), contador);

            return new MedicionOrdenamiento
            {
                Algoritmo = nombre,
                CantidadDatos = datos.Length,
                TiempoPromedioMs = Math.Round(tiempos.Average(), 3),
                TiempoMinimoMs = Math.Round(tiempos.Min(), 3),
                TiempoMaximoMs = Math.Round(tiempos.Max(), 3),
                Comparaciones = comparaciones,
                MemoriaKb = Math.Round(memoriaBytes / 1024.0, 1),
                Verificado = CoincideConReferencia(ultimo, referencia)
            };
        }

        private static bool CoincideConReferencia(Paquete[] resultado, Paquete[] referencia)
        {
            if (resultado.Length != referencia.Length)
                return false;

            for (int i = 0; i < referencia.Length; i++)
            {
                if (resultado[i].Id != referencia[i].Id)
                    return false;
            }
            return true;
        }

        // Datos simulados

        // Mismos datos en cada corrida (semilla fija) para que los tres algoritmos reciban lo mismo
        private static Paquete[] GenerarPaquetes(int cantidad, int semilla)
        {
            var azar = new Random(semilla);
            var resultado = new Paquete[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                // Pesos con un decimal: hay empates dentro de una clase y el Id desempata
                double peso = Math.Round(0.5 + azar.NextDouble() * 49.5, 1);
                resultado[i] = new Paquete(
                    id: 100_000 + i,
                    pesoKg: peso,
                    claseClave: Clases[azar.Next(Clases.Length)],
                    estado: EstadoPaquete.EnCarga,
                    ruta: Destinos[azar.Next(Destinos.Length)]);
            }

            return resultado;
        }

        // Misma regla que ServicioPrioridad.CompararPorClaseYPeso, pero con el rango de la clase
        // resuelto sin crear cadenas nuevas, para medir el algoritmo y no el comparador.
        // Al final se valida contra la regla oficial (ver CoincideConReferencia).
        private static int CompararClaseYPeso(Paquete a, Paquete b)
        {
            int cmpClase = RangoClase(a.ClaseClave).CompareTo(RangoClase(b.ClaseClave));
            if (cmpClase != 0) return cmpClase;

            int cmpPeso = b.PesoKg.CompareTo(a.PesoKg);
            if (cmpPeso != 0) return cmpPeso;

            return a.Id.CompareTo(b.Id);
        }

        private static int RangoClase(string clase) => clase switch
        {
            "Urgente" => 1,
            "Express" => 2,
            "Fragil" => 3,
            "Estandar" => 4,
            "Economica" => 5,
            _ => 10
        };

        // Algoritmos

        // El que usa el sistema: montículo binario de ColaPrioridad
        private static Paquete[] OrdenarConHeap(Paquete[] datos, Comparison<Paquete> comparador)
        {
            var cola = new ColaPrioridad<Paquete>(comparador, datos.Length);
            foreach (Paquete p in datos)
                cola.Enqueue(p);

            return cola.ObtenerElementosOrdenados();
        }

        private static Paquete[] OrdenarConMerge(Paquete[] datos, Comparison<Paquete> comparador)
        {
            var auxiliar = new Paquete[datos.Length];
            MergeSort(datos, auxiliar, 0, datos.Length, comparador);
            return datos;
        }

        private static Paquete[] OrdenarConQuick(Paquete[] datos, Comparison<Paquete> comparador)
        {
            QuickSort(datos, 0, datos.Length - 1, comparador);
            return datos;
        }

        // Rango [inicio, fin)
        private static void MergeSort(Paquete[] a, Paquete[] aux, int inicio, int fin, Comparison<Paquete> cmp)
        {
            if (fin - inicio < 2)
                return;

            int medio = inicio + ((fin - inicio) / 2);
            MergeSort(a, aux, inicio, medio, cmp);
            MergeSort(a, aux, medio, fin, cmp);

            Array.Copy(a, inicio, aux, inicio, fin - inicio);
            int izq = inicio;
            int der = medio;
            for (int k = inicio; k < fin; k++)
            {
                if (izq >= medio)
                    a[k] = aux[der++];
                else if (der >= fin)
                    a[k] = aux[izq++];
                else if (cmp(aux[der], aux[izq]) < 0)
                    a[k] = aux[der++];
                else
                    a[k] = aux[izq++];
            }
        }

        // Rango [inicio, fin] con pivote por mediana de tres; lo chico se resuelve por inserción
        private static void QuickSort(Paquete[] a, int inicio, int fin, Comparison<Paquete> cmp)
        {
            while (fin - inicio > 16)
            {
                int medio = inicio + ((fin - inicio) >> 1);
                if (cmp(a[medio], a[inicio]) < 0) Intercambiar(a, medio, inicio);
                if (cmp(a[fin], a[inicio]) < 0) Intercambiar(a, fin, inicio);
                if (cmp(a[fin], a[medio]) < 0) Intercambiar(a, fin, medio);

                Paquete pivote = a[medio];
                int i = inicio;
                int j = fin;
                while (i <= j)
                {
                    while (cmp(a[i], pivote) < 0) i++;
                    while (cmp(pivote, a[j]) < 0) j--;
                    if (i <= j)
                    {
                        Intercambiar(a, i, j);
                        i++;
                        j--;
                    }
                }

                // Se recursa sobre la parte chica y se itera sobre la grande (pila acotada)
                if (j - inicio < fin - i)
                {
                    QuickSort(a, inicio, j, cmp);
                    inicio = i;
                }
                else
                {
                    QuickSort(a, i, fin, cmp);
                    fin = j;
                }
            }

            InsercionSort(a, inicio, fin, cmp);
        }

        private static void InsercionSort(Paquete[] a, int inicio, int fin, Comparison<Paquete> cmp)
        {
            for (int i = inicio + 1; i <= fin; i++)
            {
                Paquete actual = a[i];
                int j = i - 1;
                while (j >= inicio && cmp(a[j], actual) > 0)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = actual;
            }
        }

        private static void Intercambiar(Paquete[] a, int i, int j)
        {
            Paquete temp = a[i];
            a[i] = a[j];
            a[j] = temp;
        }

        // Reporte de texto

        public static string ConstruirReporte(ResultadoBenchmark r)
        {
            var sb = new StringBuilder();
            string linea = new string('=', 78);
            string sub = new string('-', 78);

            sb.AppendLine(linea);
            sb.AppendLine("REPORTE DE BENCHMARK - ORDENAMIENTO DE PAQUETES");
            sb.AppendLine(linea);
            sb.AppendLine($"Fecha de ejecución : {r.Fecha:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Equipo             : {Environment.ProcessorCount} núcleos lógicos, {RuntimeInformation.OSDescription}");
            sb.AppendLine($"Runtime            : {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.ProcessArchitecture})");
            sb.AppendLine($"Duración del test  : {r.DuracionTotalMs / 1000.0:0.00} s");
#if DEBUG
            sb.AppendLine();
            sb.AppendLine("AVISO: la aplicación está compilada en Debug. Los tiempos son mayores y menos");
            sb.AppendLine("estables que en Release; para cifras definitivas ejecute en configuración Release.");
#endif
            sb.AppendLine();

            sb.AppendLine("1. METODOLOGÍA");
            sb.AppendLine(sub);
            sb.AppendLine($"- Datos simulados: {string.Join(", ", r.Tamanos.Select(t => t.ToString("N0")))} paquetes con clase, peso e Id");
            sb.AppendLine($"  generados con semilla fija ({r.Semilla} + tamaño): los tres algoritmos reciben exactamente");
            sb.AppendLine("  los mismos datos y la corrida es reproducible.");
            sb.AppendLine("- Criterio de orden: clase (Urgente > Express > Frágil > Estándar > Económica), después");
            sb.AppendLine("  mayor peso primero y, a igualdad, menor Id (el de la lista prioritaria del sistema).");
            sb.AppendLine("- Algoritmos comparados:");
            sb.AppendLine("    * Heap Sort: montículo binario de ColaPrioridad (insertar todo y extraer en orden).");
            sb.AppendLine("    * Merge Sort: divide y vencerás con arreglo auxiliar, estable.");
            sb.AppendLine("    * Quick Sort: pivote por mediana de tres e inserción en tramos de 16 o menos.");
            sb.AppendLine($"- Cada combinación se mide {r.Repeticiones} veces tras un calentamiento del JIT; se reporta promedio,");
            sb.AppendLine("  mínimo y máximo. La copia de entrada y el GC quedan fuera del cronómetro.");
            sb.AppendLine("- Las comparaciones se cuentan en una pasada aparte para no alterar los tiempos.");
            sb.AppendLine("- Verificación: cada resultado se compara posición por posición contra Array.Sort con la");
            sb.AppendLine("  regla oficial ServicioPrioridad.CompararPorClaseYPeso.");
            sb.AppendLine("- Todo corre en un solo hilo; se mide el algoritmo, no el paralelismo.");
            sb.AppendLine();

            sb.AppendLine("2. TIEMPO DE EJECUCIÓN (ms, promedio; entre paréntesis mínimo - máximo)");
            sb.AppendLine(sub);
            EscribirTabla(sb, r, m => $"{m.TiempoPromedioMs:N1} ({m.TiempoMinimoMs:N1}-{m.TiempoMaximoMs:N1})");
            sb.AppendLine();

            sb.AppendLine("3. COMPARACIONES REALIZADAS");
            sb.AppendLine(sub);
            EscribirTabla(sb, r, m => m.Comparaciones.ToString("N0"));
            sb.AppendLine();

            sb.AppendLine("4. MEMORIA ASIGNADA DURANTE EL ORDENAMIENTO (KB)");
            sb.AppendLine(sub);
            EscribirTabla(sb, r, m => m.MemoriaKb.ToString("N0"));
            sb.AppendLine();

            sb.AppendLine("5. ESCALAMIENTO (cuánto crece el tiempo al crecer los datos)");
            sb.AppendLine(sub);
            int n0 = r.Tamanos[0];
            var cabecera = new StringBuilder("Algoritmo".PadRight(28));
            for (int t = 1; t < r.Tamanos.Length; t++)
                cabecera.Append($"{n0 / 1000}k -> {r.Tamanos[t] / 1000}k".PadLeft(14));
            sb.AppendLine(cabecera.ToString());

            foreach (string alg in r.Algoritmos)
            {
                var fila = new StringBuilder(alg.PadRight(28));
                MedicionOrdenamiento? basal = r.Obtener(alg, n0);
                for (int t = 1; t < r.Tamanos.Length; t++)
                {
                    MedicionOrdenamiento? m = r.Obtener(alg, r.Tamanos[t]);
                    string factor = basal is null || m is null || basal.TiempoPromedioMs <= 0
                        ? "-"
                        : $"x{m.TiempoPromedioMs / basal.TiempoPromedioMs:0.00}";
                    fila.Append(factor.PadLeft(14));
                }
                sb.AppendLine(fila.ToString());
            }

            var teorico = new StringBuilder("Teórico O(n log n)".PadRight(28));
            for (int t = 1; t < r.Tamanos.Length; t++)
                teorico.Append($"x{FactorNLogN(n0, r.Tamanos[t]):0.00}".PadLeft(14));
            sb.AppendLine(teorico.ToString());
            sb.AppendLine("Un factor cercano al teórico indica que el algoritmo escala como n log n; mucho mayor");
            sb.AppendLine("suele deberse a la caché del procesador y al recolector de basura.");
            sb.AppendLine();

            sb.AppendLine("6. RANKING POR TAMAÑO (de más rápido a más lento)");
            sb.AppendLine(sub);
            foreach (int n in r.Tamanos)
            {
                MedicionOrdenamiento[] orden = r.Mediciones
                    .Where(m => m.CantidadDatos == n)
                    .OrderBy(m => m.TiempoPromedioMs)
                    .ToArray();
                if (orden.Length == 0) continue;

                double mejor = Math.Max(0.001, orden[0].TiempoPromedioMs);
                string texto = string.Join("  >  ", orden.Select((m, i) =>
                    i == 0 ? $"{m.Algoritmo} ({m.TiempoPromedioMs:N1} ms)"
                           : $"{m.Algoritmo} ({m.TiempoPromedioMs:N1} ms, {m.TiempoPromedioMs / mejor:0.00}x)"));
                sb.AppendLine($"{n,9:N0} paquetes: {texto}");
            }
            sb.AppendLine();

            sb.AppendLine("7. CONCLUSIONES");
            sb.AppendLine(sub);
            EscribirConclusiones(sb, r);
            sb.AppendLine();

            sb.AppendLine("8. LIMITACIONES");
            sb.AppendLine(sub);
            sb.AppendLine("- Los tiempos dependen del equipo y de lo que esté corriendo en paralelo; use las");
            sb.AppendLine("  proporciones entre algoritmos más que los milisegundos absolutos.");
            sb.AppendLine("- Los datos son aleatorios. Con entradas casi ordenadas o muy repetidas el resultado");
            sb.AppendLine("  podría cambiar (por ejemplo, Merge Sort y Quick Sort reaccionan distinto).");
            sb.AppendLine("- Este test ordena una vez todo el lote. El sistema real también usa la cola para");
            sb.AppendLine("  insertar y extraer paquetes uno a uno, donde el montículo tiene ventaja sobre los");
            sb.AppendLine("  otros dos, que exigen reordenar todo.");
            sb.AppendLine(linea);

            return sb.ToString();
        }

        private static void EscribirTabla(StringBuilder sb, ResultadoBenchmark r, Func<MedicionOrdenamiento, string> formato)
        {
            const int anchoNombre = 28;
            const int anchoCelda = 24;

            var cab = new StringBuilder("Algoritmo".PadRight(anchoNombre));
            foreach (int n in r.Tamanos)
                cab.Append($"{n:N0}".PadLeft(anchoCelda));
            sb.AppendLine(cab.ToString());

            foreach (string alg in r.Algoritmos)
            {
                var fila = new StringBuilder(alg.PadRight(anchoNombre));
                foreach (int n in r.Tamanos)
                {
                    MedicionOrdenamiento? m = r.Obtener(alg, n);
                    fila.Append((m is null ? "-" : formato(m)).PadLeft(anchoCelda));
                }
                sb.AppendLine(fila.ToString());
            }
        }

        private static double FactorNLogN(int desde, int hasta)
        {
            return (hasta * Math.Log(hasta)) / (desde * Math.Log(desde));
        }

        private static void EscribirConclusiones(StringBuilder sb, ResultadoBenchmark r)
        {
            int nMax = r.Tamanos[^1];
            MedicionOrdenamiento[] ultimos = r.Mediciones
                .Where(m => m.CantidadDatos == nMax)
                .OrderBy(m => m.TiempoPromedioMs)
                .ToArray();

            if (ultimos.Length == 0)
            {
                sb.AppendLine("- No hay mediciones suficientes para concluir.");
                return;
            }

            MedicionOrdenamiento rapido = ultimos[0];
            MedicionOrdenamiento lento = ultimos[^1];
            double razon = lento.TiempoPromedioMs / Math.Max(0.001, rapido.TiempoPromedioMs);

            sb.AppendLine($"- Con {nMax:N0} paquetes el más rápido fue {rapido.Algoritmo} ({rapido.TiempoPromedioMs:N1} ms) y el");
            sb.AppendLine($"  más lento {lento.Algoritmo} ({lento.TiempoPromedioMs:N1} ms): {razon:0.00} veces más tiempo.");

            var ganadores = r.Tamanos
                .Select(n => r.Mediciones.Where(m => m.CantidadDatos == n).OrderBy(m => m.TiempoPromedioMs).FirstOrDefault()?.Algoritmo)
                .Where(a => a is not null)
                .Distinct()
                .ToArray();
            if (ganadores.Length == 1)
                sb.AppendLine($"- {ganadores[0]} fue el más rápido en todos los tamaños probados.");
            else
                sb.AppendLine("- El algoritmo más rápido cambió según el tamaño: " + string.Join(", ", ganadores) + ".");

            MedicionOrdenamiento menosComp = ultimos.OrderBy(m => m.Comparaciones).First();
            sb.AppendLine($"- Menos comparaciones con {nMax:N0}: {menosComp.Algoritmo} ({menosComp.Comparaciones:N0}). Menos comparaciones no");
            sb.AppendLine("  siempre significa menos tiempo: también cuentan los accesos a memoria y las copias.");

            MedicionOrdenamiento menosMem = ultimos.OrderBy(m => m.MemoriaKb).First();
            MedicionOrdenamiento masMem = ultimos.OrderByDescending(m => m.MemoriaKb).First();
            sb.AppendLine($"- Memoria: {menosMem.Algoritmo} usó la menor ({menosMem.MemoriaKb:N0} KB) y {masMem.Algoritmo} la mayor");
            sb.AppendLine($"  ({masMem.MemoriaKb:N0} KB) con {nMax:N0} paquetes.");

            int fallidos = r.Mediciones.Count(m => !m.Verificado);
            if (fallidos == 0)
                sb.AppendLine("- Verificación: todos los resultados coinciden con el orden de referencia.");
            else
                sb.AppendLine($"- ATENCIÓN: {fallidos} medición(es) NO coinciden con el orden de referencia; revisar el algoritmo.");
        }
    }
}
