using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaGestionLogistica.Forms
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            menuPrincipal = new MenuStrip();
            mnuArchivo = new ToolStripMenuItem();
            mnuImportarExportar = new ToolStripMenuItem();
            sepArchivo = new ToolStripSeparator();
            mnuSalir = new ToolStripMenuItem();
            mnuModulos = new ToolStripMenuItem();
            mnuModPaquetes = new ToolStripMenuItem();
            mnuModGrafo = new ToolStripMenuItem();
            mnuModSeleccion = new ToolStripMenuItem();
            mnuModGraficas = new ToolStripMenuItem();
            mnuModPrioridad = new ToolStripMenuItem();
            mnuModBenchmark = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblStatusGeneral = new ToolStripStatusLabel();
            pnlEncabezado = new Panel();
            pnlAcento = new Panel();
            lblTituloApp = new Label();
            lblSubtituloApp = new Label();
            tabPrincipal = new TabControl();
            tabPaquetes = new TabPage();
            tabSeleccion = new TabPage();
            pnlBarraSeleccion = new FlowLayoutPanel();
            lblAyudaSeleccion = new Label();
            btnSeleccionarTodos = new Button();
            btnLimpiarSeleccion = new Button();
            btnConfirmarSeleccion = new Button();
            dgvSeleccion = new DataGridView();
            colSelEnviar = new DataGridViewCheckBoxColumn();
            colSelId = new DataGridViewTextBoxColumn();
            colSelPeso = new DataGridViewTextBoxColumn();
            colSelClase = new DataGridViewTextBoxColumn();
            colSelEstado = new DataGridViewTextBoxColumn();
            colSelOrigen = new DataGridViewTextBoxColumn();
            colSelRuta = new DataGridViewTextBoxColumn();
            pnlPieSeleccion = new Panel();
            lblResumenSeleccion = new Label();
            pnlEspacioDespacho = new Panel();
            cardDespacho = new Panel();
            lblTituloDespacho = new Label();
            lblResumenDespacho = new Label();
            btnDespacharRutas = new Button();
            btnEntregarRuta = new Button();
            btnEntregarTodas = new Button();
            chkSoloUrgentes = new CheckBox();
            txtDetalleRuta = new TextBox();
            dgvRutasDespacho = new DataGridView();
            colRutaNum = new DataGridViewTextBoxColumn();
            colRutaDestino = new DataGridViewTextBoxColumn();
            colRutaOrigen = new DataGridViewTextBoxColumn();
            colRutaPaquetes = new DataGridViewTextBoxColumn();
            colRutaKm = new DataGridViewTextBoxColumn();
            colRutaCamino = new DataGridViewTextBoxColumn();
            pnlToolbarPaquetes = new FlowLayoutPanel();
            lblBuscarId = new Label();
            txtBuscarId = new TextBox();
            btnBuscarId = new Button();
            btnMostrarTodos = new Button();
            btnAgregarPaquete = new Button();
            btnEditarPaquete = new Button();
            btnEliminarPaquete = new Button();
            btnAbrirImportExport = new Button();
            dgvPaquetes = new DataGridView();
            colPaqId = new DataGridViewTextBoxColumn();
            colPaqPeso = new DataGridViewTextBoxColumn();
            colPaqClase = new DataGridViewTextBoxColumn();
            colPaqEstado = new DataGridViewTextBoxColumn();
            colPaqOrigen = new DataGridViewTextBoxColumn();
            colPaqRuta = new DataGridViewTextBoxColumn();
            colPaqValidacion = new DataGridViewTextBoxColumn();
            tabGrafo = new TabPage();
            splitGrafo = new SplitContainer();
            panelMapa = new PanelMapaGrafo();
            splitMapa = new SplitContainer();
            pnlFiltroGrafo = new Panel();
            lblPaquetesGrafo = new Label();
            cmbFiltroRuta = new ComboBox();
            dgvPaquetesGrafo = new DataGridView();
            colGrafoRuta = new DataGridViewTextBoxColumn();
            colGrafoTurno = new DataGridViewTextBoxColumn();
            colGrafoId = new DataGridViewTextBoxColumn();
            colGrafoClase = new DataGridViewTextBoxColumn();
            colGrafoEstado = new DataGridViewTextBoxColumn();
            colGrafoOrigen = new DataGridViewTextBoxColumn();
            colGrafoDestino = new DataGridViewTextBoxColumn();
            pnlDerecho = new Panel();
            cardAristas = new Panel();
            lblCardAristas = new Label();
            pnlEspacio1 = new Panel();
            lblAristaOrigen = new Label();
            cmbAristaOrigen = new ComboBox();
            lblAristaDestino = new Label();
            cmbAristaDestino = new ComboBox();
            lblAristaPeso = new Label();
            numAristaPeso = new NumericUpDown();
            btnAltaArista = new Button();
            btnBajaArista = new Button();
            btnNuevaUbicacion = new Button();
            lblNotaSimple = new Label();
            cardDijkstra = new Panel();
            lblCardDijkstra = new Label();
            pnlEspacio2 = new Panel();
            lblDijkstraOrigen = new Label();
            cmbDijkstraOrigen = new ComboBox();
            lblDijkstraDestino = new Label();
            cmbDijkstraDestino = new ComboBox();
            btnCalcularDijkstra = new Button();
            btnLimpiarDijkstra = new Button();
            lblResultadoDijkstra = new Label();
            cardCamiones = new Panel();
            lblCardCamiones = new Label();
            pnlControlCamion = new FlowLayoutPanel();
            cmbEstadoCamion = new ComboBox();
            cmbUbicacionCamion = new ComboBox();
            btnActualizarCamion = new Button();
            dgvCamiones = new DataGridView();
            colCamId = new DataGridViewTextBoxColumn();
            colCamPlaca = new DataGridViewTextBoxColumn();
            colCamModelo = new DataGridViewTextBoxColumn();
            colCamCapacidad = new DataGridViewTextBoxColumn();
            colCamEstado = new DataGridViewTextBoxColumn();
            colCamUbicacion = new DataGridViewTextBoxColumn();
            tabGraficas = new TabPage();
            pnlToolbarGraficas = new FlowLayoutPanel();
            btnSimularEntrega = new Button();
            lblTipoGrafica = new Label();
            cmbTipoGraficaSim = new ComboBox();
            btnExportarGraficaPng = new Button();
            lblResumenSimulacion = new Label();
            splitGraficas = new SplitContainer();
            Series seriePila = new Series();
            Series serieCola = new Series();
            chartSimulacion = new Chart();
            chartAreaSimulacion = new ChartArea();
            legendSimulacion = new Legend();
            titleSimulacion = new Title();
            dgvSimulacion = new DataGridView();
            colSimPaso = new DataGridViewTextBoxColumn();
            colSimPilaPaq = new DataGridViewTextBoxColumn();
            colSimPilaAcum = new DataGridViewTextBoxColumn();
            colSimColaPaq = new DataGridViewTextBoxColumn();
            colSimColaAcum = new DataGridViewTextBoxColumn();
            tabPrioridad = new TabPage();
            pnlToolbarPrioridad = new FlowLayoutPanel();
            lblCriterio = new Label();
            cmbCriterioPrioridad = new ComboBox();
            btnGenerarPrioridad = new Button();
            btnExportarPrioridadJson = new Button();
            btnExportarPrioridadCsv = new Button();
            lblInfoPrioridad = new Label();
            dgvPrioridad = new DataGridView();
            colPriOrden = new DataGridViewTextBoxColumn();
            colPriId = new DataGridViewTextBoxColumn();
            colPriPeso = new DataGridViewTextBoxColumn();
            colPriClase = new DataGridViewTextBoxColumn();
            colPriEstado = new DataGridViewTextBoxColumn();
            colPriOrigen = new DataGridViewTextBoxColumn();
            colPriRuta = new DataGridViewTextBoxColumn();
            tabBenchmark = new TabPage();
            pnlToolbarBench = new FlowLayoutPanel();
            lblCantidad = new Label();
            btnEjecutarBenchmark = new Button();
            btnCancelarBenchmark = new Button();
            pbBenchmark = new ProgressBar();
            lblEstadoBenchmark = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvPaquetes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSeleccion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRutasDespacho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitGrafo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAristaPeso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCamiones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitGraficas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartSimulacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSimulacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrioridad).BeginInit();
            menuPrincipal.SuspendLayout();
            statusStrip.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            tabPrincipal.SuspendLayout();
            tabPaquetes.SuspendLayout();
            tabSeleccion.SuspendLayout();
            pnlBarraSeleccion.SuspendLayout();
            pnlPieSeleccion.SuspendLayout();
            cardDespacho.SuspendLayout();
            pnlToolbarPaquetes.SuspendLayout();
            tabGrafo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMapa).BeginInit();
            splitMapa.Panel1.SuspendLayout();
            splitMapa.Panel2.SuspendLayout();
            splitMapa.SuspendLayout();
            pnlFiltroGrafo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaquetesGrafo).BeginInit();
            splitGrafo.SuspendLayout();
            splitGrafo.Panel1.SuspendLayout();
            splitGrafo.Panel2.SuspendLayout();
            pnlDerecho.SuspendLayout();
            cardAristas.SuspendLayout();
            cardDijkstra.SuspendLayout();
            cardCamiones.SuspendLayout();
            pnlControlCamion.SuspendLayout();
            tabGraficas.SuspendLayout();
            pnlToolbarGraficas.SuspendLayout();
            splitGraficas.SuspendLayout();
            splitGraficas.Panel1.SuspendLayout();
            splitGraficas.Panel2.SuspendLayout();
            tabPrioridad.SuspendLayout();
            pnlToolbarPrioridad.SuspendLayout();
            tabBenchmark.SuspendLayout();
            pnlToolbarBench.SuspendLayout();
            SuspendLayout();

            // estilos de la tabla
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;

            // estilos de la tabla
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle6.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;

            // estilos de la tabla
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle7.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle9.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle8.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;

            // estilos de la tabla
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = Color.White;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle10.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle12.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle11.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;

            // estilos de la tabla

            // 
            // menuPrincipal
            // 
            menuPrincipal.BackColor = Color.White;
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuArchivo, mnuModulos });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1240, 24);
            menuPrincipal.TabIndex = 0;

            // 
            // mnuArchivo
            // 
            mnuArchivo.DropDownItems.AddRange(new ToolStripItem[] { mnuImportarExportar, sepArchivo, mnuSalir });
            mnuArchivo.Name = "mnuArchivo";
            mnuArchivo.Size = new Size(60, 20);
            mnuArchivo.Text = "&Archivo";

            // 
            // mnuImportarExportar
            // 
            mnuImportarExportar.Name = "mnuImportarExportar";
            mnuImportarExportar.Size = new Size(320, 22);
            mnuImportarExportar.Text = "Exportar / Importar Cargamento (JSON)...";
            mnuImportarExportar.Click += mnuImportarExportar_Click;

            // 
            // sepArchivo
            // 
            sepArchivo.Name = "sepArchivo";
            sepArchivo.Size = new Size(317, 6);

            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(320, 22);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;

            // 
            // mnuModulos
            // 
            mnuModulos.DropDownItems.AddRange(new ToolStripItem[] { mnuModPaquetes, mnuModSeleccion, mnuModGrafo, mnuModGraficas, mnuModPrioridad, mnuModBenchmark });
            mnuModulos.Name = "mnuModulos";
            mnuModulos.Size = new Size(66, 20);
            mnuModulos.Text = "&Módulos";

            // 
            // mnuModPaquetes
            // 
            mnuModPaquetes.Name = "mnuModPaquetes";
            mnuModPaquetes.Size = new Size(260, 22);
            mnuModPaquetes.Text = "1. Gestión de Paquetes";
            mnuModPaquetes.Click += mnuModulo_Click;

            // 
            // mnuModSeleccion
            // 
            mnuModSeleccion.Name = "mnuModSeleccion";
            mnuModSeleccion.Size = new Size(260, 22);
            mnuModSeleccion.Text = "2. Selección de envío";
            mnuModSeleccion.Click += mnuModulo_Click;

            // 
            // mnuModGrafo
            // 
            mnuModGrafo.Name = "mnuModGrafo";
            mnuModGrafo.Size = new Size(260, 22);
            mnuModGrafo.Text = "3. Mapa y Grafo (Dijkstra)";
            mnuModGrafo.Click += mnuModulo_Click;

            // 
            // mnuModGraficas
            // 
            mnuModGraficas.Name = "mnuModGraficas";
            mnuModGraficas.Size = new Size(260, 22);
            mnuModGraficas.Text = "4. Gráficas Pila vs Cola";
            mnuModGraficas.Click += mnuModulo_Click;

            // 
            // mnuModPrioridad
            // 
            mnuModPrioridad.Name = "mnuModPrioridad";
            mnuModPrioridad.Size = new Size(260, 22);
            mnuModPrioridad.Text = "5. Lista Prioritaria (Heap)";
            mnuModPrioridad.Click += mnuModulo_Click;

            // 
            // mnuModBenchmark
            // 
            mnuModBenchmark.Name = "mnuModBenchmark";
            mnuModBenchmark.Size = new Size(260, 22);
            mnuModBenchmark.Text = "6. Benchmark de Ordenamiento";
            mnuModBenchmark.Click += mnuModulo_Click;

            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(15, 23, 42);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusGeneral });
            statusStrip.Location = new Point(0, 738);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1240, 22);
            statusStrip.TabIndex = 2;

            // 
            // lblStatusGeneral
            // 
            lblStatusGeneral.ForeColor = Color.FromArgb(203, 213, 225);
            lblStatusGeneral.Name = "lblStatusGeneral";
            lblStatusGeneral.Size = new Size(78, 17);
            lblStatusGeneral.Text = "Sistema listo.";

            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(15, 23, 42);
            pnlEncabezado.Controls.Add(pnlAcento);
            pnlEncabezado.Controls.Add(lblSubtituloApp);
            pnlEncabezado.Controls.Add(lblTituloApp);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 24);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1240, 60);
            pnlEncabezado.TabIndex = 3;

            // 
            // pnlAcento
            // 
            pnlAcento.BackColor = Color.FromArgb(29, 78, 216);
            pnlAcento.Dock = DockStyle.Bottom;
            pnlAcento.Location = new Point(0, 0);
            pnlAcento.Name = "pnlAcento";
            pnlAcento.Size = new Size(100, 3);
            pnlAcento.TabIndex = 9;

            // 
            // lblTituloApp
            // 
            lblTituloApp.AutoSize = true;
            lblTituloApp.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloApp.Location = new Point(18, 8);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "Paquetería Horizonte S.A. de C.V. | Gestión Logística y Ruteo de Envíos";

            // 
            // lblSubtituloApp
            // 
            lblSubtituloApp.AutoSize = true;
            lblSubtituloApp.Font = new Font("Segoe UI", 9F);
            lblSubtituloApp.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtituloApp.Location = new Point(20, 36);
            lblSubtituloApp.Name = "lblSubtituloApp";
            lblSubtituloApp.TabIndex = 1;
            lblSubtituloApp.Text = "Paquetes  ·  Mapa y Dijkstra  ·  Pila vs Cola  ·  Cola de Prioridad  ·  Benchmark de ordenamiento";

            // 
            // tabPrincipal
            // 
            tabPrincipal.Controls.Add(tabPaquetes);
            tabPrincipal.Controls.Add(tabSeleccion);
            tabPrincipal.Controls.Add(tabGrafo);
            tabPrincipal.Controls.Add(tabGraficas);
            tabPrincipal.Controls.Add(tabPrioridad);
            tabPrincipal.Controls.Add(tabBenchmark);
            tabPrincipal.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabPrincipal.Dock = DockStyle.Fill;
            tabPrincipal.Font = new Font("Segoe UI", 9.5F);
            tabPrincipal.ItemSize = new Size(200, 34);
            tabPrincipal.Location = new Point(0, 84);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(1240, 654);
            tabPrincipal.SizeMode = TabSizeMode.Fixed;
            tabPrincipal.TabIndex = 1;
            tabPrincipal.DrawItem += tabPrincipal_DrawItem;
            tabPrincipal.SelectedIndexChanged += tabPrincipal_SelectedIndexChangedDespacho;

            // 
            // tabPaquetes
            // 
            tabPaquetes.BackColor = Color.FromArgb(243, 246, 250);
            tabPaquetes.Controls.Add(dgvPaquetes);
            tabPaquetes.Controls.Add(pnlToolbarPaquetes);
            tabPaquetes.Location = new Point(4, 30);
            tabPaquetes.Name = "tabPaquetes";
            tabPaquetes.Padding = new Padding(12);
            tabPaquetes.Size = new Size(1224, 600);
            tabPaquetes.TabIndex = 0;
            tabPaquetes.Text = "1. Paquetes (CRUD)";

            // 
            // pnlToolbarPaquetes
            // 
            pnlToolbarPaquetes.AutoScroll = true;
            pnlToolbarPaquetes.BackColor = Color.FromArgb(255, 255, 255);
            pnlToolbarPaquetes.Controls.Add(lblBuscarId);
            pnlToolbarPaquetes.Controls.Add(txtBuscarId);
            pnlToolbarPaquetes.Controls.Add(btnBuscarId);
            pnlToolbarPaquetes.Controls.Add(btnMostrarTodos);
            pnlToolbarPaquetes.Controls.Add(btnAgregarPaquete);
            pnlToolbarPaquetes.Controls.Add(btnEditarPaquete);
            pnlToolbarPaquetes.Controls.Add(btnEliminarPaquete);
            pnlToolbarPaquetes.Controls.Add(btnAbrirImportExport);
            pnlToolbarPaquetes.Dock = DockStyle.Top;
            pnlToolbarPaquetes.Location = new Point(0, 0);
            pnlToolbarPaquetes.Name = "pnlToolbarPaquetes";
            pnlToolbarPaquetes.Padding = new Padding(8, 6, 8, 0);
            pnlToolbarPaquetes.Size = new Size(1180, 52);
            pnlToolbarPaquetes.TabIndex = 0;
            pnlToolbarPaquetes.WrapContents = false;

            // 
            // lblBuscarId
            // 
            lblBuscarId.AutoSize = true;
            lblBuscarId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscarId.ForeColor = Color.FromArgb(51, 65, 85);
            lblBuscarId.Margin = new Padding(0, 13, 6, 0);
            lblBuscarId.Name = "lblBuscarId";
            lblBuscarId.TabIndex = 0;
            lblBuscarId.Text = "Buscar por ID:";

            // 
            // txtBuscarId
            // 
            txtBuscarId.Margin = new Padding(0, 9, 8, 0);
            txtBuscarId.Name = "txtBuscarId";
            txtBuscarId.Size = new Size(100, 23);
            txtBuscarId.TabIndex = 1;

            // 
            // btnBuscarId
            // 
            btnBuscarId.BackColor = Color.FromArgb(51, 65, 85);
            btnBuscarId.Cursor = Cursors.Hand;
            btnBuscarId.FlatAppearance.BorderSize = 0;
            btnBuscarId.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 44, 57);
            btnBuscarId.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 54, 71);
            btnBuscarId.FlatStyle = FlatStyle.Flat;
            btnBuscarId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscarId.ForeColor = Color.White;
            btnBuscarId.Margin = new Padding(0, 4, 8, 0);
            btnBuscarId.Name = "btnBuscarId";
            btnBuscarId.Size = new Size(90, 34);
            btnBuscarId.TabIndex = 2;
            btnBuscarId.Text = "Buscar";
            btnBuscarId.UseVisualStyleBackColor = false;
            btnBuscarId.Click += btnBuscarId_Click;

            // 
            // btnMostrarTodos
            // 
            btnMostrarTodos.BackColor = Color.FromArgb(100, 116, 139);
            btnMostrarTodos.Cursor = Cursors.Hand;
            btnMostrarTodos.FlatAppearance.BorderSize = 0;
            btnMostrarTodos.FlatAppearance.MouseDownBackColor = Color.FromArgb(68, 78, 94);
            btnMostrarTodos.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 97, 116);
            btnMostrarTodos.FlatStyle = FlatStyle.Flat;
            btnMostrarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMostrarTodos.ForeColor = Color.White;
            btnMostrarTodos.Margin = new Padding(0, 4, 8, 0);
            btnMostrarTodos.Name = "btnMostrarTodos";
            btnMostrarTodos.Size = new Size(100, 34);
            btnMostrarTodos.TabIndex = 3;
            btnMostrarTodos.Text = "Ver Todos";
            btnMostrarTodos.UseVisualStyleBackColor = false;
            btnMostrarTodos.Click += btnMostrarTodos_Click;

            // 
            // btnAgregarPaquete
            // 
            btnAgregarPaquete.BackColor = Color.FromArgb(5, 150, 105);
            btnAgregarPaquete.Cursor = Cursors.Hand;
            btnAgregarPaquete.FlatAppearance.BorderSize = 0;
            btnAgregarPaquete.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnAgregarPaquete.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnAgregarPaquete.FlatStyle = FlatStyle.Flat;
            btnAgregarPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregarPaquete.ForeColor = Color.White;
            btnAgregarPaquete.Margin = new Padding(0, 4, 8, 0);
            btnAgregarPaquete.Name = "btnAgregarPaquete";
            btnAgregarPaquete.Size = new Size(110, 34);
            btnAgregarPaquete.TabIndex = 4;
            btnAgregarPaquete.Text = "+ Agregar";
            btnAgregarPaquete.UseVisualStyleBackColor = false;
            btnAgregarPaquete.Click += btnAgregarPaquete_Click;

            // 
            // btnEditarPaquete
            // 
            btnEditarPaquete.BackColor = Color.FromArgb(217, 119, 6);
            btnEditarPaquete.Cursor = Cursors.Hand;
            btnEditarPaquete.FlatAppearance.BorderSize = 0;
            btnEditarPaquete.FlatAppearance.MouseDownBackColor = Color.FromArgb(147, 80, 4);
            btnEditarPaquete.FlatAppearance.MouseOverBackColor = Color.FromArgb(182, 99, 5);
            btnEditarPaquete.FlatStyle = FlatStyle.Flat;
            btnEditarPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditarPaquete.ForeColor = Color.White;
            btnEditarPaquete.Margin = new Padding(0, 4, 8, 0);
            btnEditarPaquete.Name = "btnEditarPaquete";
            btnEditarPaquete.Size = new Size(95, 34);
            btnEditarPaquete.TabIndex = 5;
            btnEditarPaquete.Text = "Editar";
            btnEditarPaquete.UseVisualStyleBackColor = false;
            btnEditarPaquete.Click += btnEditarPaquete_Click;

            // 
            // btnEliminarPaquete
            // 
            btnEliminarPaquete.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminarPaquete.Cursor = Cursors.Hand;
            btnEliminarPaquete.FlatAppearance.BorderSize = 0;
            btnEliminarPaquete.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 25, 25);
            btnEliminarPaquete.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 31, 31);
            btnEliminarPaquete.FlatStyle = FlatStyle.Flat;
            btnEliminarPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarPaquete.ForeColor = Color.White;
            btnEliminarPaquete.Margin = new Padding(0, 4, 8, 0);
            btnEliminarPaquete.Name = "btnEliminarPaquete";
            btnEliminarPaquete.Size = new Size(100, 34);
            btnEliminarPaquete.TabIndex = 6;
            btnEliminarPaquete.Text = "Eliminar";
            btnEliminarPaquete.UseVisualStyleBackColor = false;
            btnEliminarPaquete.Click += btnEliminarPaquete_Click;

            // 
            // btnAbrirImportExport
            // 
            btnAbrirImportExport.BackColor = Color.FromArgb(29, 78, 216);
            btnAbrirImportExport.Cursor = Cursors.Hand;
            btnAbrirImportExport.FlatAppearance.BorderSize = 0;
            btnAbrirImportExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnAbrirImportExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnAbrirImportExport.FlatStyle = FlatStyle.Flat;
            btnAbrirImportExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAbrirImportExport.ForeColor = Color.White;
            btnAbrirImportExport.Margin = new Padding(0, 4, 8, 0);
            btnAbrirImportExport.Name = "btnAbrirImportExport";
            btnAbrirImportExport.Size = new Size(210, 34);
            btnAbrirImportExport.TabIndex = 7;
            btnAbrirImportExport.Text = "Importar / Exportar JSON...";
            btnAbrirImportExport.UseVisualStyleBackColor = false;
            btnAbrirImportExport.Click += btnAbrirImportExport_Click;

            // 
            // dgvPaquetes
            // 
            dgvPaquetes.AllowUserToAddRows = false;
            dgvPaquetes.AllowUserToDeleteRows = false;
            dgvPaquetes.AllowUserToResizeRows = false;
            dgvPaquetes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvPaquetes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaquetes.BackgroundColor = Color.White;
            dgvPaquetes.Dock = DockStyle.Fill;
            dgvPaquetes.BorderStyle = BorderStyle.None;
            dgvPaquetes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPaquetes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPaquetes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPaquetes.ColumnHeadersHeight = 40;
            dgvPaquetes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPaquetes.Columns.AddRange(new DataGridViewColumn[] {
                colPaqId,
                colPaqPeso,
                colPaqClase,
                colPaqEstado,
                colPaqOrigen,
                colPaqRuta,
                colPaqValidacion});
            dgvPaquetes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPaquetes.EnableHeadersVisualStyles = false;
            dgvPaquetes.GridColor = Color.FromArgb(226, 232, 240);
            dgvPaquetes.MultiSelect = false;
            dgvPaquetes.Name = "dgvPaquetes";
            dgvPaquetes.ReadOnly = true;
            dgvPaquetes.RowHeadersVisible = false;
            dgvPaquetes.RowTemplate.Height = 32;
            dgvPaquetes.TabIndex = 1;
            dgvPaquetes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // colPaqId
            // 
            colPaqId.FillWeight = 10;
            colPaqId.HeaderText = "ID";
            colPaqId.Name = "Id";

            // 
            // colPaqPeso
            // 
            colPaqPeso.FillWeight = 14;
            colPaqPeso.HeaderText = "Peso (kg)";
            colPaqPeso.Name = "PesoKg";

            // 
            // colPaqClase
            // 
            colPaqClase.FillWeight = 18;
            colPaqClase.HeaderText = "Clase / Clave";
            colPaqClase.Name = "ClaseClave";

            // 
            // colPaqEstado
            // 
            colPaqEstado.FillWeight = 16;
            colPaqEstado.HeaderText = "Estado";
            colPaqEstado.Name = "Estado";

            // 
            // colPaqOrigen
            // 
            colPaqOrigen.FillWeight = 24;
            colPaqOrigen.HeaderText = "De dónde sale";
            colPaqOrigen.Name = "Origen";

            // 
            // colPaqRuta
            // 
            colPaqRuta.FillWeight = 24;
            colPaqRuta.HeaderText = "Hacia dónde va";
            colPaqRuta.Name = "Ruta";

            // 
            // colPaqValidacion
            // 
            colPaqValidacion.FillWeight = 26;
            colPaqValidacion.HeaderText = "Validación en Mapa";
            colPaqValidacion.Name = "ValidacionMapa";

            // 
            // tabGrafo
            // 
            tabGrafo.BackColor = Color.FromArgb(243, 246, 250);
            tabGrafo.Controls.Add(splitGrafo);
            tabGrafo.Location = new Point(4, 30);
            tabGrafo.Name = "tabGrafo";
            tabGrafo.Padding = new Padding(12);
            tabGrafo.Size = new Size(1224, 600);
            tabGrafo.TabIndex = 1;
            tabGrafo.Text = "3. Mapa y Grafo (Dijkstra)";

            // 
            // splitGrafo
            // 
            splitGrafo.Dock = DockStyle.Fill;
            splitGrafo.Location = new Point(12, 12);
            splitGrafo.Name = "splitGrafo";
            splitGrafo.Panel1.Controls.Add(splitMapa);
            splitGrafo.Panel2.Controls.Add(pnlDerecho);
            splitGrafo.Size = new Size(1200, 576);
            splitGrafo.SplitterDistance = 730;
            splitGrafo.SplitterWidth = 6;
            splitGrafo.TabIndex = 0;

            // 
            // splitMapa
            // 
            splitMapa.Dock = DockStyle.Fill;
            splitMapa.Location = new Point(0, 0);
            splitMapa.Name = "splitMapa";
            splitMapa.Orientation = Orientation.Horizontal;
            splitMapa.Panel1.Controls.Add(panelMapa);
            splitMapa.Panel2.Controls.Add(dgvPaquetesGrafo);
            splitMapa.Panel2.Controls.Add(pnlFiltroGrafo);
            splitMapa.Size = new Size(730, 576);
            splitMapa.SplitterDistance = 375;
            splitMapa.SplitterWidth = 6;
            splitMapa.TabIndex = 0;

            // 
            // pnlFiltroGrafo
            // 
            pnlFiltroGrafo.Controls.Add(lblPaquetesGrafo);
            pnlFiltroGrafo.Controls.Add(cmbFiltroRuta);
            pnlFiltroGrafo.Dock = DockStyle.Top;
            pnlFiltroGrafo.Name = "pnlFiltroGrafo";
            pnlFiltroGrafo.Size = new Size(730, 36);
            pnlFiltroGrafo.TabIndex = 0;

            // 
            // lblPaquetesGrafo
            // 
            lblPaquetesGrafo.AutoSize = true;
            lblPaquetesGrafo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaquetesGrafo.Location = new Point(4, 9);
            lblPaquetesGrafo.Name = "lblPaquetesGrafo";
            lblPaquetesGrafo.TabIndex = 0;
            lblPaquetesGrafo.Text = "Paquetes por ruta y prioridad:";

            // 
            // cmbFiltroRuta
            // 
            cmbFiltroRuta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroRuta.Items.AddRange(new object[] { "Todas las rutas" });
            cmbFiltroRuta.Location = new Point(230, 6);
            cmbFiltroRuta.Name = "cmbFiltroRuta";
            cmbFiltroRuta.Size = new Size(260, 23);
            cmbFiltroRuta.TabIndex = 1;
            cmbFiltroRuta.SelectedIndexChanged += cmbFiltroRuta_SelectedIndexChanged;

            // 
            // dgvPaquetesGrafo
            // 
            dgvPaquetesGrafo.AllowUserToAddRows = false;
            dgvPaquetesGrafo.AllowUserToDeleteRows = false;
            dgvPaquetesGrafo.AllowUserToResizeRows = false;
            dgvPaquetesGrafo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle20;
            dgvPaquetesGrafo.BorderStyle = BorderStyle.FixedSingle;
            dgvPaquetesGrafo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPaquetesGrafo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPaquetesGrafo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            dgvPaquetesGrafo.ColumnHeadersHeight = 36;
            dgvPaquetesGrafo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPaquetesGrafo.DefaultCellStyle = dataGridViewCellStyle21;
            dgvPaquetesGrafo.EnableHeadersVisualStyles = false;
            dgvPaquetesGrafo.GridColor = Color.FromArgb(226, 232, 240);
            dgvPaquetesGrafo.RowTemplate.Height = 28;
            dgvPaquetesGrafo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaquetesGrafo.BackgroundColor = Color.White;
            dgvPaquetesGrafo.Columns.AddRange(new DataGridViewColumn[] { colGrafoRuta, colGrafoTurno, colGrafoId, colGrafoClase, colGrafoEstado, colGrafoOrigen, colGrafoDestino });
            dgvPaquetesGrafo.Dock = DockStyle.Fill;
            dgvPaquetesGrafo.MultiSelect = false;
            dgvPaquetesGrafo.Name = "dgvPaquetesGrafo";
            dgvPaquetesGrafo.ReadOnly = true;
            dgvPaquetesGrafo.RowHeadersVisible = false;
            dgvPaquetesGrafo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPaquetesGrafo.TabIndex = 1;
            dgvPaquetesGrafo.CellClick += dgvPaquetesGrafo_CellClick;

            // 
            // colGrafoRuta
            // 
            colGrafoRuta.FillWeight = 110F;
            colGrafoRuta.HeaderText = "Ruta";
            colGrafoRuta.Name = "GrafoRuta";
            colGrafoRuta.ReadOnly = true;

            // 
            // colGrafoTurno
            // 
            colGrafoTurno.FillWeight = 45F;
            colGrafoTurno.HeaderText = "Prioridad";
            colGrafoTurno.Name = "GrafoTurno";
            colGrafoTurno.ReadOnly = true;

            // 
            // colGrafoId
            // 
            colGrafoId.FillWeight = 40F;
            colGrafoId.HeaderText = "ID";
            colGrafoId.Name = "GrafoId";
            colGrafoId.ReadOnly = true;

            // 
            // colGrafoClase
            // 
            colGrafoClase.FillWeight = 55F;
            colGrafoClase.HeaderText = "Clase";
            colGrafoClase.Name = "GrafoClase";
            colGrafoClase.ReadOnly = true;

            // 
            // colGrafoEstado
            // 
            colGrafoEstado.FillWeight = 60F;
            colGrafoEstado.HeaderText = "Estado";
            colGrafoEstado.Name = "GrafoEstado";
            colGrafoEstado.ReadOnly = true;

            // 
            // colGrafoOrigen
            // 
            colGrafoOrigen.FillWeight = 110F;
            colGrafoOrigen.HeaderText = "De dónde sale";
            colGrafoOrigen.Name = "GrafoOrigen";
            colGrafoOrigen.ReadOnly = true;

            // 
            // colGrafoDestino
            // 
            colGrafoDestino.FillWeight = 130F;
            colGrafoDestino.HeaderText = "Hacia dónde va";
            colGrafoDestino.Name = "GrafoDestino";
            colGrafoDestino.ReadOnly = true;

            // 
            // panelMapa
            // 
            panelMapa.Dock = DockStyle.Fill;
            panelMapa.Location = new Point(0, 0);
            panelMapa.Name = "panelMapa";
            panelMapa.Size = new Size(730, 375);
            panelMapa.TabIndex = 0;

            // 
            // pnlDerecho
            // 
            pnlDerecho.AutoScroll = true;
            pnlDerecho.AutoScrollMinSize = new Size(0, 1218);
            pnlDerecho.Controls.Add(cardCamiones);
            pnlDerecho.Controls.Add(pnlEspacio2);
            pnlDerecho.Controls.Add(cardDijkstra);
            pnlDerecho.Controls.Add(pnlEspacio1);
            pnlDerecho.Controls.Add(cardAristas);
            pnlDerecho.Controls.Add(pnlEspacioDespacho);
            pnlDerecho.Controls.Add(cardDespacho);
            pnlDerecho.Dock = DockStyle.Fill;
            pnlDerecho.Location = new Point(0, 0);
            pnlDerecho.Name = "pnlDerecho";
            pnlDerecho.Padding = new Padding(8, 0, 0, 0);
            pnlDerecho.Size = new Size(464, 576);
            pnlDerecho.TabIndex = 0;

            // 
            // cardAristas
            // 
            cardAristas.BackColor = Color.White;
            cardAristas.BorderStyle = BorderStyle.FixedSingle;
            cardAristas.Controls.Add(lblAristaOrigen);
            cardAristas.Controls.Add(cmbAristaOrigen);
            cardAristas.Controls.Add(lblAristaDestino);
            cardAristas.Controls.Add(cmbAristaDestino);
            cardAristas.Controls.Add(lblAristaPeso);
            cardAristas.Controls.Add(numAristaPeso);
            cardAristas.Controls.Add(btnAltaArista);
            cardAristas.Controls.Add(btnBajaArista);
            cardAristas.Controls.Add(btnNuevaUbicacion);
            cardAristas.Controls.Add(lblNotaSimple);
            cardAristas.Controls.Add(lblCardAristas);
            cardAristas.Dock = DockStyle.Top;
            cardAristas.Location = new Point(8, 0);
            cardAristas.Name = "cardAristas";
            cardAristas.Size = new Size(456, 232);
            cardAristas.TabIndex = 0;

            // 
            // lblCardAristas
            // 
            lblCardAristas.AutoSize = true;
            lblCardAristas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardAristas.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardAristas.Location = new Point(14, 8);
            lblCardAristas.Name = "lblCardAristas";
            lblCardAristas.TabIndex = 0;
            lblCardAristas.Text = "Aristas y Ubicaciones (Grafo No Dirigido)";

            // 
            // pnlEspacio1
            // 
            pnlEspacio1.Dock = DockStyle.Top;
            pnlEspacio1.Location = new Point(8, 232);
            pnlEspacio1.Name = "pnlEspacio1";
            pnlEspacio1.Size = new Size(456, 10);
            pnlEspacio1.TabIndex = 3;

            // 
            // lblAristaOrigen
            // 
            lblAristaOrigen.AutoSize = true;
            lblAristaOrigen.Font = new Font("Segoe UI", 9F);
            lblAristaOrigen.ForeColor = Color.FromArgb(30, 41, 59);
            lblAristaOrigen.Location = new Point(14, 44);
            lblAristaOrigen.Name = "lblAristaOrigen";
            lblAristaOrigen.TabIndex = 0;
            lblAristaOrigen.Text = "Origen:";

            // 
            // cmbAristaOrigen
            // 
            cmbAristaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAristaOrigen.FormattingEnabled = true;
            cmbAristaOrigen.Location = new Point(72, 40);
            cmbAristaOrigen.Name = "cmbAristaOrigen";
            cmbAristaOrigen.Size = new Size(130, 23);
            cmbAristaOrigen.TabIndex = 1;

            // 
            // lblAristaDestino
            // 
            lblAristaDestino.AutoSize = true;
            lblAristaDestino.Font = new Font("Segoe UI", 9F);
            lblAristaDestino.ForeColor = Color.FromArgb(30, 41, 59);
            lblAristaDestino.Location = new Point(216, 44);
            lblAristaDestino.Name = "lblAristaDestino";
            lblAristaDestino.TabIndex = 2;
            lblAristaDestino.Text = "Destino:";

            // 
            // cmbAristaDestino
            // 
            cmbAristaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAristaDestino.FormattingEnabled = true;
            cmbAristaDestino.Location = new Point(276, 40);
            cmbAristaDestino.Name = "cmbAristaDestino";
            cmbAristaDestino.Size = new Size(130, 23);
            cmbAristaDestino.TabIndex = 3;

            // 
            // lblAristaPeso
            // 
            lblAristaPeso.AutoSize = true;
            lblAristaPeso.Font = new Font("Segoe UI", 9F);
            lblAristaPeso.ForeColor = Color.FromArgb(30, 41, 59);
            lblAristaPeso.Location = new Point(14, 86);
            lblAristaPeso.Name = "lblAristaPeso";
            lblAristaPeso.TabIndex = 4;
            lblAristaPeso.Text = "Peso (km):";

            // 
            // numAristaPeso
            // 
            numAristaPeso.DecimalPlaces = 1;
            numAristaPeso.Location = new Point(86, 82);
            numAristaPeso.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numAristaPeso.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            numAristaPeso.Name = "numAristaPeso";
            numAristaPeso.Size = new Size(88, 23);
            numAristaPeso.TabIndex = 5;
            numAristaPeso.Value = new decimal(new int[] { 45, 0, 0, 65536 });

            // 
            // btnAltaArista
            // 
            btnAltaArista.BackColor = Color.FromArgb(29, 78, 216);
            btnAltaArista.Cursor = Cursors.Hand;
            btnAltaArista.FlatAppearance.BorderSize = 0;
            btnAltaArista.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnAltaArista.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnAltaArista.FlatStyle = FlatStyle.Flat;
            btnAltaArista.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAltaArista.ForeColor = Color.White;
            btnAltaArista.Location = new Point(186, 77);
            btnAltaArista.Name = "btnAltaArista";
            btnAltaArista.Size = new Size(108, 34);
            btnAltaArista.TabIndex = 6;
            btnAltaArista.Text = "Alta Arista";
            btnAltaArista.UseVisualStyleBackColor = false;
            btnAltaArista.Click += btnAltaArista_Click;

            // 
            // btnBajaArista
            // 
            btnBajaArista.BackColor = Color.FromArgb(220, 38, 38);
            btnBajaArista.Cursor = Cursors.Hand;
            btnBajaArista.FlatAppearance.BorderSize = 0;
            btnBajaArista.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 25, 25);
            btnBajaArista.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 31, 31);
            btnBajaArista.FlatStyle = FlatStyle.Flat;
            btnBajaArista.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBajaArista.ForeColor = Color.White;
            btnBajaArista.Location = new Point(302, 77);
            btnBajaArista.Name = "btnBajaArista";
            btnBajaArista.Size = new Size(108, 34);
            btnBajaArista.TabIndex = 7;
            btnBajaArista.Text = "Baja Arista";
            btnBajaArista.UseVisualStyleBackColor = false;
            btnBajaArista.Click += btnBajaArista_Click;

            // 
            // btnNuevaUbicacion
            // 
            btnNuevaUbicacion.BackColor = Color.FromArgb(5, 150, 105);
            btnNuevaUbicacion.Cursor = Cursors.Hand;
            btnNuevaUbicacion.FlatAppearance.BorderSize = 0;
            btnNuevaUbicacion.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnNuevaUbicacion.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnNuevaUbicacion.FlatStyle = FlatStyle.Flat;
            btnNuevaUbicacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevaUbicacion.ForeColor = Color.White;
            btnNuevaUbicacion.Location = new Point(14, 124);
            btnNuevaUbicacion.Name = "btnNuevaUbicacion";
            btnNuevaUbicacion.Size = new Size(432, 38);
            btnNuevaUbicacion.TabIndex = 8;
            btnNuevaUbicacion.Text = "+ Nueva Ubicación con Conexiones...";
            btnNuevaUbicacion.UseVisualStyleBackColor = false;
            btnNuevaUbicacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnNuevaUbicacion.Click += btnNuevaUbicacion_Click;

            // 
            // lblNotaSimple
            // 
            lblNotaSimple.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNotaSimple.Font = new Font("Segoe UI", 9F);
            lblNotaSimple.ForeColor = Color.FromArgb(100, 116, 139);
            lblNotaSimple.Location = new Point(14, 170);
            lblNotaSimple.Name = "lblNotaSimple";
            lblNotaSimple.Size = new Size(428, 52);
            lblNotaSimple.TabIndex = 9;
            lblNotaSimple.Text = "Grafo simple: no permite lazos ni aristas repetidas. Al agregar ubicación se eligen sus nodos conectados.";

            // 
            // cardDijkstra
            // 
            cardDijkstra.BackColor = Color.White;
            cardDijkstra.BorderStyle = BorderStyle.FixedSingle;
            cardDijkstra.Controls.Add(lblDijkstraOrigen);
            cardDijkstra.Controls.Add(cmbDijkstraOrigen);
            cardDijkstra.Controls.Add(lblDijkstraDestino);
            cardDijkstra.Controls.Add(cmbDijkstraDestino);
            cardDijkstra.Controls.Add(btnCalcularDijkstra);
            cardDijkstra.Controls.Add(btnLimpiarDijkstra);
            cardDijkstra.Controls.Add(lblResultadoDijkstra);
            cardDijkstra.Controls.Add(lblCardDijkstra);
            cardDijkstra.Dock = DockStyle.Top;
            cardDijkstra.Location = new Point(8, 242);
            cardDijkstra.Name = "cardDijkstra";
            cardDijkstra.Size = new Size(456, 186);
            cardDijkstra.TabIndex = 1;

            // 
            // lblCardDijkstra
            // 
            lblCardDijkstra.AutoSize = true;
            lblCardDijkstra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardDijkstra.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardDijkstra.Location = new Point(14, 8);
            lblCardDijkstra.Name = "lblCardDijkstra";
            lblCardDijkstra.TabIndex = 0;
            lblCardDijkstra.Text = "Ruta Más Corta (Algoritmo de Dijkstra)";

            // 
            // pnlEspacio2
            // 
            pnlEspacio2.Dock = DockStyle.Top;
            pnlEspacio2.Location = new Point(8, 428);
            pnlEspacio2.Name = "pnlEspacio2";
            pnlEspacio2.Size = new Size(456, 10);
            pnlEspacio2.TabIndex = 1;

            // 
            // lblDijkstraOrigen
            // 
            lblDijkstraOrigen.AutoSize = true;
            lblDijkstraOrigen.Font = new Font("Segoe UI", 9F);
            lblDijkstraOrigen.ForeColor = Color.FromArgb(30, 41, 59);
            lblDijkstraOrigen.Location = new Point(14, 44);
            lblDijkstraOrigen.Name = "lblDijkstraOrigen";
            lblDijkstraOrigen.TabIndex = 0;
            lblDijkstraOrigen.Text = "Desde:";

            // 
            // cmbDijkstraOrigen
            // 
            cmbDijkstraOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDijkstraOrigen.FormattingEnabled = true;
            cmbDijkstraOrigen.Location = new Point(72, 40);
            cmbDijkstraOrigen.Name = "cmbDijkstraOrigen";
            cmbDijkstraOrigen.Size = new Size(130, 23);
            cmbDijkstraOrigen.TabIndex = 1;

            // 
            // lblDijkstraDestino
            // 
            lblDijkstraDestino.AutoSize = true;
            lblDijkstraDestino.Font = new Font("Segoe UI", 9F);
            lblDijkstraDestino.ForeColor = Color.FromArgb(30, 41, 59);
            lblDijkstraDestino.Location = new Point(216, 44);
            lblDijkstraDestino.Name = "lblDijkstraDestino";
            lblDijkstraDestino.TabIndex = 2;
            lblDijkstraDestino.Text = "Hasta:";

            // 
            // cmbDijkstraDestino
            // 
            cmbDijkstraDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDijkstraDestino.FormattingEnabled = true;
            cmbDijkstraDestino.Location = new Point(276, 40);
            cmbDijkstraDestino.Name = "cmbDijkstraDestino";
            cmbDijkstraDestino.Size = new Size(130, 23);
            cmbDijkstraDestino.TabIndex = 3;

            // 
            // btnCalcularDijkstra
            // 
            btnCalcularDijkstra.BackColor = Color.FromArgb(185, 28, 28);
            btnCalcularDijkstra.Cursor = Cursors.Hand;
            btnCalcularDijkstra.FlatAppearance.BorderSize = 0;
            btnCalcularDijkstra.FlatAppearance.MouseDownBackColor = Color.FromArgb(125, 19, 19);
            btnCalcularDijkstra.FlatAppearance.MouseOverBackColor = Color.FromArgb(155, 23, 23);
            btnCalcularDijkstra.FlatStyle = FlatStyle.Flat;
            btnCalcularDijkstra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCalcularDijkstra.ForeColor = Color.White;
            btnCalcularDijkstra.Location = new Point(14, 78);
            btnCalcularDijkstra.Name = "btnCalcularDijkstra";
            btnCalcularDijkstra.Size = new Size(212, 36);
            btnCalcularDijkstra.TabIndex = 4;
            btnCalcularDijkstra.Text = "Calcular Ruta Óptima";
            btnCalcularDijkstra.UseVisualStyleBackColor = false;
            btnCalcularDijkstra.Click += btnCalcularDijkstra_Click;

            // 
            // btnLimpiarDijkstra
            // 
            btnLimpiarDijkstra.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarDijkstra.Cursor = Cursors.Hand;
            btnLimpiarDijkstra.FlatAppearance.BorderSize = 0;
            btnLimpiarDijkstra.FlatAppearance.MouseDownBackColor = Color.FromArgb(68, 78, 94);
            btnLimpiarDijkstra.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 97, 116);
            btnLimpiarDijkstra.FlatStyle = FlatStyle.Flat;
            btnLimpiarDijkstra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarDijkstra.ForeColor = Color.White;
            btnLimpiarDijkstra.Location = new Point(234, 78);
            btnLimpiarDijkstra.Name = "btnLimpiarDijkstra";
            btnLimpiarDijkstra.Size = new Size(200, 36);
            btnLimpiarDijkstra.TabIndex = 5;
            btnLimpiarDijkstra.Text = "Limpiar Resaltado";
            btnLimpiarDijkstra.UseVisualStyleBackColor = false;
            btnLimpiarDijkstra.Click += btnLimpiarDijkstra_Click;

            // 
            // lblResultadoDijkstra
            // 
            lblResultadoDijkstra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResultadoDijkstra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultadoDijkstra.ForeColor = Color.FromArgb(30, 41, 59);
            lblResultadoDijkstra.Location = new Point(14, 124);
            lblResultadoDijkstra.Name = "lblResultadoDijkstra";
            lblResultadoDijkstra.Size = new Size(428, 52);
            lblResultadoDijkstra.TabIndex = 6;
            lblResultadoDijkstra.Text = "Seleccione origen y destino para calcular la ruta.";

            // 
            // cardCamiones
            // 
            cardCamiones.BackColor = Color.White;
            cardCamiones.BorderStyle = BorderStyle.FixedSingle;
            cardCamiones.Controls.Add(dgvCamiones);
            cardCamiones.Controls.Add(pnlControlCamion);
            cardCamiones.Controls.Add(lblCardCamiones);
            cardCamiones.Dock = DockStyle.Fill;
            cardCamiones.Location = new Point(8, 438);
            cardCamiones.Name = "cardCamiones";
            cardCamiones.Padding = new Padding(8, 36, 8, 8);
            cardCamiones.Size = new Size(456, 138);
            cardCamiones.TabIndex = 2;

            // 
            // lblCardCamiones
            // 
            lblCardCamiones.AutoSize = true;
            lblCardCamiones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardCamiones.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardCamiones.Location = new Point(14, 8);
            lblCardCamiones.Name = "lblCardCamiones";
            lblCardCamiones.TabIndex = 0;
            lblCardCamiones.Text = "Flotilla de Camiones (5 unidades precargadas)";

            // 
            // pnlControlCamion
            // 
            pnlControlCamion.Controls.Add(cmbEstadoCamion);
            pnlControlCamion.Controls.Add(cmbUbicacionCamion);
            pnlControlCamion.Controls.Add(btnActualizarCamion);
            pnlControlCamion.Dock = DockStyle.Bottom;
            pnlControlCamion.Location = new Point(0, 0);
            pnlControlCamion.Name = "pnlControlCamion";
            pnlControlCamion.Padding = new Padding(0, 4, 0, 0);
            pnlControlCamion.Size = new Size(1180, 46);
            pnlControlCamion.TabIndex = 0;
            pnlControlCamion.WrapContents = false;

            // 
            // cmbEstadoCamion
            // 
            cmbEstadoCamion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoCamion.FormattingEnabled = true;
            cmbEstadoCamion.Margin = new Padding(0, 9, 8, 0);
            cmbEstadoCamion.Name = "cmbEstadoCamion";
            cmbEstadoCamion.Size = new Size(140, 23);
            cmbEstadoCamion.TabIndex = 0;

            // 
            // cmbUbicacionCamion
            // 
            cmbUbicacionCamion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUbicacionCamion.FormattingEnabled = true;
            cmbUbicacionCamion.Margin = new Padding(0, 9, 8, 0);
            cmbUbicacionCamion.Name = "cmbUbicacionCamion";
            cmbUbicacionCamion.Size = new Size(115, 23);
            cmbUbicacionCamion.TabIndex = 1;

            // 
            // btnActualizarCamion
            // 
            btnActualizarCamion.BackColor = Color.FromArgb(51, 65, 85);
            btnActualizarCamion.Cursor = Cursors.Hand;
            btnActualizarCamion.FlatAppearance.BorderSize = 0;
            btnActualizarCamion.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 44, 57);
            btnActualizarCamion.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 54, 71);
            btnActualizarCamion.FlatStyle = FlatStyle.Flat;
            btnActualizarCamion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizarCamion.ForeColor = Color.White;
            btnActualizarCamion.Margin = new Padding(0, 4, 8, 0);
            btnActualizarCamion.Name = "btnActualizarCamion";
            btnActualizarCamion.Size = new Size(150, 34);
            btnActualizarCamion.TabIndex = 2;
            btnActualizarCamion.Text = "Actualizar Camión";
            btnActualizarCamion.UseVisualStyleBackColor = false;
            btnActualizarCamion.Click += btnActualizarCamion_Click;

            // 
            // dgvCamiones
            // 
            dgvCamiones.AllowUserToAddRows = false;
            dgvCamiones.AllowUserToDeleteRows = false;
            dgvCamiones.AllowUserToResizeRows = false;
            dgvCamiones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvCamiones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCamiones.BackgroundColor = Color.White;
            dgvCamiones.Dock = DockStyle.Fill;
            dgvCamiones.BorderStyle = BorderStyle.None;
            dgvCamiones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCamiones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCamiones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvCamiones.ColumnHeadersHeight = 40;
            dgvCamiones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCamiones.Columns.AddRange(new DataGridViewColumn[] {
                colCamId,
                colCamPlaca,
                colCamModelo,
                colCamCapacidad,
                colCamEstado,
                colCamUbicacion});
            dgvCamiones.DefaultCellStyle = dataGridViewCellStyle6;
            dgvCamiones.EnableHeadersVisualStyles = false;
            dgvCamiones.GridColor = Color.FromArgb(226, 232, 240);
            dgvCamiones.MultiSelect = false;
            dgvCamiones.Name = "dgvCamiones";
            dgvCamiones.ReadOnly = true;
            dgvCamiones.RowHeadersVisible = false;
            dgvCamiones.RowTemplate.Height = 32;
            dgvCamiones.TabIndex = 1;
            dgvCamiones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCamiones.SelectionChanged += dgvCamiones_SelectionChanged;

            // 
            // colCamId
            // 
            colCamId.FillWeight = 10;
            colCamId.HeaderText = "ID";
            colCamId.Name = "Id";

            // 
            // colCamPlaca
            // 
            colCamPlaca.FillWeight = 18;
            colCamPlaca.HeaderText = "Placa";
            colCamPlaca.Name = "Placa";

            // 
            // colCamModelo
            // 
            colCamModelo.FillWeight = 26;
            colCamModelo.HeaderText = "Modelo";
            colCamModelo.Name = "Modelo";

            // 
            // colCamCapacidad
            // 
            colCamCapacidad.FillWeight = 16;
            colCamCapacidad.HeaderText = "Cap. kg";
            colCamCapacidad.Name = "Capacidad";

            // 
            // colCamEstado
            // 
            colCamEstado.FillWeight = 24;
            colCamEstado.HeaderText = "Estado";
            colCamEstado.Name = "Estado";

            // 
            // colCamUbicacion
            // 
            colCamUbicacion.FillWeight = 16;
            colCamUbicacion.HeaderText = "Nodo";
            colCamUbicacion.Name = "Ubicacion";

            // 
            // tabGraficas
            // 
            tabGraficas.BackColor = Color.FromArgb(243, 246, 250);
            tabGraficas.Controls.Add(splitGraficas);
            tabGraficas.Controls.Add(lblResumenSimulacion);
            tabGraficas.Controls.Add(pnlToolbarGraficas);
            tabGraficas.Location = new Point(4, 30);
            tabGraficas.Name = "tabGraficas";
            tabGraficas.Padding = new Padding(12);
            tabGraficas.Size = new Size(1224, 600);
            tabGraficas.TabIndex = 2;
            tabGraficas.Text = "4. Gráficas Pila vs Cola";

            // 
            // pnlToolbarGraficas
            // 
            pnlToolbarGraficas.AutoScroll = true;
            pnlToolbarGraficas.BackColor = Color.FromArgb(255, 255, 255);
            pnlToolbarGraficas.Controls.Add(btnSimularEntrega);
            pnlToolbarGraficas.Controls.Add(lblTipoGrafica);
            pnlToolbarGraficas.Controls.Add(cmbTipoGraficaSim);
            pnlToolbarGraficas.Controls.Add(btnExportarGraficaPng);
            pnlToolbarGraficas.Dock = DockStyle.Top;
            pnlToolbarGraficas.Location = new Point(0, 0);
            pnlToolbarGraficas.Name = "pnlToolbarGraficas";
            pnlToolbarGraficas.Padding = new Padding(8, 6, 8, 0);
            pnlToolbarGraficas.Size = new Size(1180, 52);
            pnlToolbarGraficas.TabIndex = 0;
            pnlToolbarGraficas.WrapContents = false;

            // 
            // btnSimularEntrega
            // 
            btnSimularEntrega.BackColor = Color.FromArgb(29, 78, 216);
            btnSimularEntrega.Cursor = Cursors.Hand;
            btnSimularEntrega.FlatAppearance.BorderSize = 0;
            btnSimularEntrega.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnSimularEntrega.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnSimularEntrega.FlatStyle = FlatStyle.Flat;
            btnSimularEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSimularEntrega.ForeColor = Color.White;
            btnSimularEntrega.Margin = new Padding(0, 4, 8, 0);
            btnSimularEntrega.Name = "btnSimularEntrega";
            btnSimularEntrega.Size = new Size(265, 34);
            btnSimularEntrega.TabIndex = 0;
            btnSimularEntrega.Text = "Simular Repartición (LIFO vs FIFO)";
            btnSimularEntrega.UseVisualStyleBackColor = false;
            btnSimularEntrega.Click += btnSimularEntrega_Click;

            // 
            // lblTipoGrafica
            // 
            lblTipoGrafica.AutoSize = true;
            lblTipoGrafica.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipoGrafica.ForeColor = Color.FromArgb(51, 65, 85);
            lblTipoGrafica.Margin = new Padding(12, 13, 6, 0);
            lblTipoGrafica.Name = "lblTipoGrafica";
            lblTipoGrafica.TabIndex = 1;
            lblTipoGrafica.Text = "Tipo de gráfico:";

            // 
            // cmbTipoGraficaSim
            // 
            cmbTipoGraficaSim.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoGraficaSim.FormattingEnabled = true;
            cmbTipoGraficaSim.Items.AddRange(new object[] { "Líneas", "Barras" });
            cmbTipoGraficaSim.Margin = new Padding(0, 9, 10, 0);
            cmbTipoGraficaSim.Name = "cmbTipoGraficaSim";
            cmbTipoGraficaSim.Size = new Size(120, 23);
            cmbTipoGraficaSim.TabIndex = 2;
            cmbTipoGraficaSim.SelectedIndex = 0;
            cmbTipoGraficaSim.SelectedIndexChanged += cmbTipoGraficaSim_SelectedIndexChanged;

            // 
            // btnExportarGraficaPng
            // 
            btnExportarGraficaPng.BackColor = Color.FromArgb(5, 150, 105);
            btnExportarGraficaPng.Cursor = Cursors.Hand;
            btnExportarGraficaPng.FlatAppearance.BorderSize = 0;
            btnExportarGraficaPng.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnExportarGraficaPng.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnExportarGraficaPng.FlatStyle = FlatStyle.Flat;
            btnExportarGraficaPng.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportarGraficaPng.ForeColor = Color.White;
            btnExportarGraficaPng.Margin = new Padding(0, 4, 8, 0);
            btnExportarGraficaPng.Name = "btnExportarGraficaPng";
            btnExportarGraficaPng.Size = new Size(200, 34);
            btnExportarGraficaPng.TabIndex = 3;
            btnExportarGraficaPng.Text = "Exportar Gráfica a PNG...";
            btnExportarGraficaPng.UseVisualStyleBackColor = false;
            btnExportarGraficaPng.Click += btnExportarGraficaPng_Click;

            // 
            // lblResumenSimulacion
            // 
            lblResumenSimulacion.Dock = DockStyle.Top;
            lblResumenSimulacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResumenSimulacion.ForeColor = Color.FromArgb(30, 41, 59);
            lblResumenSimulacion.Name = "lblResumenSimulacion";
            lblResumenSimulacion.Size = new Size(1180, 34);
            lblResumenSimulacion.TabIndex = 1;
            lblResumenSimulacion.Text = "Presione 'Simular Repartición' para comparar Pila (LIFO) vs Cola (FIFO).";
            lblResumenSimulacion.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // splitGraficas
            // 
            splitGraficas.Dock = DockStyle.Fill;
            splitGraficas.Location = new Point(12, 98);
            splitGraficas.Name = "splitGraficas";
            splitGraficas.Orientation = Orientation.Horizontal;
            splitGraficas.Panel1.Controls.Add(chartSimulacion);
            splitGraficas.Panel2.Controls.Add(dgvSimulacion);
            splitGraficas.Size = new Size(1200, 490);
            splitGraficas.SplitterDistance = 300;
            splitGraficas.SplitterWidth = 6;
            splitGraficas.TabIndex = 2;

            // 
            // chartSimulacion
            // 
            chartSimulacion.BackColor = Color.White;
            chartSimulacion.ChartAreas.Add(chartAreaSimulacion);
            chartSimulacion.Dock = DockStyle.Fill;
            chartSimulacion.Legends.Add(legendSimulacion);
            chartSimulacion.Name = "chartSimulacion";
            chartSimulacion.Series.Add(seriePila);
            chartSimulacion.Series.Add(serieCola);
            chartSimulacion.TabIndex = 0;
            chartSimulacion.Titles.Add(titleSimulacion);

            // 
            // chartAreaSimulacion
            // 
            chartAreaSimulacion.Name = "AreaPrincipal";
            chartAreaSimulacion.AxisX.Title = "Orden de Entrega";
            chartAreaSimulacion.AxisX.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            chartAreaSimulacion.AxisX.LineColor = Color.FromArgb(148, 163, 184);
            chartAreaSimulacion.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            chartAreaSimulacion.AxisY.Title = "Tiempo Acumulado (min)";
            chartAreaSimulacion.AxisY.TitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            chartAreaSimulacion.AxisY.LineColor = Color.FromArgb(148, 163, 184);
            chartAreaSimulacion.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);

            // 
            // legendSimulacion
            // 
            legendSimulacion.Docking = Docking.Top;
            legendSimulacion.Font = new Font("Segoe UI", 9F);
            legendSimulacion.Name = "Leyenda";

            // 
            // titleSimulacion
            // 
            titleSimulacion.Docking = Docking.Top;
            titleSimulacion.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            titleSimulacion.ForeColor = Color.FromArgb(30, 41, 59);
            titleSimulacion.Name = "titleSimulacion";
            titleSimulacion.Text = "Comparativa de Tiempo Acumulado de Reparto: Pila (LIFO) vs Cola (FIFO)";

            // 
            // seriePila
            // 
            seriePila.ChartArea = "AreaPrincipal";
            seriePila.ChartType = SeriesChartType.Line;
            seriePila.Color = Color.FromArgb(220, 38, 38);
            seriePila.Legend = "Leyenda";
            seriePila.LegendText = "Pila (LIFO)";
            seriePila.Name = "SeriePila";
            seriePila.BorderWidth = 3;
            seriePila.MarkerStyle = MarkerStyle.Circle;
            seriePila.MarkerSize = 7;

            // 
            // serieCola
            // 
            serieCola.ChartArea = "AreaPrincipal";
            serieCola.ChartType = SeriesChartType.Line;
            serieCola.Color = Color.FromArgb(29, 78, 216);
            serieCola.Legend = "Leyenda";
            serieCola.LegendText = "Cola (FIFO)";
            serieCola.Name = "SerieCola";
            serieCola.BorderWidth = 3;
            serieCola.MarkerStyle = MarkerStyle.Diamond;
            serieCola.MarkerSize = 7;

            // 
            // dgvSimulacion
            // 
            dgvSimulacion.AllowUserToAddRows = false;
            dgvSimulacion.AllowUserToDeleteRows = false;
            dgvSimulacion.AllowUserToResizeRows = false;
            dgvSimulacion.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvSimulacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSimulacion.BackgroundColor = Color.White;
            dgvSimulacion.Dock = DockStyle.Fill;
            dgvSimulacion.BorderStyle = BorderStyle.None;
            dgvSimulacion.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSimulacion.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSimulacion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvSimulacion.ColumnHeadersHeight = 40;
            dgvSimulacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSimulacion.Columns.AddRange(new DataGridViewColumn[] {
                colSimPaso,
                colSimPilaPaq,
                colSimPilaAcum,
                colSimColaPaq,
                colSimColaAcum});
            dgvSimulacion.DefaultCellStyle = dataGridViewCellStyle9;
            dgvSimulacion.EnableHeadersVisualStyles = false;
            dgvSimulacion.GridColor = Color.FromArgb(226, 232, 240);
            dgvSimulacion.MultiSelect = false;
            dgvSimulacion.Name = "dgvSimulacion";
            dgvSimulacion.ReadOnly = true;
            dgvSimulacion.RowHeadersVisible = false;
            dgvSimulacion.RowTemplate.Height = 32;
            dgvSimulacion.TabIndex = 0;
            dgvSimulacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // colSimPaso
            // 
            colSimPaso.FillWeight = 10;
            colSimPaso.HeaderText = "Orden";
            colSimPaso.Name = "Paso";

            // 
            // colSimPilaPaq
            // 
            colSimPilaPaq.FillWeight = 22;
            colSimPilaPaq.HeaderText = "Paquete Pila (LIFO)";
            colSimPilaPaq.Name = "PilaPaq";

            // 
            // colSimPilaAcum
            // 
            colSimPilaAcum.FillWeight = 20;
            colSimPilaAcum.HeaderText = "Acum. Pila (min)";
            colSimPilaAcum.Name = "PilaAcum";

            // 
            // colSimColaPaq
            // 
            colSimColaPaq.FillWeight = 22;
            colSimColaPaq.HeaderText = "Paquete Cola (FIFO)";
            colSimColaPaq.Name = "ColaPaq";

            // 
            // colSimColaAcum
            // 
            colSimColaAcum.FillWeight = 20;
            colSimColaAcum.HeaderText = "Acum. Cola (min)";
            colSimColaAcum.Name = "ColaAcum";

            // 
            // tabPrioridad
            // 
            tabPrioridad.BackColor = Color.FromArgb(243, 246, 250);
            tabPrioridad.Controls.Add(dgvPrioridad);
            tabPrioridad.Controls.Add(lblInfoPrioridad);
            tabPrioridad.Controls.Add(pnlToolbarPrioridad);
            tabPrioridad.Location = new Point(4, 30);
            tabPrioridad.Name = "tabPrioridad";
            tabPrioridad.Padding = new Padding(12);
            tabPrioridad.Size = new Size(1224, 600);
            tabPrioridad.TabIndex = 3;
            tabPrioridad.Text = "5. Lista Prioritaria (Heap)";

            // 
            // pnlToolbarPrioridad
            // 
            pnlToolbarPrioridad.AutoScroll = true;
            pnlToolbarPrioridad.BackColor = Color.FromArgb(255, 255, 255);
            pnlToolbarPrioridad.Controls.Add(lblCriterio);
            pnlToolbarPrioridad.Controls.Add(cmbCriterioPrioridad);
            pnlToolbarPrioridad.Controls.Add(btnGenerarPrioridad);
            pnlToolbarPrioridad.Controls.Add(btnExportarPrioridadJson);
            pnlToolbarPrioridad.Controls.Add(btnExportarPrioridadCsv);
            pnlToolbarPrioridad.Dock = DockStyle.Top;
            pnlToolbarPrioridad.Location = new Point(0, 0);
            pnlToolbarPrioridad.Name = "pnlToolbarPrioridad";
            pnlToolbarPrioridad.Padding = new Padding(8, 6, 8, 0);
            pnlToolbarPrioridad.Size = new Size(1180, 52);
            pnlToolbarPrioridad.TabIndex = 0;
            pnlToolbarPrioridad.WrapContents = false;

            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCriterio.ForeColor = Color.FromArgb(51, 65, 85);
            lblCriterio.Margin = new Padding(0, 13, 6, 0);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.TabIndex = 0;
            lblCriterio.Text = "Criterio de prioridad:";

            // 
            // cmbCriterioPrioridad
            // 
            cmbCriterioPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCriterioPrioridad.FormattingEnabled = true;
            cmbCriterioPrioridad.Items.AddRange(new object[] { "Clase y Peso (Urgente primero)", "Mayor Peso primero", "Clase e ID ascendente", "Entregados" });
            cmbCriterioPrioridad.Margin = new Padding(0, 9, 10, 0);
            cmbCriterioPrioridad.Name = "cmbCriterioPrioridad";
            cmbCriterioPrioridad.Size = new Size(210, 23);
            cmbCriterioPrioridad.TabIndex = 1;
            cmbCriterioPrioridad.SelectedIndex = 0;
            cmbCriterioPrioridad.SelectedIndexChanged += cmbCriterioPrioridad_SelectedIndexChanged;

            // 
            // btnGenerarPrioridad
            // 
            btnGenerarPrioridad.BackColor = Color.FromArgb(29, 78, 216);
            btnGenerarPrioridad.Cursor = Cursors.Hand;
            btnGenerarPrioridad.FlatAppearance.BorderSize = 0;
            btnGenerarPrioridad.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnGenerarPrioridad.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnGenerarPrioridad.FlatStyle = FlatStyle.Flat;
            btnGenerarPrioridad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerarPrioridad.ForeColor = Color.White;
            btnGenerarPrioridad.Margin = new Padding(0, 4, 8, 0);
            btnGenerarPrioridad.Name = "btnGenerarPrioridad";
            btnGenerarPrioridad.Size = new Size(230, 34);
            btnGenerarPrioridad.TabIndex = 2;
            btnGenerarPrioridad.Text = "Ordenar con Cola de Prioridad";
            btnGenerarPrioridad.UseVisualStyleBackColor = false;
            btnGenerarPrioridad.Click += btnGenerarPrioridad_Click;

            // 
            // btnExportarPrioridadJson
            // 
            btnExportarPrioridadJson.BackColor = Color.FromArgb(5, 150, 105);
            btnExportarPrioridadJson.Cursor = Cursors.Hand;
            btnExportarPrioridadJson.FlatAppearance.BorderSize = 0;
            btnExportarPrioridadJson.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnExportarPrioridadJson.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnExportarPrioridadJson.FlatStyle = FlatStyle.Flat;
            btnExportarPrioridadJson.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportarPrioridadJson.ForeColor = Color.White;
            btnExportarPrioridadJson.Margin = new Padding(0, 4, 8, 0);
            btnExportarPrioridadJson.Name = "btnExportarPrioridadJson";
            btnExportarPrioridadJson.Size = new Size(150, 34);
            btnExportarPrioridadJson.TabIndex = 3;
            btnExportarPrioridadJson.Text = "Exportar JSON...";
            btnExportarPrioridadJson.UseVisualStyleBackColor = false;
            btnExportarPrioridadJson.Click += btnExportarPrioridadJson_Click;

            // 
            // btnExportarPrioridadCsv
            // 
            btnExportarPrioridadCsv.BackColor = Color.FromArgb(13, 148, 136);
            btnExportarPrioridadCsv.Cursor = Cursors.Hand;
            btnExportarPrioridadCsv.FlatAppearance.BorderSize = 0;
            btnExportarPrioridadCsv.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 100, 92);
            btnExportarPrioridadCsv.FlatAppearance.MouseOverBackColor = Color.FromArgb(10, 124, 114);
            btnExportarPrioridadCsv.FlatStyle = FlatStyle.Flat;
            btnExportarPrioridadCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportarPrioridadCsv.ForeColor = Color.White;
            btnExportarPrioridadCsv.Margin = new Padding(0, 4, 8, 0);
            btnExportarPrioridadCsv.Name = "btnExportarPrioridadCsv";
            btnExportarPrioridadCsv.Size = new Size(150, 34);
            btnExportarPrioridadCsv.TabIndex = 4;
            btnExportarPrioridadCsv.Text = "Exportar CSV...";
            btnExportarPrioridadCsv.UseVisualStyleBackColor = false;
            btnExportarPrioridadCsv.Click += btnExportarPrioridadCsv_Click;

            // 
            // lblInfoPrioridad
            // 
            lblInfoPrioridad.Dock = DockStyle.Top;
            lblInfoPrioridad.Font = new Font("Segoe UI", 9F);
            lblInfoPrioridad.ForeColor = Color.FromArgb(51, 65, 85);
            lblInfoPrioridad.Name = "lblInfoPrioridad";
            lblInfoPrioridad.Size = new Size(1180, 34);
            lblInfoPrioridad.TabIndex = 1;
            lblInfoPrioridad.Text = "Ordenamiento generado mediante Min-Heap manual. Esta vista admite únicamente exportación (JSON/CSV).";
            lblInfoPrioridad.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // dgvPrioridad
            // 
            dgvPrioridad.AllowUserToAddRows = false;
            dgvPrioridad.AllowUserToDeleteRows = false;
            dgvPrioridad.AllowUserToResizeRows = false;
            dgvPrioridad.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvPrioridad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrioridad.BackgroundColor = Color.White;
            dgvPrioridad.Dock = DockStyle.Fill;
            dgvPrioridad.BorderStyle = BorderStyle.None;
            dgvPrioridad.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPrioridad.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPrioridad.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgvPrioridad.ColumnHeadersHeight = 40;
            dgvPrioridad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPrioridad.Columns.AddRange(new DataGridViewColumn[] {
                colPriOrden,
                colPriId,
                colPriPeso,
                colPriClase,
                colPriEstado,
                colPriOrigen,
                colPriRuta});
            dgvPrioridad.DefaultCellStyle = dataGridViewCellStyle12;
            dgvPrioridad.EnableHeadersVisualStyles = false;
            dgvPrioridad.GridColor = Color.FromArgb(226, 232, 240);
            dgvPrioridad.MultiSelect = false;
            dgvPrioridad.Name = "dgvPrioridad";
            dgvPrioridad.ReadOnly = true;
            dgvPrioridad.RowHeadersVisible = false;
            dgvPrioridad.RowTemplate.Height = 32;
            dgvPrioridad.TabIndex = 2;
            dgvPrioridad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // colPriOrden
            // 
            colPriOrden.FillWeight = 12;
            colPriOrden.HeaderText = "# Prioridad";
            colPriOrden.Name = "Orden";

            // 
            // colPriId
            // 
            colPriId.FillWeight = 12;
            colPriId.HeaderText = "ID";
            colPriId.Name = "Id";

            // 
            // colPriPeso
            // 
            colPriPeso.FillWeight = 14;
            colPriPeso.HeaderText = "Peso (kg)";
            colPriPeso.Name = "PesoKg";

            // 
            // colPriClase
            // 
            colPriClase.FillWeight = 22;
            colPriClase.HeaderText = "Clase / Clave";
            colPriClase.Name = "ClaseClave";

            // 
            // colPriEstado
            // 
            colPriEstado.FillWeight = 18;
            colPriEstado.HeaderText = "Estado";
            colPriEstado.Name = "Estado";

            // 
            // colPriOrigen
            // 
            colPriOrigen.FillWeight = 24;
            colPriOrigen.HeaderText = "De dónde sale";
            colPriOrigen.Name = "Origen";

            // 
            // colPriRuta
            // 
            colPriRuta.FillWeight = 22;
            colPriRuta.HeaderText = "Hacia dónde va";
            colPriRuta.Name = "Ruta";

            // 
            // tabBenchmark
            // 
            tabBenchmark.BackColor = Color.FromArgb(243, 246, 250);
            tabBenchmark.Controls.Add(pnlToolbarBench);
            tabBenchmark.Location = new Point(4, 30);
            tabBenchmark.Name = "tabBenchmark";
            tabBenchmark.Padding = new Padding(12);
            tabBenchmark.Size = new Size(1224, 600);
            tabBenchmark.TabIndex = 4;
            tabBenchmark.Text = "6. Benchmark de Ordenamiento";

            // 
            // pnlToolbarBench
            // 
            pnlToolbarBench.AutoScroll = true;
            pnlToolbarBench.BackColor = Color.FromArgb(255, 255, 255);
            pnlToolbarBench.Controls.Add(lblCantidad);
            pnlToolbarBench.Controls.Add(btnEjecutarBenchmark);
            pnlToolbarBench.Controls.Add(btnCancelarBenchmark);
            pnlToolbarBench.Controls.Add(pbBenchmark);
            pnlToolbarBench.Controls.Add(lblEstadoBenchmark);
            pnlToolbarBench.Dock = DockStyle.Top;
            pnlToolbarBench.Location = new Point(0, 0);
            pnlToolbarBench.Name = "pnlToolbarBench";
            pnlToolbarBench.Padding = new Padding(8, 6, 8, 0);
            pnlToolbarBench.Size = new Size(1180, 52);
            pnlToolbarBench.TabIndex = 0;
            pnlToolbarBench.WrapContents = false;

            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.FromArgb(51, 65, 85);
            lblCantidad.Margin = new Padding(0, 13, 6, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "3 ordenamientos  ×  10k, 50k y 100k paquetes";

            // 
            // btnEjecutarBenchmark
            // 
            btnEjecutarBenchmark.BackColor = Color.FromArgb(29, 78, 216);
            btnEjecutarBenchmark.Cursor = Cursors.Hand;
            btnEjecutarBenchmark.FlatAppearance.BorderSize = 0;
            btnEjecutarBenchmark.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnEjecutarBenchmark.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnEjecutarBenchmark.FlatStyle = FlatStyle.Flat;
            btnEjecutarBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEjecutarBenchmark.ForeColor = Color.White;
            btnEjecutarBenchmark.Margin = new Padding(0, 4, 8, 0);
            btnEjecutarBenchmark.Name = "btnEjecutarBenchmark";
            btnEjecutarBenchmark.Size = new Size(170, 34);
            btnEjecutarBenchmark.TabIndex = 2;
            btnEjecutarBenchmark.Text = "Ejecutar Benchmark";
            btnEjecutarBenchmark.UseVisualStyleBackColor = false;
            btnEjecutarBenchmark.Click += btnEjecutarBenchmark_Click;

            // 
            // btnCancelarBenchmark
            // 
            btnCancelarBenchmark.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelarBenchmark.Cursor = Cursors.Hand;
            btnCancelarBenchmark.FlatAppearance.BorderSize = 0;
            btnCancelarBenchmark.FlatAppearance.MouseDownBackColor = Color.FromArgb(149, 25, 25);
            btnCancelarBenchmark.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 31, 31);
            btnCancelarBenchmark.FlatStyle = FlatStyle.Flat;
            btnCancelarBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelarBenchmark.ForeColor = Color.White;
            btnCancelarBenchmark.Margin = new Padding(0, 4, 8, 0);
            btnCancelarBenchmark.Name = "btnCancelarBenchmark";
            btnCancelarBenchmark.Size = new Size(100, 34);
            btnCancelarBenchmark.TabIndex = 3;
            btnCancelarBenchmark.Text = "Cancelar";
            btnCancelarBenchmark.UseVisualStyleBackColor = false;
            btnCancelarBenchmark.Enabled = false;
            btnCancelarBenchmark.Click += btnCancelarBenchmark_Click;

            // 
            // pbBenchmark
            // 
            pbBenchmark.Margin = new Padding(8, 10, 8, 0);
            pbBenchmark.Name = "pbBenchmark";
            pbBenchmark.Size = new Size(220, 24);
            pbBenchmark.TabIndex = 4;

            // 
            // lblEstadoBenchmark
            // 
            lblEstadoBenchmark.AutoSize = true;
            lblEstadoBenchmark.Font = new Font("Segoe UI", 9F);
            lblEstadoBenchmark.ForeColor = Color.FromArgb(30, 41, 59);
            lblEstadoBenchmark.Margin = new Padding(4, 13, 0, 0);
            lblEstadoBenchmark.Name = "lblEstadoBenchmark";
            lblEstadoBenchmark.TabIndex = 5;
            lblEstadoBenchmark.Text = "Listo";

            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle16.ForeColor = Color.White;
            dataGridViewCellStyle16.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle16.SelectionForeColor = Color.White;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle16.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle17.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle18.BackColor = Color.White;
            dataGridViewCellStyle18.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle18.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle18.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle18.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle18.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle19.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle19.ForeColor = Color.White;
            dataGridViewCellStyle19.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle19.SelectionForeColor = Color.White;
            dataGridViewCellStyle19.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle19.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle20.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle21.BackColor = Color.White;
            dataGridViewCellStyle21.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle21.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle21.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle21.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle21.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle21.Padding = new Padding(8, 0, 8, 0);

            // 
            // tabSeleccion
            // 
            tabSeleccion.BackColor = Color.FromArgb(243, 246, 250);
            tabSeleccion.Controls.Add(dgvSeleccion);
            tabSeleccion.Controls.Add(pnlPieSeleccion);
            tabSeleccion.Controls.Add(pnlBarraSeleccion);
            tabSeleccion.Location = new Point(4, 38);
            tabSeleccion.Name = "tabSeleccion";
            tabSeleccion.Padding = new Padding(12);
            tabSeleccion.Size = new Size(1232, 612);
            tabSeleccion.TabIndex = 5;
            tabSeleccion.Text = "2. Selección de envío";

            // 
            // pnlBarraSeleccion
            // 
            pnlBarraSeleccion.AutoScroll = true;
            pnlBarraSeleccion.BackColor = Color.White;
            pnlBarraSeleccion.Controls.Add(lblAyudaSeleccion);
            pnlBarraSeleccion.Controls.Add(btnSeleccionarTodos);
            pnlBarraSeleccion.Controls.Add(btnLimpiarSeleccion);
            pnlBarraSeleccion.Controls.Add(btnConfirmarSeleccion);
            pnlBarraSeleccion.Dock = DockStyle.Top;
            pnlBarraSeleccion.Location = new Point(12, 12);
            pnlBarraSeleccion.Name = "pnlBarraSeleccion";
            pnlBarraSeleccion.Padding = new Padding(8, 6, 8, 0);
            pnlBarraSeleccion.Size = new Size(1208, 52);
            pnlBarraSeleccion.TabIndex = 2;
            pnlBarraSeleccion.WrapContents = false;

            // 
            // lblAyudaSeleccion
            // 
            lblAyudaSeleccion.AutoSize = true;
            lblAyudaSeleccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAyudaSeleccion.ForeColor = Color.FromArgb(51, 65, 85);
            lblAyudaSeleccion.Margin = new Padding(0, 13, 12, 0);
            lblAyudaSeleccion.Name = "lblAyudaSeleccion";
            lblAyudaSeleccion.TabIndex = 0;
            lblAyudaSeleccion.Text = "Marque los paquetes que saldrán en este envío:";

            // 
            // btnSeleccionarTodos
            // 
            btnSeleccionarTodos.BackColor = Color.FromArgb(100, 116, 139);
            btnSeleccionarTodos.Cursor = Cursors.Hand;
            btnSeleccionarTodos.FlatAppearance.BorderSize = 0;
            btnSeleccionarTodos.FlatStyle = FlatStyle.Flat;
            btnSeleccionarTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSeleccionarTodos.ForeColor = Color.White;
            btnSeleccionarTodos.Margin = new Padding(0, 4, 8, 0);
            btnSeleccionarTodos.Name = "btnSeleccionarTodos";
            btnSeleccionarTodos.Size = new Size(140, 34);
            btnSeleccionarTodos.TabIndex = 1;
            btnSeleccionarTodos.Text = "Seleccionar todos";
            btnSeleccionarTodos.UseVisualStyleBackColor = false;
            btnSeleccionarTodos.Click += btnSeleccionarTodos_Click;

            // 
            // btnLimpiarSeleccion
            // 
            btnLimpiarSeleccion.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiarSeleccion.Cursor = Cursors.Hand;
            btnLimpiarSeleccion.FlatAppearance.BorderSize = 0;
            btnLimpiarSeleccion.FlatStyle = FlatStyle.Flat;
            btnLimpiarSeleccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarSeleccion.ForeColor = Color.White;
            btnLimpiarSeleccion.Margin = new Padding(0, 4, 8, 0);
            btnLimpiarSeleccion.Name = "btnLimpiarSeleccion";
            btnLimpiarSeleccion.Size = new Size(140, 34);
            btnLimpiarSeleccion.TabIndex = 2;
            btnLimpiarSeleccion.Text = "Limpiar selección";
            btnLimpiarSeleccion.UseVisualStyleBackColor = false;
            btnLimpiarSeleccion.Click += btnLimpiarSeleccion_Click;

            // 
            // btnConfirmarSeleccion
            // 
            btnConfirmarSeleccion.BackColor = Color.FromArgb(29, 78, 216);
            btnConfirmarSeleccion.Cursor = Cursors.Hand;
            btnConfirmarSeleccion.FlatAppearance.BorderSize = 0;
            btnConfirmarSeleccion.FlatStyle = FlatStyle.Flat;
            btnConfirmarSeleccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmarSeleccion.ForeColor = Color.White;
            btnConfirmarSeleccion.Margin = new Padding(0, 4, 8, 0);
            btnConfirmarSeleccion.Name = "btnConfirmarSeleccion";
            btnConfirmarSeleccion.Size = new Size(220, 34);
            btnConfirmarSeleccion.TabIndex = 3;
            btnConfirmarSeleccion.Text = "Confirmar selección de envío";
            btnConfirmarSeleccion.UseVisualStyleBackColor = false;
            btnConfirmarSeleccion.Click += btnConfirmarSeleccion_Click;

            // 
            // dgvSeleccion
            // 
            dgvSeleccion.AllowUserToAddRows = false;
            dgvSeleccion.AllowUserToDeleteRows = false;
            dgvSeleccion.AllowUserToResizeRows = false;
            dgvSeleccion.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle17;
            dgvSeleccion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSeleccion.BackgroundColor = Color.White;
            dgvSeleccion.BorderStyle = BorderStyle.None;
            dgvSeleccion.Dock = DockStyle.Fill;
            dgvSeleccion.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSeleccion.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSeleccion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            dgvSeleccion.ColumnHeadersHeight = 36;
            dgvSeleccion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSeleccion.Columns.AddRange(new DataGridViewColumn[] {
                colSelEnviar,
                colSelId,
                colSelPeso,
                colSelClase,
                colSelEstado,
                colSelOrigen,
                colSelRuta});
            dgvSeleccion.DefaultCellStyle = dataGridViewCellStyle18;
            dgvSeleccion.EnableHeadersVisualStyles = false;
            dgvSeleccion.GridColor = Color.FromArgb(226, 232, 240);
            dgvSeleccion.MultiSelect = false;
            dgvSeleccion.Name = "dgvSeleccion";
            dgvSeleccion.ReadOnly = false;
            dgvSeleccion.RowHeadersVisible = false;
            dgvSeleccion.RowTemplate.Height = 28;
            dgvSeleccion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSeleccion.TabIndex = 1;
            dgvSeleccion.CellValueChanged += dgvSeleccion_CellValueChanged;
            dgvSeleccion.CurrentCellDirtyStateChanged += dgvSeleccion_CurrentCellDirtyStateChanged;

            // 
            // colSelEnviar
            // 
            colSelEnviar.FillWeight = 35F;
            colSelEnviar.HeaderText = "Enviar";
            colSelEnviar.Name = "Sel";

            // 
            // colSelId
            // 
            colSelId.FillWeight = 45F;
            colSelId.HeaderText = "ID";
            colSelId.Name = "Id";
            colSelId.ReadOnly = true;

            // 
            // colSelPeso
            // 
            colSelPeso.FillWeight = 55F;
            colSelPeso.HeaderText = "Peso (kg)";
            colSelPeso.Name = "Peso";
            colSelPeso.ReadOnly = true;

            // 
            // colSelClase
            // 
            colSelClase.FillWeight = 70F;
            colSelClase.HeaderText = "Clase";
            colSelClase.Name = "Clase";
            colSelClase.ReadOnly = true;

            // 
            // colSelEstado
            // 
            colSelEstado.FillWeight = 70F;
            colSelEstado.HeaderText = "Estado";
            colSelEstado.Name = "Estado";
            colSelEstado.ReadOnly = true;

            // 
            // colSelOrigen
            // 
            colSelOrigen.FillWeight = 90F;
            colSelOrigen.HeaderText = "De dónde sale";
            colSelOrigen.Name = "Origen";
            colSelOrigen.ReadOnly = true;

            // 
            // colSelRuta
            // 
            colSelRuta.FillWeight = 100F;
            colSelRuta.HeaderText = "Hacia dónde va";
            colSelRuta.Name = "Ruta";
            colSelRuta.ReadOnly = true;

            // 
            // pnlPieSeleccion
            // 
            pnlPieSeleccion.BackColor = Color.White;
            pnlPieSeleccion.Controls.Add(lblResumenSeleccion);
            pnlPieSeleccion.Dock = DockStyle.Bottom;
            pnlPieSeleccion.Location = new Point(12, 566);
            pnlPieSeleccion.Name = "pnlPieSeleccion";
            pnlPieSeleccion.Size = new Size(1208, 34);
            pnlPieSeleccion.TabIndex = 1;

            // 
            // lblResumenSeleccion
            // 
            lblResumenSeleccion.Dock = DockStyle.Fill;
            lblResumenSeleccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumenSeleccion.ForeColor = Color.FromArgb(51, 65, 85);
            lblResumenSeleccion.Name = "lblResumenSeleccion";
            lblResumenSeleccion.Padding = new Padding(10, 0, 0, 0);
            lblResumenSeleccion.TabIndex = 0;
            lblResumenSeleccion.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlEspacioDespacho
            // 
            pnlEspacioDespacho.BackColor = Color.Transparent;
            pnlEspacioDespacho.Dock = DockStyle.Top;
            pnlEspacioDespacho.Name = "pnlEspacioDespacho";
            pnlEspacioDespacho.Size = new Size(456, 10);
            pnlEspacioDespacho.TabIndex = 5;

            // 
            // cardDespacho
            // 
            cardDespacho.BackColor = Color.White;
            cardDespacho.BorderStyle = BorderStyle.FixedSingle;
            cardDespacho.Controls.Add(chkSoloUrgentes);
            cardDespacho.Controls.Add(txtDetalleRuta);
            cardDespacho.Controls.Add(dgvRutasDespacho);
            cardDespacho.Controls.Add(btnEntregarTodas);
            cardDespacho.Controls.Add(btnEntregarRuta);
            cardDespacho.Controls.Add(btnDespacharRutas);
            cardDespacho.Controls.Add(lblResumenDespacho);
            cardDespacho.Controls.Add(lblTituloDespacho);
            cardDespacho.Dock = DockStyle.Top;
            cardDespacho.Name = "cardDespacho";
            cardDespacho.Size = new Size(456, 500);
            cardDespacho.TabIndex = 6;

            // 
            // lblTituloDespacho
            // 
            lblTituloDespacho.AutoSize = true;
            lblTituloDespacho.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloDespacho.ForeColor = Color.FromArgb(30, 41, 59);
            lblTituloDespacho.Location = new Point(14, 8);
            lblTituloDespacho.Name = "lblTituloDespacho";
            lblTituloDespacho.TabIndex = 0;
            lblTituloDespacho.Text = "Despacho de rutas (envío de paquetes)";

            // 
            // lblResumenDespacho
            // 
            lblResumenDespacho.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResumenDespacho.Font = new Font("Segoe UI", 8.75F);
            lblResumenDespacho.ForeColor = Color.FromArgb(71, 85, 105);
            lblResumenDespacho.Location = new Point(14, 34);
            lblResumenDespacho.Name = "lblResumenDespacho";
            lblResumenDespacho.Size = new Size(426, 34);
            lblResumenDespacho.TabIndex = 1;

            // 
            // btnDespacharRutas
            // 
            btnDespacharRutas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDespacharRutas.BackColor = Color.FromArgb(29, 78, 216);
            btnDespacharRutas.Cursor = Cursors.Hand;
            btnDespacharRutas.FlatAppearance.BorderSize = 0;
            btnDespacharRutas.FlatStyle = FlatStyle.Flat;
            btnDespacharRutas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDespacharRutas.ForeColor = Color.White;
            btnDespacharRutas.Location = new Point(14, 72);
            btnDespacharRutas.Margin = new Padding(0, 4, 8, 0);
            btnDespacharRutas.Name = "btnDespacharRutas";
            btnDespacharRutas.Size = new Size(426, 34);
            btnDespacharRutas.TabIndex = 2;
            btnDespacharRutas.Text = "Despachar rutas  (En carga → En ruta)";
            btnDespacharRutas.UseVisualStyleBackColor = false;
            btnDespacharRutas.Click += btnDespacharRutas_Click;

            // 
            // btnEntregarRuta
            // 
            btnEntregarRuta.BackColor = Color.FromArgb(217, 119, 6);
            btnEntregarRuta.Cursor = Cursors.Hand;
            btnEntregarRuta.FlatAppearance.BorderSize = 0;
            btnEntregarRuta.FlatStyle = FlatStyle.Flat;
            btnEntregarRuta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEntregarRuta.ForeColor = Color.White;
            btnEntregarRuta.Location = new Point(14, 112);
            btnEntregarRuta.Margin = new Padding(0, 4, 8, 0);
            btnEntregarRuta.Name = "btnEntregarRuta";
            btnEntregarRuta.Size = new Size(208, 34);
            btnEntregarRuta.TabIndex = 3;
            btnEntregarRuta.Text = "Entregar ruta seleccionada";
            btnEntregarRuta.UseVisualStyleBackColor = false;
            btnEntregarRuta.Click += btnEntregarRuta_Click;

            // 
            // btnEntregarTodas
            // 
            btnEntregarTodas.BackColor = Color.FromArgb(5, 150, 105);
            btnEntregarTodas.Cursor = Cursors.Hand;
            btnEntregarTodas.FlatAppearance.BorderSize = 0;
            btnEntregarTodas.FlatStyle = FlatStyle.Flat;
            btnEntregarTodas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEntregarTodas.ForeColor = Color.White;
            btnEntregarTodas.Location = new Point(232, 112);
            btnEntregarTodas.Margin = new Padding(0, 4, 8, 0);
            btnEntregarTodas.Name = "btnEntregarTodas";
            btnEntregarTodas.Size = new Size(208, 34);
            btnEntregarTodas.TabIndex = 4;
            btnEntregarTodas.Text = "Entregar todas";
            btnEntregarTodas.UseVisualStyleBackColor = false;
            btnEntregarTodas.Click += btnEntregarTodas_Click;

            // 
            // chkSoloUrgentes
            // 
            chkSoloUrgentes.AutoSize = true;
            chkSoloUrgentes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkSoloUrgentes.ForeColor = Color.FromArgb(185, 28, 28);
            chkSoloUrgentes.Location = new Point(14, 154);
            chkSoloUrgentes.Name = "chkSoloUrgentes";
            chkSoloUrgentes.TabIndex = 5;
            chkSoloUrgentes.Text = "Mostrar solo rutas con urgentes";
            chkSoloUrgentes.UseVisualStyleBackColor = true;
            chkSoloUrgentes.CheckedChanged += chkSoloUrgentes_CheckedChanged;

            // 
            // txtDetalleRuta
            // 
            txtDetalleRuta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDetalleRuta.BackColor = Color.FromArgb(248, 250, 252);
            txtDetalleRuta.Font = new Font("Segoe UI", 8.75F);
            txtDetalleRuta.Location = new Point(14, 386);
            txtDetalleRuta.Multiline = true;
            txtDetalleRuta.Name = "txtDetalleRuta";
            txtDetalleRuta.PlaceholderText = "Seleccione una ruta para ver sus paquetes.";
            txtDetalleRuta.ReadOnly = true;
            txtDetalleRuta.ScrollBars = ScrollBars.Vertical;
            txtDetalleRuta.Size = new Size(426, 100);
            txtDetalleRuta.TabIndex = 7;

            // 
            // dgvRutasDespacho
            // 
            dgvRutasDespacho.AllowUserToAddRows = false;
            dgvRutasDespacho.AllowUserToDeleteRows = false;
            dgvRutasDespacho.AllowUserToResizeRows = false;
            dgvRutasDespacho.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRutasDespacho.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle20;
            dgvRutasDespacho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRutasDespacho.BackgroundColor = Color.White;
            dgvRutasDespacho.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRutasDespacho.BorderStyle = BorderStyle.FixedSingle;
            dgvRutasDespacho.Location = new Point(14, 182);
            dgvRutasDespacho.Size = new Size(426, 196);
            dgvRutasDespacho.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRutasDespacho.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRutasDespacho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            dgvRutasDespacho.ColumnHeadersHeight = 36;
            dgvRutasDespacho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRutasDespacho.Columns.AddRange(new DataGridViewColumn[] {
                colRutaNum,
                colRutaDestino,
                colRutaOrigen,
                colRutaPaquetes,
                colRutaKm,
                colRutaCamino});
            dgvRutasDespacho.DefaultCellStyle = dataGridViewCellStyle21;
            dgvRutasDespacho.EnableHeadersVisualStyles = false;
            dgvRutasDespacho.GridColor = Color.FromArgb(226, 232, 240);
            dgvRutasDespacho.MultiSelect = false;
            dgvRutasDespacho.Name = "dgvRutasDespacho";
            dgvRutasDespacho.ReadOnly = true;
            dgvRutasDespacho.RowHeadersVisible = false;
            dgvRutasDespacho.RowTemplate.Height = 28;
            dgvRutasDespacho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRutasDespacho.TabIndex = 6;
            dgvRutasDespacho.SelectionChanged += dgvRutasDespacho_SelectionChanged;

            // 
            // colRutaNum
            // 
            colRutaNum.FillWeight = 36F;
            colRutaNum.HeaderText = "Ruta";
            colRutaNum.Name = "RutaNum";
            colRutaNum.ReadOnly = true;

            // 
            // colRutaDestino
            // 
            colRutaDestino.FillWeight = 60F;
            colRutaDestino.HeaderText = "Última parada";
            colRutaDestino.Name = "RutaDestino";
            colRutaDestino.ReadOnly = true;

            // 
            // colRutaOrigen
            // 
            colRutaOrigen.FillWeight = 60F;
            colRutaOrigen.HeaderText = "Origen";
            colRutaOrigen.Name = "RutaOrigen";
            colRutaOrigen.ReadOnly = true;

            // 
            // colRutaPaquetes
            // 
            colRutaPaquetes.FillWeight = 110F;
            colRutaPaquetes.HeaderText = "Paquetes";
            colRutaPaquetes.Name = "RutaPaquetes";
            colRutaPaquetes.ReadOnly = true;
            colRutaPaquetes.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // 
            // colRutaKm
            // 
            colRutaKm.FillWeight = 42F;
            colRutaKm.HeaderText = "Km";
            colRutaKm.Name = "RutaKm";
            colRutaKm.ReadOnly = true;

            // 
            // colRutaCamino
            // 
            colRutaCamino.FillWeight = 80F;
            colRutaCamino.HeaderText = "Camino";
            colRutaCamino.Name = "RutaCamino";
            colRutaCamino.ReadOnly = true;
            colRutaCamino.Visible = false;

            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1240, 760);
            Controls.Add(tabPrincipal);
            Controls.Add(pnlEncabezado);
            Controls.Add(statusStrip);
            Controls.Add(menuPrincipal);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuPrincipal;
            MinimumSize = new Size(1020, 640);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paquetería Horizonte S.A. de C.V. | Gestión Logística y Ruteo de Envíos";

            ((System.ComponentModel.ISupportInitialize)dgvPaquetes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSeleccion).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRutasDespacho).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitGrafo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAristaPeso).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCamiones).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitGraficas).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartSimulacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSimulacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrioridad).EndInit();
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            tabPrincipal.ResumeLayout(false);
            tabPrincipal.PerformLayout();
            tabPaquetes.ResumeLayout(false);
            tabSeleccion.ResumeLayout(false);
            pnlBarraSeleccion.ResumeLayout(false);
            pnlBarraSeleccion.PerformLayout();
            pnlPieSeleccion.ResumeLayout(false);
            cardDespacho.ResumeLayout(false);
            cardDespacho.PerformLayout();
            tabPaquetes.PerformLayout();
            pnlToolbarPaquetes.ResumeLayout(false);
            pnlToolbarPaquetes.PerformLayout();
            tabGrafo.ResumeLayout(false);
            tabGrafo.PerformLayout();
            splitGrafo.Panel1.ResumeLayout(false);
            splitGrafo.Panel2.ResumeLayout(false);
            splitGrafo.ResumeLayout(false);
            splitMapa.Panel1.ResumeLayout(false);
            splitMapa.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMapa).EndInit();
            splitMapa.ResumeLayout(false);
            pnlFiltroGrafo.ResumeLayout(false);
            pnlFiltroGrafo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaquetesGrafo).EndInit();
            splitGrafo.PerformLayout();
            pnlDerecho.ResumeLayout(false);
            pnlDerecho.PerformLayout();
            cardAristas.ResumeLayout(false);
            cardAristas.PerformLayout();
            cardDijkstra.ResumeLayout(false);
            cardDijkstra.PerformLayout();
            cardCamiones.ResumeLayout(false);
            cardCamiones.PerformLayout();
            pnlControlCamion.ResumeLayout(false);
            pnlControlCamion.PerformLayout();
            tabGraficas.ResumeLayout(false);
            tabGraficas.PerformLayout();
            pnlToolbarGraficas.ResumeLayout(false);
            pnlToolbarGraficas.PerformLayout();
            splitGraficas.Panel1.ResumeLayout(false);
            splitGraficas.Panel2.ResumeLayout(false);
            splitGraficas.ResumeLayout(false);
            splitGraficas.PerformLayout();
            tabPrioridad.ResumeLayout(false);
            tabPrioridad.PerformLayout();
            pnlToolbarPrioridad.ResumeLayout(false);
            pnlToolbarPrioridad.PerformLayout();
            tabBenchmark.ResumeLayout(false);
            tabBenchmark.PerformLayout();
            pnlToolbarBench.ResumeLayout(false);
            pnlToolbarBench.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuArchivo;
        private ToolStripMenuItem mnuImportarExportar;
        private ToolStripSeparator sepArchivo;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuModulos;
        private ToolStripMenuItem mnuModPaquetes;
        private ToolStripMenuItem mnuModGrafo;
        private ToolStripMenuItem mnuModGraficas;
        private ToolStripMenuItem mnuModPrioridad;
        private ToolStripMenuItem mnuModBenchmark;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatusGeneral;
        private Panel pnlEncabezado;
        private Panel pnlAcento;
        private Label lblTituloApp;
        private Label lblSubtituloApp;
        private TabControl tabPrincipal;
        private TabPage tabPaquetes;
        private FlowLayoutPanel pnlToolbarPaquetes;
        private Label lblBuscarId;
        private TextBox txtBuscarId;
        private Button btnBuscarId;
        private Button btnMostrarTodos;
        private Button btnAgregarPaquete;
        private Button btnEditarPaquete;
        private Button btnEliminarPaquete;
        private Button btnAbrirImportExport;
        private DataGridView dgvPaquetes;
        private DataGridViewTextBoxColumn colPaqId;
        private DataGridViewTextBoxColumn colPaqPeso;
        private DataGridViewTextBoxColumn colPaqClase;
        private DataGridViewTextBoxColumn colPaqEstado;
        private DataGridViewTextBoxColumn colPaqOrigen;
        private DataGridViewTextBoxColumn colPaqRuta;
        private DataGridViewTextBoxColumn colPaqValidacion;
        private TabPage tabGrafo;
        private SplitContainer splitGrafo;
        private PanelMapaGrafo panelMapa;
        private SplitContainer splitMapa;
        private Panel pnlFiltroGrafo;
        private Label lblPaquetesGrafo;
        private ComboBox cmbFiltroRuta;
        private DataGridView dgvPaquetesGrafo;
        private DataGridViewTextBoxColumn colGrafoRuta;
        private DataGridViewTextBoxColumn colGrafoTurno;
        private DataGridViewTextBoxColumn colGrafoId;
        private DataGridViewTextBoxColumn colGrafoClase;
        private DataGridViewTextBoxColumn colGrafoEstado;
        private DataGridViewTextBoxColumn colGrafoOrigen;
        private DataGridViewTextBoxColumn colGrafoDestino;
        private Panel pnlDerecho;
        private Panel cardAristas;
        private Label lblCardAristas;
        private Panel pnlEspacio1;
        private Label lblAristaOrigen;
        private ComboBox cmbAristaOrigen;
        private Label lblAristaDestino;
        private ComboBox cmbAristaDestino;
        private Label lblAristaPeso;
        private NumericUpDown numAristaPeso;
        private Button btnAltaArista;
        private Button btnBajaArista;
        private Button btnNuevaUbicacion;
        private Label lblNotaSimple;
        private Panel cardDijkstra;
        private Label lblCardDijkstra;
        private Panel pnlEspacio2;
        private Label lblDijkstraOrigen;
        private ComboBox cmbDijkstraOrigen;
        private Label lblDijkstraDestino;
        private ComboBox cmbDijkstraDestino;
        private Button btnCalcularDijkstra;
        private Button btnLimpiarDijkstra;
        private Label lblResultadoDijkstra;
        private Panel cardCamiones;
        private Label lblCardCamiones;
        private FlowLayoutPanel pnlControlCamion;
        private ComboBox cmbEstadoCamion;
        private ComboBox cmbUbicacionCamion;
        private Button btnActualizarCamion;
        private DataGridView dgvCamiones;
        private DataGridViewTextBoxColumn colCamId;
        private DataGridViewTextBoxColumn colCamPlaca;
        private DataGridViewTextBoxColumn colCamModelo;
        private DataGridViewTextBoxColumn colCamCapacidad;
        private DataGridViewTextBoxColumn colCamEstado;
        private DataGridViewTextBoxColumn colCamUbicacion;
        private TabPage tabGraficas;
        private FlowLayoutPanel pnlToolbarGraficas;
        private Button btnSimularEntrega;
        private Label lblTipoGrafica;
        private ComboBox cmbTipoGraficaSim;
        private Button btnExportarGraficaPng;
        private Label lblResumenSimulacion;
        private SplitContainer splitGraficas;
        private Chart chartSimulacion;
        private ChartArea chartAreaSimulacion;
        private Legend legendSimulacion;
        private Title titleSimulacion;
        private DataGridView dgvSimulacion;
        private DataGridViewTextBoxColumn colSimPaso;
        private DataGridViewTextBoxColumn colSimPilaPaq;
        private DataGridViewTextBoxColumn colSimPilaAcum;
        private DataGridViewTextBoxColumn colSimColaPaq;
        private DataGridViewTextBoxColumn colSimColaAcum;
        private TabPage tabPrioridad;
        private FlowLayoutPanel pnlToolbarPrioridad;
        private Label lblCriterio;
        private ComboBox cmbCriterioPrioridad;
        private Button btnGenerarPrioridad;
        private Button btnExportarPrioridadJson;
        private Button btnExportarPrioridadCsv;
        private Label lblInfoPrioridad;
        private DataGridView dgvPrioridad;
        private DataGridViewTextBoxColumn colPriOrden;
        private DataGridViewTextBoxColumn colPriId;
        private DataGridViewTextBoxColumn colPriPeso;
        private DataGridViewTextBoxColumn colPriClase;
        private DataGridViewTextBoxColumn colPriEstado;
        private DataGridViewTextBoxColumn colPriOrigen;
        private DataGridViewTextBoxColumn colPriRuta;
        private TabPage tabBenchmark;
        private FlowLayoutPanel pnlToolbarBench;
        private Label lblCantidad;
        private Button btnEjecutarBenchmark;
        private Button btnCancelarBenchmark;
        private ProgressBar pbBenchmark;
        private Label lblEstadoBenchmark;
        private ToolStripMenuItem mnuModSeleccion;
        private TabPage tabSeleccion;
        private FlowLayoutPanel pnlBarraSeleccion;
        private Label lblAyudaSeleccion;
        private Button btnSeleccionarTodos;
        private Button btnLimpiarSeleccion;
        private Button btnConfirmarSeleccion;
        private DataGridView dgvSeleccion;
        private DataGridViewCheckBoxColumn colSelEnviar;
        private DataGridViewTextBoxColumn colSelId;
        private DataGridViewTextBoxColumn colSelPeso;
        private DataGridViewTextBoxColumn colSelClase;
        private DataGridViewTextBoxColumn colSelEstado;
        private DataGridViewTextBoxColumn colSelOrigen;
        private DataGridViewTextBoxColumn colSelRuta;
        private Panel pnlPieSeleccion;
        private Label lblResumenSeleccion;
        private Panel pnlEspacioDespacho;
        private Panel cardDespacho;
        private Label lblTituloDespacho;
        private Label lblResumenDespacho;
        private Button btnDespacharRutas;
        private Button btnEntregarRuta;
        private Button btnEntregarTodas;
        private CheckBox chkSoloUrgentes;
        private TextBox txtDetalleRuta;
        private DataGridView dgvRutasDespacho;
        private DataGridViewTextBoxColumn colRutaNum;
        private DataGridViewTextBoxColumn colRutaDestino;
        private DataGridViewTextBoxColumn colRutaOrigen;
        private DataGridViewTextBoxColumn colRutaPaquetes;
        private DataGridViewTextBoxColumn colRutaKm;
        private DataGridViewTextBoxColumn colRutaCamino;
    }
}
