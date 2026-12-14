using System.Text.Json;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Services
{
    public class ServicioPaquetes
    {
        private readonly ListaEnlazada<Paquete> _paquetes = new();
        private readonly ServicioGrafoMapa _servicioMapa;

        private static readonly JsonSerializerOptions OpcionesJson = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public ServicioPaquetes(ServicioGrafoMapa servicioMapa)
        {
            _servicioMapa = servicioMapa ?? throw new ArgumentNullException(nameof(servicioMapa));
            CargarPaquetesIniciales();
        }

        private void CargarPaquetesIniciales()
        {
            Paquete[] iniciales =
            {
                new(1001, 4.5, "Urgente", EstadoPaquete.Asignado, "UBI-01"),
                new(1002, 12.8, "Estandar", EstadoPaquete.Asignado, "UBI-02"),
                new(1003, 2.3, "Express", EstadoPaquete.Asignado, "UBI-03"),
                new(1004, 18.4, "Fragil", EstadoPaquete.Asignado, "UBI-04"),
                new(1005, 7.0, "Urgente", EstadoPaquete.Asignado, "UBI-05"),
                new(1006, 25.6, "Estandar", EstadoPaquete.Asignado, "UBI-06"),
                new(1007, 1.8, "Express", EstadoPaquete.Asignado, "UBI-07"),
                new(1008, 9.2, "Fragil", EstadoPaquete.Asignado, "CEN-01"),
                new(1009, 15.0, "Estandar", EstadoPaquete.Asignado, "CEN-02"),
                new(1010, 3.6, "Urgente", EstadoPaquete.Asignado, "UBI-01")
            };

            foreach (Paquete p in iniciales)
            {
                CompletarOrigen(p);
                _paquetes.AgregarAlFinal(p);
            }
        }

        // Deja el origen como código de almacén. Si no viene o no es un almacén, se usa el más cercano al destino.
        // Regresa false cuando se tuvo que reemplazar un origen que sí venía escrito.
        private bool CompletarOrigen(Paquete paquete)
        {
            NodoMapa? origen = _servicioMapa.ResolverNodoPorRuta(paquete.Origen);
            if (origen?.Tipo == TipoNodoMapa.Almacen)
            {
                paquete.Origen = origen.Id;
                return true;
            }

            bool veniaVacio = string.IsNullOrWhiteSpace(paquete.Origen);
            paquete.Origen = _servicioMapa.ObtenerAlmacenMasCercano(paquete.Ruta)?.Id ?? string.Empty;
            return veniaVacio;
        }

        public Paquete[] ObtenerTodos() => _paquetes.ToArray();

        public int Cantidad => _paquetes.Cantidad;

        public Paquete? BuscarPorId(int id)
        {
            return _paquetes.Buscar(p => p.Id == id);
        }

        public void ValidarPaquete(Paquete paquete, bool validarRutaEnMapa = true)
        {
            ArgumentNullException.ThrowIfNull(paquete);

            if (paquete.Id <= 0)
                throw new ArgumentOutOfRangeException(nameof(paquete.Id), "El ID del paquete debe ser un entero positivo mayor a 0.");

            if (double.IsNaN(paquete.PesoKg) || double.IsInfinity(paquete.PesoKg) || paquete.PesoKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(paquete.PesoKg), "El peso en kg debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(paquete.ClaseClave))
                throw new ArgumentException("La clase/clave del paquete es obligatoria.");

            string? estadoNormalizado = EstadoPaquete.Normalizar(paquete.Estado);
            if (estadoNormalizado is null)
                throw new ArgumentException(
                    $"Estado inválido '{paquete.Estado}'. Valores permitidos: {string.Join(", ", EstadoPaquete.Todos)}.");

            paquete.Estado = estadoNormalizado;
            paquete.ClaseClave = paquete.ClaseClave.Trim();

            if (string.IsNullOrWhiteSpace(paquete.Ruta))
                throw new ArgumentException("La ruta/ubicación de destino es obligatoria.");

            paquete.Ruta = paquete.Ruta.Trim();

            if (validarRutaEnMapa && _servicioMapa.ResolverNodoPorRuta(paquete.Ruta) is null)
            {
                throw new InvalidOperationException(
                    $"La ruta '{paquete.Ruta}' no corresponde a ningún nodo existente en el mapa de la ciudad.");
            }
        }

        public void AgregarPaquete(Paquete paquete)
        {
            // Todo paquete nuevo empieza como Asignado; los demás estados los pone el flujo de envío
            paquete.Estado = EstadoPaquete.Asignado;
            ValidarPaquete(paquete, validarRutaEnMapa: true);
            CompletarOrigen(paquete);

            if (BuscarPorId(paquete.Id) is not null)
                throw new InvalidOperationException($"Ya existe un paquete registrado con el ID {paquete.Id}.");

            _paquetes.AgregarAlFinal(paquete.Clonar());
        }

        public void EditarPaquete(Paquete paqueteActualizado)
        {
            Paquete actual = BuscarPorId(paqueteActualizado.Id)
                ?? throw new KeyNotFoundException($"No se encontró ningún paquete con el ID {paqueteActualizado.Id}.");
            ImpedirCambiosEnRuta(actual);

            // Editar los datos no cambia la fase en la que va el paquete
            paqueteActualizado.Estado = actual.Estado;
            ValidarPaquete(paqueteActualizado, validarRutaEnMapa: true);
            CompletarOrigen(paqueteActualizado);

            _paquetes.ReemplazarPrimero(
                p => p.Id == paqueteActualizado.Id,
                paqueteActualizado.Clonar());
        }

        public bool EliminarPaquete(int id)
        {
            Paquete? actual = BuscarPorId(id);
            if (actual is not null)
                ImpedirCambiosEnRuta(actual);

            return _paquetes.EliminarPrimero(p => p.Id == id);
        }

        private static void ImpedirCambiosEnRuta(Paquete paquete)
        {
            if (paquete.Estado == EstadoPaquete.EnRuta)
                throw new InvalidOperationException(
                    $"El paquete #{paquete.Id} ya va en ruta. Complete la entrega antes de modificarlo o eliminarlo.");
        }

        public bool CambiarEstado(int id, string nuevoEstado)
        {
            string estado = EstadoPaquete.Normalizar(nuevoEstado)
                ?? throw new ArgumentException(
                    $"Estado inválido '{nuevoEstado}'. Valores permitidos: {string.Join(", ", EstadoPaquete.Todos)}.");

            Paquete? paquete = _paquetes.Buscar(p => p.Id == id);
            if (paquete is null)
                return false;

            paquete.Estado = estado;
            return true;
        }

        public void ExportarCargamentoJson(string rutaArchivo, string? nombreCargamento = null)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("Debe especificar una ruta de archivo válida.");

            var cargamento = new Cargamento
            {
                NombreCargamento = string.IsNullOrWhiteSpace(nombreCargamento)
                    ? "Cargamento Logístico"
                    : nombreCargamento.Trim(),
                FechaExportacion = DateTime.UtcNow,
                Paquetes = _paquetes.ToArray()
            };

            string json = JsonSerializer.Serialize(cargamento, OpcionesJson);
            File.WriteAllText(rutaArchivo, json);
        }

        // Carga un JSON saltándose los IDs que ya existen y avisa qué se omitió
        public ResultadoImportacion ImportarCargamentoJson(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
                throw new FileNotFoundException("El archivo JSON seleccionado no existe.", rutaArchivo);

            string contenido = File.ReadAllText(rutaArchivo);
            if (string.IsNullOrWhiteSpace(contenido))
                throw new InvalidDataException("El archivo JSON está vacío.");

            Cargamento? cargamento;
            try
            {
                cargamento = JsonSerializer.Deserialize<Cargamento>(contenido, OpcionesJson);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"El archivo no tiene un formato JSON de cargamento válido: {ex.Message}", ex);
            }

            if (cargamento?.Paquetes is null)
                throw new InvalidDataException("El archivo JSON no contiene una lista de 'paquetes' válida.");

            var mensajes = new ListaEnlazada<string>();
            int agregados = 0;
            int duplicados = 0;
            int invalidos = 0;

            foreach (Paquete? candidato in cargamento.Paquetes)
            {
                if (candidato is null)
                {
                    invalidos++;
                    mensajes.AgregarAlFinal("Se omitió un elemento nulo dentro del arreglo de paquetes.");
                    continue;
                }

                // Evitar duplicados por ID contra el inventario existente (y contra ítems ya agregados del mismo archivo)
                if (BuscarPorId(candidato.Id) is not null)
                {
                    duplicados++;
                    mensajes.AgregarAlFinal($"Omitido por ID duplicado: Paquete #{candidato.Id}.");
                    continue;
                }

                try
                {
                    // El estado que traiga el archivo se ignora: al cargarse todos entran como Asignado
                    candidato.Estado = EstadoPaquete.Asignado;

                    // Se validan los campos obligatorios; si la ruta no existe en el mapa actual se notifica advertencia.
                    ValidarPaquete(candidato, validarRutaEnMapa: false);
                    NodoMapa? nodo = _servicioMapa.ResolverNodoPorRuta(candidato.Ruta);
                    if (nodo is not null)
                    {
                        candidato.Ruta = nodo.Id;
                    }
                    else
                    {
                        mensajes.AgregarAlFinal(
                            $"Advertencia en paquete #{candidato.Id}: la ruta '{candidato.Ruta}' no existe actualmente en el mapa.");
                    }

                    string origenLeido = candidato.Origen;
                    if (!CompletarOrigen(candidato))
                    {
                        mensajes.AgregarAlFinal(
                            $"Advertencia en paquete #{candidato.Id}: el origen '{origenLeido}' no es un almacén; se usó el más cercano.");
                    }

                    _paquetes.AgregarAlFinal(candidato.Clonar());
                    agregados++;
                }
                catch (Exception ex)
                {
                    invalidos++;
                    mensajes.AgregarAlFinal($"Paquete #{candidato.Id} omitido por datos inválidos: {ex.Message}");
                }
            }

            return new ResultadoImportacion
            {
                TotalLeidos = cargamento.Paquetes.Length,
                Agregados = agregados,
                OmitidosDuplicados = duplicados,
                OmitidosInvalidos = invalidos,
                MensajesDetalle = mensajes.ToArray()
            };
        }
    }
}
