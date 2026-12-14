using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Forms
{
    // Aquí vive el ciclo de envío: selección (En carga), despacho en el grafo (En ruta) y entrega.
    // Los controles están en el diseñador.
    public partial class FormPrincipal
    {
        private readonly ServicioDespacho _servicioDespacho;

        private bool _cargandoSeleccion;
        private bool _actualizandoRutas;

        // Eventos de la tabla de selección

        private void dgvSeleccion_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvSeleccion.IsCurrentCellDirty)
                dgvSeleccion.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvSeleccion_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_cargandoSeleccion)
                ActualizarResumenSeleccion();
        }

        // Paso 1: selección de paquetes

        private void tabPrincipal_SelectedIndexChangedDespacho(object? sender, EventArgs e)
        {
            if (tabPrincipal.SelectedTab == tabSeleccion)
                RefrescarSeleccion();
            else if (tabPrincipal.SelectedTab == tabGrafo)
                RefrescarDespacho();
        }

        private void RefrescarSeleccion()
        {
            _cargandoSeleccion = true;
            try
            {
                dgvSeleccion.Rows.Clear();
                foreach (Paquete p in _servicioDespacho.ObtenerSeleccionables())
                {
                    NodoMapa? nodo = _servicioMapa.ResolverNodoPorRuta(p.Ruta);
                    bool enCarga = p.Estado == EstadoPaquete.EnCarga;

                    int idx = dgvSeleccion.Rows.Add(
                        enCarga,
                        p.Id,
                        p.PesoKg.ToString("0.##"),
                        p.ClaseClave,
                        p.Estado,
                        _servicioMapa.DescribirPunto(p.Origen),
                        nodo is null ? "Aviso: punto inexistente" : _servicioMapa.DescribirPunto(p.Ruta));

                    DataGridViewRow fila = dgvSeleccion.Rows[idx];
                    fila.Tag = p;
                    if (enCarga)
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                }

                dgvSeleccion.ClearSelection();
            }
            finally
            {
                _cargandoSeleccion = false;
            }

            ActualizarResumenSeleccion();
        }

        private void ActualizarResumenSeleccion()
        {
            int marcados = 0;
            double peso = 0;

            foreach (DataGridViewRow fila in dgvSeleccion.Rows)
            {
                if (fila.Cells["Sel"].Value is true && fila.Tag is Paquete p)
                {
                    marcados++;
                    peso += p.PesoKg;
                }
            }

            lblResumenSeleccion.Text =
                $"Mostrando {dgvSeleccion.Rows.Count} paquete(s) disponibles (Asignado / En carga)  |  " +
                $"Marcados para enviar: {marcados}  |  Peso total: {peso:0.##} kg";
        }

        private void MarcarTodasLasFilas(bool valor)
        {
            _cargandoSeleccion = true;
            try
            {
                dgvSeleccion.EndEdit();
                foreach (DataGridViewRow fila in dgvSeleccion.Rows)
                    fila.Cells["Sel"].Value = valor;
            }
            finally
            {
                _cargandoSeleccion = false;
            }

            ActualizarResumenSeleccion();
        }

        private void btnSeleccionarTodos_Click(object? sender, EventArgs e) => MarcarTodasLasFilas(true);

        private void btnLimpiarSeleccion_Click(object? sender, EventArgs e) => MarcarTodasLasFilas(false);

        private void btnConfirmarSeleccion_Click(object? sender, EventArgs e)
        {
            try
            {
                dgvSeleccion.EndEdit();

                var marcados = new ListaEnlazada<int>();
                var desmarcados = new ListaEnlazada<int>();

                foreach (DataGridViewRow fila in dgvSeleccion.Rows)
                {
                    if (fila.Tag is not Paquete p)
                        continue;

                    if (fila.Cells["Sel"].Value is true)
                        marcados.AgregarAlFinal(p.Id);
                    else
                        desmarcados.AgregarAlFinal(p.Id);
                }

                int cambios = _servicioDespacho.ConfirmarSeleccion(marcados.ToArray(), desmarcados.ToArray());

                RefrescarSeleccion();
                RefrescarTablaPaquetes();
                RefrescarListaPrioritaria();
                RefrescarDespacho();

                int enCarga = _servicioDespacho.ContarPorEstado(EstadoPaquete.EnCarga);
                MessageBox.Show(
                    this,
                    cambios == 0
                        ? $"No hubo cambios. Paquetes En carga: {enCarga}."
                        : $"Selección guardada ({cambios} cambio(s)). Paquetes En carga: {enCarga}.\n\n" +
                          "Ahora ve a la pestaña \"Mapa y Grafo\" y pulsa \"Despachar rutas\" para enviarlos.",
                    "Selección de envío",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error en la selección", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Paso 2 y 3: despacho y entrega en el grafo

        private void RefrescarDespacho(int? numeroASeleccionar = null)
        {
            RutaDespacho[] rutas = _servicioDespacho.ObtenerRutasActivas();

            // Las rutas con urgentes siempre salen arriba y se puede dejar solo esas
            RutaDespacho[] visibles = rutas
                .Where(r => !chkSoloUrgentes.Checked || r.TieneUrgentes)
                .OrderByDescending(r => r.TieneUrgentes)
                .ThenBy(r => r.Numero)
                .ToArray();

            _actualizandoRutas = true;
            try
            {
                dgvRutasDespacho.Rows.Clear();
                foreach (RutaDespacho r in visibles)
                {
                    int idx = dgvRutasDespacho.Rows.Add(
                        $"#{r.Numero}",
                        r.DestinoId,
                        r.OrigenId,
                        string.Join(", ", r.Paquetes.Select(p => ServicioPrioridad.EsUrgente(p) ? $"{p.Id} (U)" : $"{p.Id}")),
                        r.DistanciaKm.ToString("0.##"),
                        r.CaminoTexto);

                    DataGridViewRow fila = dgvRutasDespacho.Rows[idx];
                    fila.Tag = r;
                    fila.Cells["RutaCamino"].ToolTipText = r.CaminoTexto;
                    fila.Cells["RutaPaquetes"].ToolTipText = DescribirPaquetes(r);
                    if (r.TieneUrgentes)
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }

                dgvRutasDespacho.ClearSelection();
            }
            finally
            {
                _actualizandoRutas = false;
            }

            txtDetalleRuta.Text = string.Empty;
            RefrescarPaquetesGrafo();

            lblResumenDespacho.Text =
                $"En carga: {_servicioDespacho.ContarPorEstado(EstadoPaquete.EnCarga)}  |  " +
                $"En ruta: {_servicioDespacho.ContarPorEstado(EstadoPaquete.EnRuta)}  |  " +
                $"Entregados: {_servicioDespacho.ContarPorEstado(EstadoPaquete.Entregado)}\n" +
                $"Rutas activas: {rutas.Length} (con urgentes: {rutas.Count(r => r.TieneUrgentes)}). (U) = urgente.";

            if (numeroASeleccionar is not null)
            {
                foreach (DataGridViewRow fila in dgvRutasDespacho.Rows)
                {
                    if (fila.Tag is RutaDespacho r && r.Numero == numeroASeleccionar.Value)
                    {
                        fila.Selected = true;
                        MostrarRuta(r);
                        break;
                    }
                }
            }
        }

        private void dgvRutasDespacho_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoRutas || dgvRutasDespacho.SelectedRows.Count == 0)
                return;

            if (dgvRutasDespacho.SelectedRows[0].Tag is RutaDespacho ruta)
            {
                // Al escoger un camión la tabla de abajo se queda solo con sus paquetes
                cmbFiltroRuta.SelectedItem = EtiquetaRuta(ruta);
                MostrarRuta(ruta);
            }
        }

        // Tabla de paquetes del grafo: por salir, en ruta y entregados

        private static string EtiquetaRuta(RutaDespacho ruta) =>
            ruta.Numero == 0 ? $"Por salir: {ruta.OrigenId} → {ruta.DestinoId}" : $"Ruta #{ruta.Numero}";

        // Primero los camiones que faltan por entregar y, entre ellos, los que llevan urgentes
        private RutaDespacho[] ObtenerRutasDelGrafo()
        {
            return _servicioDespacho.PlanificarRutas(out _)
                .Concat(_servicioDespacho.ObtenerRutasActivas())
                .OrderByDescending(r => r.TieneUrgentes)
                .ThenBy(r => r.Numero)
                .Concat(_servicioDespacho.ObtenerRutasEntregadas())
                .Where(r => !chkSoloUrgentes.Checked || r.TieneUrgentes)
                .ToArray();
        }

        private void RefrescarPaquetesGrafo()
        {
            RutaDespacho[] rutas = ObtenerRutasDelGrafo();
            string? filtroAnterior = cmbFiltroRuta.SelectedItem as string;

            _actualizandoRutas = true;
            try
            {
                // La primera opción (todas las rutas) viene puesta desde el diseñador
                while (cmbFiltroRuta.Items.Count > 1)
                    cmbFiltroRuta.Items.RemoveAt(1);

                foreach (RutaDespacho r in rutas)
                    cmbFiltroRuta.Items.Add(EtiquetaRuta(r));

                int posicion = filtroAnterior is null ? 0 : cmbFiltroRuta.Items.IndexOf(filtroAnterior);
                cmbFiltroRuta.SelectedIndex = Math.Max(posicion, 0);
            }
            finally
            {
                _actualizandoRutas = false;
            }

            LlenarPaquetesGrafo(rutas);
        }

        private void LlenarPaquetesGrafo(RutaDespacho[] rutas)
        {
            string? filtro = cmbFiltroRuta.SelectedIndex > 0 ? cmbFiltroRuta.SelectedItem as string : null;
            var porPrioridad = Comparer<Paquete>.Create(ServicioPrioridad.CompararPorClaseYPeso);

            dgvPaquetesGrafo.Rows.Clear();
            foreach (RutaDespacho ruta in rutas)
            {
                if (filtro is not null && EtiquetaRuta(ruta) != filtro)
                    continue;

                int turno = 1;
                foreach (Paquete p in ruta.Paquetes.OrderBy(x => x, porPrioridad))
                {
                    // Si ya se eliminó del catálogo no tiene caso mostrarlo
                    if (_servicioPaquetes.BuscarPorId(p.Id) is null)
                        continue;

                    int idx = dgvPaquetesGrafo.Rows.Add(
                        EtiquetaRuta(ruta),
                        turno++,
                        p.Id,
                        p.ClaseClave,
                        p.Estado,
                        _servicioMapa.DescribirPunto(p.Origen),
                        _servicioMapa.DescribirPunto(p.Ruta));

                    DataGridViewRow fila = dgvPaquetesGrafo.Rows[idx];
                    fila.Tag = ruta;
                    if (p.Estado == EstadoPaquete.Entregado)
                        fila.DefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                    else if (ServicioPrioridad.EsUrgente(p))
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }
            }

            dgvPaquetesGrafo.ClearSelection();
        }

        private void cmbFiltroRuta_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_actualizandoRutas)
                return;

            RutaDespacho[] rutas = ObtenerRutasDelGrafo();
            LlenarPaquetesGrafo(rutas);

            RutaDespacho? elegida = rutas.FirstOrDefault(r => EtiquetaRuta(r) == cmbFiltroRuta.SelectedItem as string);
            if (elegida is not null)
                MostrarRuta(elegida);
        }

        private void dgvPaquetesGrafo_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPaquetesGrafo.Rows[e.RowIndex].Tag is RutaDespacho ruta)
                MostrarRuta(ruta);
        }

        private void chkSoloUrgentes_CheckedChanged(object? sender, EventArgs e)
        {
            RefrescarDespacho();
            ResaltarRutaEnMapa(null);
        }

        private void MostrarRuta(RutaDespacho ruta)
        {
            txtDetalleRuta.Text = DescribirPaquetes(ruta);
            ResaltarRutaEnMapa(ruta.Camino);
        }

        // Un renglón por paquete, en el orden en que el camión los va dejando
        private string DescribirPaquetes(RutaDespacho ruta)
        {
            var enOrden = ruta.Paquetes
                .OrderBy(p => Array.IndexOf(ruta.Camino.CaminoIds, _servicioMapa.ResolverNodoPorRuta(p.Ruta)?.Id))
                .ThenByDescending(p => ServicioPrioridad.EsUrgente(p));

            return $"Camino: {ruta.CaminoTexto}" + Environment.NewLine +
                string.Join(Environment.NewLine, enOrden.Select(p =>
                    $"#{p.Id} {p.ClaseClave}: {p.Origen} → {_servicioMapa.DescribirPunto(p.Ruta)}"));
        }

        private void ResaltarRutaEnMapa(ResultadoRutaDijkstra? camino)
        {
            _ultimaRutaDijkstra = camino;
            panelMapa.ActualizarDatos(_servicioMapa.ObtenerNodos(), _servicioMapa.ObtenerAristas(), camino);

            if (camino is not null)
            {
                lblResultadoDijkstra.ForeColor = Color.FromArgb(185, 28, 28);
                lblResultadoDijkstra.Text = "Ruta resaltada: " + camino.Mensaje;
            }
            else
            {
                lblResultadoDijkstra.ForeColor = Color.FromArgb(30, 41, 59);
                lblResultadoDijkstra.Text = "Resaltado limpiado. Seleccione nodos para calcular una ruta.";
            }
        }

        private void btnDespacharRutas_Click(object? sender, EventArgs e)
        {
            try
            {
                ResultadoDespacho res = _servicioDespacho.DespacharRutas();

                RefrescarTablaPaquetes();
                RefrescarListaPrioritaria();
                RefrescarSeleccion();
                RefrescarDespacho(res.Rutas.Length > 0 ? res.Rutas[0].Numero : null);

                string avisos = ConstruirTextoAvisos(res.Avisos);

                if (res.PaquetesDespachados == 0)
                {
                    MessageBox.Show(
                        this,
                        "No hay paquetes En carga para despachar. Primero selecciónalos en la pestaña \"Selección de envío\"." + avisos,
                        "Despacho de rutas",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Se despacharon {res.PaquetesDespachados} paquete(s) en {res.Rutas.Length} ruta(s). Ahora están En ruta." + avisos,
                    "Despacho de rutas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al despachar rutas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEntregarRuta_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvRutasDespacho.SelectedRows.Count == 0 || dgvRutasDespacho.SelectedRows[0].Tag is not RutaDespacho ruta)
                {
                    MessageBox.Show(this, "Seleccione una ruta de la tabla de despacho.", "Entrega", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int entregados = _servicioDespacho.ConfirmarEntrega(ruta.Numero);
                TrasEntrega();

                MessageBox.Show(
                    this,
                    $"Ruta #{ruta.Numero} completada: {entregados} paquete(s) pasaron a Entregado.",
                    "Entrega",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al confirmar entrega", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEntregarTodas_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_servicioDespacho.ObtenerRutasActivas().Length == 0)
                {
                    MessageBox.Show(this, "No hay rutas activas. Despache primero los paquetes En carga.", "Entrega", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int entregados = _servicioDespacho.ConfirmarTodasLasEntregas();
                TrasEntrega();

                MessageBox.Show(
                    this,
                    $"Se entregaron {entregados} paquete(s). Todas las rutas quedaron completadas.",
                    "Entrega",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al confirmar entregas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TrasEntrega()
        {
            RefrescarTablaPaquetes();
            RefrescarListaPrioritaria();
            RefrescarSeleccion();
            RefrescarDespacho();
            ResaltarRutaEnMapa(null);
        }

        private static string ConstruirTextoAvisos(string[] avisos)
        {
            if (avisos.Length == 0)
                return string.Empty;

            const int maximo = 8;
            string texto = "\n\nAvisos:\n" + string.Join("\n", avisos.Take(maximo));
            if (avisos.Length > maximo)
                texto += $"\n... y {avisos.Length - maximo} aviso(s) más.";

            return texto;
        }
    }
}
