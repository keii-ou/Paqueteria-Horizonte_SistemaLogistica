using System.Windows.Forms.DataVisualization.Charting;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;

namespace SistemaGestionLogistica.Forms
{
    // Ventana principal. Aquí solo se atiende la interfaz, las reglas están en los servicios
    public partial class FormPrincipal : Form
    {
        private readonly ServicioGrafoMapa _servicioMapa;
        private readonly ServicioPaquetes _servicioPaquetes;
        private readonly ServicioSimulacion _servicioSimulacion;
        private readonly ServicioPrioridad _servicioPrioridad;
        private readonly ServicioBenchmark _servicioBenchmark;

        private ResultadoRutaDijkstra? _ultimaRutaDijkstra;
        private ResultadoSimulacion? _ultimaSimulacion;
        private Paquete[] _ultimaListaPrioritaria = Array.Empty<Paquete>();
        private CancellationTokenSource? _ctsBenchmark;

        public FormPrincipal()
        {
            _servicioMapa = new ServicioGrafoMapa();
            _servicioPaquetes = new ServicioPaquetes(_servicioMapa);
            _servicioSimulacion = new ServicioSimulacion(_servicioMapa);
            _servicioPrioridad = new ServicioPrioridad();
            _servicioBenchmark = new ServicioBenchmark();
            _servicioDespacho = new ServicioDespacho(_servicioMapa, _servicioPaquetes);

            InitializeComponent();
            ConstruirVistaBenchmark();
            InicializarDatosEnUI();
        }

        private void InicializarDatosEnUI()
        {
            cmbEstadoCamion.Items.AddRange(EstadoCamion.Todos);
            cmbEstadoCamion.SelectedIndex = 0;

            RefrescarTablaPaquetes();
            RefrescarMapaYCombos();
            RefrescarTablaCamiones();
            RefrescarListaPrioritaria();
            RefrescarSeleccion();
            RefrescarDespacho();
            ActualizarBarraEstado();
        }

        // Menú y eventos del diseñador

        private void tabPrincipal_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tc || e.Index < 0 || e.Index >= tc.TabPages.Count)
                return;

            bool seleccionada = e.Index == tc.SelectedIndex;
            Color fondo = seleccionada ? Color.FromArgb(29, 78, 216) : Color.FromArgb(226, 232, 240);
            Color texto = seleccionada ? Color.White : Color.FromArgb(51, 65, 85);

            using var pincel = new SolidBrush(fondo);
            e.Graphics.FillRectangle(pincel, e.Bounds);

            using var fuente = new Font("Segoe UI", 9.5F, seleccionada ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(
                e.Graphics,
                tc.TabPages[e.Index].Text,
                fuente,
                e.Bounds,
                texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void mnuImportarExportar_Click(object? sender, EventArgs e)
        {
            AbrirFormularioImportarExportar();
        }

        private void mnuSalir_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void mnuModulo_Click(object? sender, EventArgs e)
        {
            if (sender == mnuModPaquetes) tabPrincipal.SelectedTab = tabPaquetes;
            else if (sender == mnuModSeleccion) tabPrincipal.SelectedTab = tabSeleccion;
            else if (sender == mnuModGrafo) tabPrincipal.SelectedTab = tabGrafo;
            else if (sender == mnuModGraficas) tabPrincipal.SelectedTab = tabGraficas;
            else if (sender == mnuModPrioridad) tabPrincipal.SelectedTab = tabPrioridad;
            else if (sender == mnuModBenchmark) tabPrincipal.SelectedTab = tabBenchmark;
        }

        private void btnMostrarTodos_Click(object? sender, EventArgs e)
        {
            RefrescarTablaPaquetes();
        }

        private void btnAbrirImportExport_Click(object? sender, EventArgs e)
        {
            AbrirFormularioImportarExportar();
        }

        private void cmbTipoGraficaSim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarTipoGraficaSimulacion();
        }

        private void btnGenerarPrioridad_Click(object? sender, EventArgs e)
        {
            RefrescarListaPrioritaria();
        }

        private void cmbCriterioPrioridad_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefrescarListaPrioritaria();
        }

        // Pestaña 1: paquetes

