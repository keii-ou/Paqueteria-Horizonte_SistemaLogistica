namespace SistemaGestionLogistica.Forms
{
    partial class FormImportarExportar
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
            pnlEncabezado = new Panel();
            pnlAcento = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblNombre = new Label();
            txtNombreCargamento = new TextBox();
            tlpAcciones = new TableLayoutPanel();
            btnExportarJson = new Button();
            btnImportarJson = new Button();
            lblResumen = new Label();
            txtDetalleLog = new TextBox();
            btnCerrar = new Button();

            pnlEncabezado.SuspendLayout();
            tlpAcciones.SuspendLayout();
            SuspendLayout();

            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(15, 23, 42);
            pnlEncabezado.Controls.Add(pnlAcento);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(640, 68);
            pnlEncabezado.TabIndex = 0;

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
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitulo.Location = new Point(22, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Exportar e Importar Cargamentos Completos (JSON)";

            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitulo.Location = new Point(24, 40);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Los paquetes con ID duplicado se omiten y los errores se informan abajo.";

            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(51, 65, 85);
            lblNombre.Location = new Point(24, 86);
            lblNombre.Name = "lblNombre";
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del cargamento a exportar:";

            // 
            // txtNombreCargamento
            // 
            txtNombreCargamento.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombreCargamento.BorderStyle = BorderStyle.FixedSingle;
            txtNombreCargamento.Font = new Font("Segoe UI", 10F);
            txtNombreCargamento.Location = new Point(24, 110);
            txtNombreCargamento.Name = "txtNombreCargamento";
            txtNombreCargamento.Size = new Size(592, 25);
            txtNombreCargamento.TabIndex = 1;
            txtNombreCargamento.Text = "Cargamento Diario Ciudad";

            // 
            // tlpAcciones
            // 
            tlpAcciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpAcciones.ColumnCount = 2;
            tlpAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpAcciones.Controls.Add(btnExportarJson, 0, 0);
            tlpAcciones.Controls.Add(btnImportarJson, 1, 0);
            tlpAcciones.Location = new Point(24, 152);
            tlpAcciones.Name = "tlpAcciones";
            tlpAcciones.RowCount = 1;
            tlpAcciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAcciones.Size = new Size(592, 46);
            tlpAcciones.TabIndex = 2;

            // 
            // btnExportarJson
            // 
            btnExportarJson.BackColor = Color.FromArgb(29, 78, 216);
            btnExportarJson.Cursor = Cursors.Hand;
            btnExportarJson.FlatAppearance.BorderSize = 0;
            btnExportarJson.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnExportarJson.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnExportarJson.FlatStyle = FlatStyle.Flat;
            btnExportarJson.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportarJson.ForeColor = Color.White;
            btnExportarJson.Margin = new Padding(0, 0, 6, 0);
            btnExportarJson.Name = "btnExportarJson";
            btnExportarJson.Size = new Size(290, 46);
            btnExportarJson.TabIndex = 0;
            btnExportarJson.Text = "Exportar Cargamento (JSON)...";
            btnExportarJson.UseVisualStyleBackColor = false;
            btnExportarJson.Dock = DockStyle.Fill;
            btnExportarJson.Click += btnExportarJson_Click;

            // 
            // btnImportarJson
            // 
            btnImportarJson.BackColor = Color.FromArgb(5, 150, 105);
            btnImportarJson.Cursor = Cursors.Hand;
            btnImportarJson.FlatAppearance.BorderSize = 0;
            btnImportarJson.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnImportarJson.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnImportarJson.FlatStyle = FlatStyle.Flat;
            btnImportarJson.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImportarJson.ForeColor = Color.White;
            btnImportarJson.Margin = new Padding(6, 0, 0, 0);
            btnImportarJson.Name = "btnImportarJson";
            btnImportarJson.Size = new Size(290, 46);
            btnImportarJson.TabIndex = 1;
            btnImportarJson.Text = "Importar Cargamento (JSON)...";
            btnImportarJson.UseVisualStyleBackColor = false;
            btnImportarJson.Dock = DockStyle.Fill;
            btnImportarJson.Click += btnImportarJson_Click;

            // 
            // lblResumen
            // 
            lblResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResumen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(30, 41, 59);
            lblResumen.Location = new Point(24, 214);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(592, 24);
            lblResumen.TabIndex = 3;
            lblResumen.Text = "Estado: Listo para exportar o importar.";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // txtDetalleLog
            // 
            txtDetalleLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDetalleLog.BackColor = Color.FromArgb(243, 246, 250);
            txtDetalleLog.BorderStyle = BorderStyle.FixedSingle;
            txtDetalleLog.Font = new Font("Consolas", 9.5F);
            txtDetalleLog.Location = new Point(24, 244);
            txtDetalleLog.Multiline = true;
            txtDetalleLog.Name = "txtDetalleLog";
            txtDetalleLog.ReadOnly = true;
            txtDetalleLog.ScrollBars = ScrollBars.Vertical;
            txtDetalleLog.Size = new Size(592, 190);
            txtDetalleLog.TabIndex = 4;

            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(51, 65, 85);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 44, 57);
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 54, 71);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(506, 446);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 36);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Click += btnCerrar_Click;

            // 
            // FormImportarExportar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCerrar;
            ClientSize = new Size(640, 492);
            Controls.Add(btnCerrar);
            Controls.Add(txtDetalleLog);
            Controls.Add(lblResumen);
            Controls.Add(tlpAcciones);
            Controls.Add(txtNombreCargamento);
            Controls.Add(lblNombre);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(580, 470);
            Name = "FormImportarExportar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Importar / Exportar Cargamentos JSON";

            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            tlpAcciones.ResumeLayout(false);
            tlpAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Panel pnlAcento;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblNombre;
        private TextBox txtNombreCargamento;
        private TableLayoutPanel tlpAcciones;
        private Button btnExportarJson;
        private Button btnImportarJson;
        private Label lblResumen;
        private TextBox txtDetalleLog;
        private Button btnCerrar;
    }
}
