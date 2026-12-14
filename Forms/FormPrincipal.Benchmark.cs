using System.Windows.Forms.DataVisualization.Charting;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;

namespace SistemaGestionLogistica.Forms
{
    // Pestaña 6: benchmark de ordenamiento (gráficas de líneas, tablas y reporte completo)
    public partial class FormPrincipal
    {
        private static readonly Color ColorHeap = Color.FromArgb(29, 78, 216);
        private static readonly Color ColorMerge = Color.FromArgb(5, 150, 105);
        private static readonly Color ColorQuick = Color.FromArgb(217, 119, 6);

        private Chart chartBenchTiempo = null!;
        private Chart chartBenchComparaciones = null!;
        private Chart chartBenchMemoria = null!;
        private DataGridView dgvBenchTiempo = null!;
        private DataGridView dgvBenchComparaciones = null!;
        private DataGridView dgvBenchMemoria = null!;
        private DataGridView dgvBenchDetalle = null!;
        private TextBox txtReporteBenchmark = null!;

        // Se llama una vez desde el constructor, después de InitializeComponent
        private void ConstruirVistaBenchmark()
        {
            chartBenchTiempo = CrearGraficaLineas("Tiempo de ordenamiento", "Tiempo (ms)", "0.#");
            chartBenchComparaciones = CrearGraficaLineas("Comparaciones realizadas", "Comparaciones (millones)", "0.0,,\"M\"");
            chartBenchMemoria = CrearGraficaLineas("Memoria asignada", "Memoria (KB)", "N0");

            dgvBenchTiempo = CrearTabla();
            dgvBenchComparaciones = CrearTabla();
            dgvBenchMemoria = CrearTabla();
            dgvBenchDetalle = CrearTabla();
            ConfigurarTablaDetalle();

            var lblReporte = new Label
            {
                Text = "Reporte completo",
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(0, 8, 0, 4),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };

            var lblDetalle = new Label
            {
                Text = "Detalle de todas las mediciones",
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(0, 8, 0, 4),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };

            txtReporteBenchmark = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Text = "Presione «Ejecutar Benchmark» para generar el reporte completo."
            };

            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3,
                RowCount = 6,
                BackColor = Color.FromArgb(243, 246, 250)
            };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 330F));   // gráficas
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));   // tablas resumen
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));    // título detalle
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));   // tabla detalle
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));    // título reporte
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 460F));   // textbox del reporte

            AgregarEnCelda(tabla, chartBenchTiempo, 0, 0, 1);
            AgregarEnCelda(tabla, chartBenchComparaciones, 1, 0, 1);
            AgregarEnCelda(tabla, chartBenchMemoria, 2, 0, 1);
            AgregarEnCelda(tabla, dgvBenchTiempo, 0, 1, 1);
            AgregarEnCelda(tabla, dgvBenchComparaciones, 1, 1, 1);
            AgregarEnCelda(tabla, dgvBenchMemoria, 2, 1, 1);
            AgregarEnCelda(tabla, lblDetalle, 0, 2, 3);
            AgregarEnCelda(tabla, dgvBenchDetalle, 0, 3, 3);
            AgregarEnCelda(tabla, lblReporte, 0, 4, 3);
            AgregarEnCelda(tabla, txtReporteBenchmark, 0, 5, 3);

            var contenido = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(243, 246, 250),
                Padding = new Padding(0, 8, 0, 0)
            };
            contenido.Controls.Add(tabla);

            tabBenchmark.Controls.Add(contenido);
            contenido.BringToFront(); // el control Fill debe quedar al frente para acomodarse bajo la barra superior
        }

        private static void AgregarEnCelda(TableLayoutPanel tabla, Control control, int columna, int fila, int columnasQueOcupa)
        {
            control.Margin = new Padding(columna == 0 ? 0 : 6, 0, 6, 6);
            tabla.Controls.Add(control, columna, fila);
            if (columnasQueOcupa > 1)
                tabla.SetColumnSpan(control, columnasQueOcupa);
        }

        // Controles

        private static Chart CrearGraficaLineas(string titulo, string tituloEjeY, string formatoEjeY)
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderlineColor = Color.FromArgb(226, 232, 240),
                BorderlineDashStyle = ChartDashStyle.Solid,
                BorderlineWidth = 1
            };

            var area = new ChartArea("Area");
            area.AxisX.Title = "Cantidad de paquetes";
            area.AxisX.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            area.AxisX.LineColor = Color.FromArgb(148, 163, 184);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisX.LabelStyle.Format = "0,\"k\""; // 10000 -> 10k
            area.AxisX.Interval = 10000;
            area.AxisX.Minimum = 0;
            area.AxisY.Title = tituloEjeY;
            area.AxisY.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            area.AxisY.LineColor = Color.FromArgb(148, 163, 184);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.LabelStyle.Format = formatoEjeY;
            chart.ChartAreas.Add(area);

            var leyenda = new Legend("Leyenda")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 8.5F)
            };
            chart.Legends.Add(leyenda);

            chart.Titles.Add(new Title(titulo, Docking.Top, new Font("Segoe UI", 10.5F, FontStyle.Bold), Color.FromArgb(30, 41, 59)));
            return chart;
        }

        private static DataGridView CrearTabla()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(226, 232, 240),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.RowTemplate.Height = 28;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(30, 41, 59),
                SelectionForeColor = Color.White,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(6, 0, 6, 0)
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 41, 59),
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(6, 0, 6, 0)
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            return grid;
        }

        private void ConfigurarTablaDetalle()
        {
            dgvBenchDetalle.Columns.Clear();
            AgregarColumna(dgvBenchDetalle, "Algoritmo", 24, false);
            AgregarColumna(dgvBenchDetalle, "Paquetes", 10, true);
            AgregarColumna(dgvBenchDetalle, "Promedio (ms)", 12, true);
            AgregarColumna(dgvBenchDetalle, "Mínimo (ms)", 11, true);
            AgregarColumna(dgvBenchDetalle, "Máximo (ms)", 11, true);
            AgregarColumna(dgvBenchDetalle, "Comparaciones", 13, true);
            AgregarColumna(dgvBenchDetalle, "Memoria (KB)", 11, true);
            AgregarColumna(dgvBenchDetalle, "Orden correcto", 10, false);
        }

        private static void AgregarColumna(DataGridView grid, string encabezado, float peso, bool alineadaDerecha)
        {
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText = encabezado,
                Name = "col" + grid.Columns.Count,
                FillWeight = peso,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (alineadaDerecha)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.Columns.Add(col);
        }

        // Eventos

        private async void btnEjecutarBenchmark_Click(object? sender, EventArgs e)
        {
            _ctsBenchmark?.Dispose();
            _ctsBenchmark = new CancellationTokenSource();

            btnEjecutarBenchmark.Enabled = false;
            btnCancelarBenchmark.Enabled = true;
            pbBenchmark.Value = 0;
            txtReporteBenchmark.Text = "Ejecutando benchmark...";

            var progreso = new Progress<ProgresoBenchmark>(p =>
            {
                pbBenchmark.Value = Math.Clamp(p.Porcentaje, 0, 100);
                lblEstadoBenchmark.Text = p.Etapa;
            });

            try
            {
                ResultadoBenchmark res = await _servicioBenchmark.EjecutarBenchmarkAsync(progreso, _ctsBenchmark.Token);
                MostrarResultadoBenchmark(res);
                lblEstadoBenchmark.Text = $"Benchmark finalizado en {res.DuracionTotalMs / 1000.0:0.0} s.";
            }
            catch (OperationCanceledException)
            {
                lblEstadoBenchmark.Text = "Benchmark cancelado por el usuario.";
                txtReporteBenchmark.Text = "Benchmark cancelado. Presione «Ejecutar Benchmark» para intentarlo de nuevo.";
                pbBenchmark.Value = 0;
            }
            catch (Exception ex)
            {
                txtReporteBenchmark.Text = "El benchmark no pudo completarse.";
                MessageBox.Show(this, $"Error durante el benchmark:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEjecutarBenchmark.Enabled = true;
                btnCancelarBenchmark.Enabled = false;
            }
        }

        private void btnCancelarBenchmark_Click(object? sender, EventArgs e)
        {
            _ctsBenchmark?.Cancel();
        }

        // Mostrar resultados

        private void MostrarResultadoBenchmark(ResultadoBenchmark res)
        {
            LlenarGrafica(chartBenchTiempo, res, m => m.TiempoPromedioMs, "N1");
            LlenarGrafica(chartBenchComparaciones, res, m => m.Comparaciones, "N0");
            LlenarGrafica(chartBenchMemoria, res, m => m.MemoriaKb, "N0");

            LlenarTablaResumen(dgvBenchTiempo, res, "Tiempo prom. (ms)", m => m.TiempoPromedioMs, m => m.TiempoPromedioMs.ToString("N1"), resaltarMenor: true);
            LlenarTablaResumen(dgvBenchComparaciones, res, "Comparaciones", m => m.Comparaciones, m => m.Comparaciones.ToString("N0"), resaltarMenor: false);
            LlenarTablaResumen(dgvBenchMemoria, res, "Memoria (KB)", m => m.MemoriaKb, m => m.MemoriaKb.ToString("N0"), resaltarMenor: false);

            dgvBenchDetalle.Rows.Clear();
            foreach (int n in res.Tamanos)
            {
                foreach (string alg in res.Algoritmos)
                {
                    MedicionOrdenamiento? m = res.Obtener(alg, n);
                    if (m is null) continue;

                    dgvBenchDetalle.Rows.Add(
                        m.Algoritmo,
                        m.CantidadDatos.ToString("N0"),
                        m.TiempoPromedioMs.ToString("N1"),
                        m.TiempoMinimoMs.ToString("N1"),
                        m.TiempoMaximoMs.ToString("N1"),
                        m.Comparaciones.ToString("N0"),
                        m.MemoriaKb.ToString("N0"),
                        m.Verificado ? "Sí" : "NO");
                }
            }

            txtReporteBenchmark.Text = ServicioBenchmark.ConstruirReporte(res);
            txtReporteBenchmark.SelectionStart = 0;
            txtReporteBenchmark.SelectionLength = 0;
        }

        private static Color ColorDeAlgoritmo(string algoritmo) => algoritmo switch
        {
            ServicioBenchmark.AlgoritmoHeap => ColorHeap,
            ServicioBenchmark.AlgoritmoMerge => ColorMerge,
            _ => ColorQuick
        };

        private static MarkerStyle MarcadorDeAlgoritmo(string algoritmo) => algoritmo switch
        {
            ServicioBenchmark.AlgoritmoHeap => MarkerStyle.Circle,
            ServicioBenchmark.AlgoritmoMerge => MarkerStyle.Square,
            _ => MarkerStyle.Diamond
        };

        private static void LlenarGrafica(Chart chart, ResultadoBenchmark res, Func<MedicionOrdenamiento, double> valor, string formatoTooltip)
        {
            chart.Series.Clear();
            chart.ChartAreas[0].AxisX.Maximum = Math.Ceiling(res.Tamanos.Max() * 1.05 / 10000.0) * 10000.0;

            foreach (string alg in res.Algoritmos)
            {
                var serie = new Series(alg)
                {
                    ChartArea = "Area",
                    Legend = "Leyenda",
                    ChartType = SeriesChartType.Line,
                    Color = ColorDeAlgoritmo(alg),
                    BorderWidth = 3,
                    MarkerStyle = MarcadorDeAlgoritmo(alg),
                    MarkerSize = 9,
                    MarkerColor = ColorDeAlgoritmo(alg),
                    ToolTip = "#SERIESNAME\n#VALX{N0} paquetes: #VALY{" + formatoTooltip + "}"
                };

                foreach (int n in res.Tamanos)
                {
                    MedicionOrdenamiento? m = res.Obtener(alg, n);
                    if (m is not null)
                        serie.Points.AddXY(n, valor(m));
                }

                chart.Series.Add(serie);
            }
        }

        // Tabla con una fila por algoritmo y una columna por tamaño; resalta la mejor celda de cada columna
        private static void LlenarTablaResumen(
            DataGridView grid,
            ResultadoBenchmark res,
            string tituloMetrica,
            Func<MedicionOrdenamiento, double> valor,
            Func<MedicionOrdenamiento, string> texto,
            bool resaltarMenor)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            AgregarColumna(grid, tituloMetrica, 34, false);
            foreach (int n in res.Tamanos)
                AgregarColumna(grid, n.ToString("N0"), 22, true);

            foreach (string alg in res.Algoritmos)
            {
                var celdas = new List<object> { alg };
                foreach (int n in res.Tamanos)
                {
                    MedicionOrdenamiento? m = res.Obtener(alg, n);
                    celdas.Add(m is null ? "-" : texto(m));
                }
                grid.Rows.Add(celdas.ToArray());
            }

            if (!resaltarMenor)
                return;

            // En la tabla de tiempos se marca en verde el más rápido de cada tamaño
            for (int c = 0; c < res.Tamanos.Length; c++)
            {
                int mejorFila = -1;
                double mejorValor = double.MaxValue;
                for (int f = 0; f < res.Algoritmos.Length; f++)
                {
                    MedicionOrdenamiento? m = res.Obtener(res.Algoritmos[f], res.Tamanos[c]);
                    if (m is not null && valor(m) < mejorValor)
                    {
                        mejorValor = valor(m);
                        mejorFila = f;
                    }
                }

                if (mejorFila >= 0)
                {
                    DataGridViewCell celda = grid.Rows[mejorFila].Cells[c + 1];
                    celda.Style.BackColor = Color.FromArgb(220, 252, 231);
                    celda.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
        }
    }
}