        private void RefrescarTablaPaquetes(Paquete[]? filtro = null)
        {
            // Los paquetes entregados ya no se listan aquí, se consultan en el módulo 5 (criterio "Entregados")
            Paquete[] lista = filtro ?? _servicioPaquetes.ObtenerTodos()
                .Where(p => p.Estado != EstadoPaquete.Entregado)
                .ToArray();
            dgvPaquetes.Rows.Clear();

            foreach (Paquete p in lista)
            {
                bool rutaValida = _servicioMapa.ResolverNodoPorRuta(p.Ruta) is not null;
                int filaIdx = dgvPaquetes.Rows.Add(
                    p.Id,
                    p.PesoKg.ToString("0.##"),
                    p.ClaseClave,
                    p.Estado,
                    _servicioMapa.DescribirPunto(p.Origen),
                    _servicioMapa.DescribirPunto(p.Ruta),
                    rutaValida ? "Válida en mapa" : "Aviso: punto inexistente");

                if (!rutaValida)
                {
                    dgvPaquetes.Rows[filaIdx].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    dgvPaquetes.Rows[filaIdx].DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
            }

            ActualizarBarraEstado();
        }

        private void btnBuscarId_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtBuscarId.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show(this, "Ingrese un ID numérico válido mayor a 0.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Paquete? encontrado = _servicioPaquetes.BuscarPorId(id);
            if (encontrado is null)
            {
                MessageBox.Show(this, $"No se encontró ningún paquete con el ID {id}.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (encontrado.Estado == EstadoPaquete.Entregado)
            {
                MessageBox.Show(this, $"El paquete #{id} ya fue entregado. Puede consultarlo en el módulo 5 con el criterio \"Entregados\".", "Paquete entregado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RefrescarTablaPaquetes(new[] { encontrado });
        }

        private void btnAgregarPaquete_Click(object? sender, EventArgs e)
        {
            try
            {
                Paquete[] actuales = _servicioPaquetes.ObtenerTodos();
                int siguienteId = actuales.Length > 0 ? actuales.Max(p => p.Id) + 1 : 1001;

                using var editor = new FormPaqueteEditor(_servicioMapa, null, siguienteId);
                if (editor.ShowDialog(this) == DialogResult.OK && editor.PaqueteResultado is not null)
                {
                    _servicioPaquetes.AgregarPaquete(editor.PaqueteResultado);
                    RefrescarTablaPaquetes();
                    RefrescarListaPrioritaria();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al agregar paquete:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarPaquete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvPaquetes.SelectedRows.Count == 0)
                {
                    MessageBox.Show(this, "Seleccione un paquete de la tabla para editar.", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvPaquetes.SelectedRows[0].Cells["Id"].Value);
                Paquete? existente = _servicioPaquetes.BuscarPorId(id);
                if (existente is null)
                {
                    MessageBox.Show(this, "El paquete seleccionado ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var editor = new FormPaqueteEditor(_servicioMapa, existente);
                if (editor.ShowDialog(this) == DialogResult.OK && editor.PaqueteResultado is not null)
                {
                    _servicioPaquetes.EditarPaquete(editor.PaqueteResultado);
                    RefrescarTablaPaquetes();
                    RefrescarListaPrioritaria();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al editar paquete:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarPaquete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvPaquetes.SelectedRows.Count == 0)
                {
                    MessageBox.Show(this, "Seleccione un paquete de la tabla para eliminar.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvPaquetes.SelectedRows[0].Cells["Id"].Value);
                DialogResult confirm = MessageBox.Show(
                    this,
                    $"¿Está seguro de eliminar el paquete #{id}?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes && _servicioPaquetes.EliminarPaquete(id))
                {
                    RefrescarTablaPaquetes();
                    RefrescarListaPrioritaria();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al eliminar paquete:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirFormularioImportarExportar()
        {
            using var frm = new FormImportarExportar(_servicioPaquetes);
            frm.ShowDialog(this);
            if (frm.HuboCambios)
            {
                RefrescarTablaPaquetes();
                RefrescarListaPrioritaria();
                RefrescarSeleccion();
                RefrescarDespacho();
            }
        }

        // Pestaña 2: grafo y flotilla

        private void RefrescarMapaYCombos()
        {
            NodoMapa[] nodos = _servicioMapa.ObtenerNodos();
            AristaMapa[] aristas = _servicioMapa.ObtenerAristas();

            string? prevOri = cmbAristaOrigen.SelectedItem?.ToString();
            string? prevDes = cmbAristaDestino.SelectedItem?.ToString();
            string? prevDOri = cmbDijkstraOrigen.SelectedItem?.ToString();
            string? prevDDes = cmbDijkstraDestino.SelectedItem?.ToString();

            ComboBox[] combos = { cmbAristaOrigen, cmbAristaDestino, cmbDijkstraOrigen, cmbDijkstraDestino, cmbUbicacionCamion };
            foreach (ComboBox cmb in combos)
            {
                cmb.Items.Clear();
                foreach (NodoMapa n in nodos)
                    cmb.Items.Add(n.Id);
            }

            RestaurarSeleccion(cmbAristaOrigen, prevOri, 0);
            RestaurarSeleccion(cmbAristaDestino, prevDes, Math.Min(1, nodos.Length - 1));
            RestaurarSeleccion(cmbDijkstraOrigen, prevDOri, 0);
            RestaurarSeleccion(cmbDijkstraDestino, prevDDes, Math.Min(5, nodos.Length - 1));
            if (cmbUbicacionCamion.Items.Count > 0) cmbUbicacionCamion.SelectedIndex = 0;

            panelMapa.ActualizarDatos(nodos, aristas, _ultimaRutaDijkstra);
            ActualizarBarraEstado();
        }

        private static void RestaurarSeleccion(ComboBox cmb, string? previo, int indiceRespaldo)
        {
            if (cmb.Items.Count == 0) return;
            if (!string.IsNullOrEmpty(previo) && cmb.Items.Contains(previo))
                cmb.SelectedItem = previo;
            else
                cmb.SelectedIndex = indiceRespaldo;
        }

        private void btnAltaArista_Click(object? sender, EventArgs e)
        {
            try
            {
                string origen = cmbAristaOrigen.SelectedItem?.ToString() ?? string.Empty;
                string destino = cmbAristaDestino.SelectedItem?.ToString() ?? string.Empty;
                double peso = (double)numAristaPeso.Value;

                _servicioMapa.DarAltaArista(origen, destino, peso);
                _ultimaRutaDijkstra = null;
                RefrescarMapaYCombos();
                MessageBox.Show(this, $"Arista {origen} <-> {destino} ({peso:0.##} km) agregada.", "Arista creada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo crear la arista", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBajaArista_Click(object? sender, EventArgs e)
        {
            try
            {
                string origen = cmbAristaOrigen.SelectedItem?.ToString() ?? string.Empty;
                string destino = cmbAristaDestino.SelectedItem?.ToString() ?? string.Empty;

                if (_servicioMapa.DarBajaArista(origen, destino))
                {
                    _ultimaRutaDijkstra = null;
                    RefrescarMapaYCombos();
                    MessageBox.Show(this, $"Se eliminó la arista entre {origen} y {destino}.", "Arista eliminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, $"No existe ninguna arista directa entre {origen} y {destino}.", "Sin cambios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al eliminar arista", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevaUbicacion_Click(object? sender, EventArgs e)
        {
            using var frm = new FormNuevaUbicacion(_servicioMapa);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _ultimaRutaDijkstra = null;
                RefrescarMapaYCombos();
                RefrescarTablaPaquetes();
            }
        }

        private void btnCalcularDijkstra_Click(object? sender, EventArgs e)
        {
            try
            {
                string origen = cmbDijkstraOrigen.SelectedItem?.ToString() ?? string.Empty;
                string destino = cmbDijkstraDestino.SelectedItem?.ToString() ?? string.Empty;

                ResultadoRutaDijkstra resultado = _servicioMapa.CalcularRutaMasCorta(origen, destino);
                _ultimaRutaDijkstra = resultado;
                lblResultadoDijkstra.ForeColor = resultado.ExisteRuta ? Color.FromArgb(185, 28, 28) : Color.FromArgb(180, 83, 9);
                lblResultadoDijkstra.Text = resultado.Mensaje;
                RefrescarMapaYCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al calcular Dijkstra", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarDijkstra_Click(object? sender, EventArgs e)
        {
            _ultimaRutaDijkstra = null;
            lblResultadoDijkstra.ForeColor = Color.FromArgb(30, 41, 59);
            lblResultadoDijkstra.Text = "Resaltado limpiado. Seleccione nodos para calcular una ruta.";
            RefrescarMapaYCombos();
        }

        private void RefrescarTablaCamiones()
        {
            dgvCamiones.Rows.Clear();
            foreach (Camion c in _servicioMapa.ObtenerCamiones())
            {
                dgvCamiones.Rows.Add(c.Id, c.Placa, c.Modelo, c.CapacidadKg.ToString("0"), c.Estado, c.UbicacionActualId);
            }
        }

        private void dgvCamiones_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCamiones.SelectedRows.Count == 0) return;
            string? estado = dgvCamiones.SelectedRows[0].Cells["Estado"].Value?.ToString();
            string? ubic = dgvCamiones.SelectedRows[0].Cells["Ubicacion"].Value?.ToString();

            if (!string.IsNullOrEmpty(estado) && cmbEstadoCamion.Items.Contains(estado))
                cmbEstadoCamion.SelectedItem = estado;
            if (!string.IsNullOrEmpty(ubic) && cmbUbicacionCamion.Items.Contains(ubic))
                cmbUbicacionCamion.SelectedItem = ubic;
        }

        private void btnActualizarCamion_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvCamiones.SelectedRows.Count == 0)
                {
                    MessageBox.Show(this, "Seleccione un camión de la tabla.", "Flotilla", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvCamiones.SelectedRows[0].Cells["Id"].Value);
                string estado = cmbEstadoCamion.SelectedItem?.ToString() ?? EstadoCamion.Disponible;
                string ubicacion = cmbUbicacionCamion.SelectedItem?.ToString() ?? string.Empty;

                _servicioMapa.ActualizarCamion(id, estado, ubicacion);
                RefrescarTablaCamiones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al actualizar camión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pestaña 3: gráficas pila vs. cola

        private void btnSimularEntrega_Click(object? sender, EventArgs e)
        {
            try
            {
                Paquete[] paquetes = _servicioPaquetes.ObtenerTodos();
                _ultimaSimulacion = _servicioSimulacion.SimularReparticion(paquetes);

                lblResumenSimulacion.Text =
                    $"Paquetes: {_ultimaSimulacion.CantidadPaquetes} | " +
                    $"Pila (LIFO): {_ultimaSimulacion.TiempoTotalSimuladoPilaMin:0.##} min (CPU {_ultimaSimulacion.TiempoCpuPilaMs:0.####} ms) | " +
                    $"Cola (FIFO): {_ultimaSimulacion.TiempoTotalSimuladoColaMin:0.##} min (CPU {_ultimaSimulacion.TiempoCpuColaMs:0.####} ms)";

                dgvSimulacion.Rows.Clear();
                for (int i = 0; i < _ultimaSimulacion.CantidadPaquetes; i++)
                {
                    PasoSimulacion pp = _ultimaSimulacion.PasosPila[i];
                    PasoSimulacion pc = _ultimaSimulacion.PasosCola[i];
                    dgvSimulacion.Rows.Add(
                        i + 1,
                        $"#{pp.PaqueteId} ({pp.Ruta})",
                        pp.TiempoAcumuladoMin.ToString("0.##"),
                        $"#{pc.PaqueteId} ({pc.Ruta})",
                        pc.TiempoAcumuladoMin.ToString("0.##"));
                }

                DibujarGraficaSimulacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error en simulación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarTipoGraficaSimulacion()
        {
            if (_ultimaSimulacion is not null)
                DibujarGraficaSimulacion();
        }

        private void DibujarGraficaSimulacion()
        {
            if (_ultimaSimulacion is null) return;

            SeriesChartType tipo = cmbTipoGraficaSim.SelectedIndex == 1 ? SeriesChartType.Column : SeriesChartType.Line;

            // El aspecto de las dos series está en el diseñador, aquí solo cambian el tipo y los datos
            Series seriePila = chartSimulacion.Series["SeriePila"];
            Series serieCola = chartSimulacion.Series["SerieCola"];
            seriePila.ChartType = tipo;
            serieCola.ChartType = tipo;
            seriePila.Points.Clear();
            serieCola.Points.Clear();

            for (int i = 0; i < _ultimaSimulacion.CantidadPaquetes; i++)
            {
                int paso = i + 1;
                seriePila.Points.AddXY(paso, _ultimaSimulacion.PasosPila[i].TiempoAcumuladoMin);
                serieCola.Points.AddXY(paso, _ultimaSimulacion.PasosCola[i].TiempoAcumuladoMin);
            }
        }

        private void btnExportarGraficaPng_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_ultimaSimulacion is null)
                {
                    MessageBox.Show(this, "Primero ejecute la simulación para generar la gráfica.", "Exportar PNG", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var dialogo = new SaveFileDialog
                {
                    Title = "Exportar gráfica como imagen PNG",
                    Filter = "Imagen PNG (*.png)|*.png",
                    DefaultExt = "png",
                    FileName = $"grafica_pila_vs_cola_{DateTime.Now:yyyyMMdd_HHmm}.png"
                };

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                chartSimulacion.SaveImage(dialogo.FileName, ChartImageFormat.Png);
                MessageBox.Show(this, "Gráfica exportada exitosamente en formato PNG.", "Exportación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"No se pudo exportar la imagen PNG:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pestaña 4: lista prioritaria (solo se exporta)

        private void RefrescarListaPrioritaria()
        {
            CriterioPrioridad criterio = cmbCriterioPrioridad.SelectedIndex switch
            {
                1 => CriterioPrioridad.PesoDescendente,
                2 => CriterioPrioridad.ClaseYId,
                3 => CriterioPrioridad.Entregados,
                _ => CriterioPrioridad.ClaseYPeso
            };

            _ultimaListaPrioritaria = _servicioPrioridad.ObtenerListaPrioritaria(_servicioPaquetes.ObtenerTodos(), criterio);
            dgvPrioridad.Rows.Clear();

            for (int i = 0; i < _ultimaListaPrioritaria.Length; i++)
            {
                Paquete p = _ultimaListaPrioritaria[i];
                dgvPrioridad.Rows.Add(i + 1, p.Id, p.PesoKg.ToString("0.##"), p.ClaseClave, p.Estado,
                    _servicioMapa.DescribirPunto(p.Origen), _servicioMapa.DescribirPunto(p.Ruta));
            }
        }

        private void btnExportarPrioridadJson_Click(object? sender, EventArgs e)
        {
            try
            {
                RefrescarListaPrioritaria();
                using var dialogo = new SaveFileDialog
                {
                    Title = "Exportar lista prioritaria (JSON)",
                    Filter = "Archivos JSON (*.json)|*.json",
                    DefaultExt = "json",
                    FileName = $"lista_prioritaria_{DateTime.Now:yyyyMMdd_HHmm}.json"
                };

                if (dialogo.ShowDialog(this) != DialogResult.OK) return;

                _servicioPrioridad.ExportarJson(dialogo.FileName, _ultimaListaPrioritaria);
                MessageBox.Show(this, "Lista prioritaria exportada a JSON correctamente.", "Exportación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al exportar JSON:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarPrioridadCsv_Click(object? sender, EventArgs e)
        {
            try
            {
                RefrescarListaPrioritaria();
                using var dialogo = new SaveFileDialog
                {
                    Title = "Exportar lista prioritaria (CSV)",
                    Filter = "Archivos CSV (*.csv)|*.csv",
                    DefaultExt = "csv",
                    FileName = $"lista_prioritaria_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                };

                if (dialogo.ShowDialog(this) != DialogResult.OK) return;

                _servicioPrioridad.ExportarCsv(dialogo.FileName, _ultimaListaPrioritaria);
                MessageBox.Show(this, "Lista prioritaria exportada a CSV correctamente.", "Exportación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al exportar CSV:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarBarraEstado()
        {
            lblStatusGeneral.Text =
                $"Paquetes: {_servicioPaquetes.Cantidad}  |  " +
                $"Nodos en mapa: {_servicioMapa.ObtenerNodos().Length}  |  " +
                $"Aristas: {_servicioMapa.ObtenerAristas().Length}  |  " +
                $"Camiones: {_servicioMapa.ObtenerCamiones().Length}";
        }
    }
}
