namespace SistemaGestionLogistica.Forms
{
    partial class FormNuevaUbicacion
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
            pnlEncabezado = new Panel();
            pnlAcento = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            cardDatos = new Panel();
            lblCardDatos = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblX = new Label();
            numPosX = new NumericUpDown();
            lblY = new Label();
            numPosY = new NumericUpDown();
            cardConexiones = new Panel();
            lblCardConexiones = new Label();
            lblConex = new Label();
            dgvConexiones = new DataGridView();
            colConectar = new DataGridViewCheckBoxColumn();
            colIdNodo = new DataGridViewTextBoxColumn();
            colNombreNodo = new DataGridViewTextBoxColumn();
            colPesoKm = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            btnCancelar = new Button();

            ((System.ComponentModel.ISupportInitialize)numPosX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPosY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvConexiones).BeginInit();
            pnlEncabezado.SuspendLayout();
            cardDatos.SuspendLayout();
            cardConexiones.SuspendLayout();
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
            pnlEncabezado.Size = new Size(600, 66);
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
            lblTitulo.Text = "Nueva Ubicación en el Mapa";

            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitulo.Location = new Point(24, 38);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Define el nodo, su posición y las conexiones con nodos existentes.";

            // 
            // cardDatos
            // 
            cardDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardDatos.BackColor = Color.White;
            cardDatos.BorderStyle = BorderStyle.FixedSingle;
            cardDatos.Controls.Add(lblId);
            cardDatos.Controls.Add(txtId);
            cardDatos.Controls.Add(lblNombre);
            cardDatos.Controls.Add(txtNombre);
            cardDatos.Controls.Add(lblTipo);
            cardDatos.Controls.Add(cmbTipo);
            cardDatos.Controls.Add(lblX);
            cardDatos.Controls.Add(numPosX);
            cardDatos.Controls.Add(lblY);
            cardDatos.Controls.Add(numPosY);
            cardDatos.Controls.Add(lblCardDatos);
            cardDatos.Location = new Point(20, 80);
            cardDatos.Name = "cardDatos";
            cardDatos.Size = new Size(560, 168);
            cardDatos.TabIndex = 0;

            // 
            // lblCardDatos
            // 
            lblCardDatos.AutoSize = true;
            lblCardDatos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardDatos.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardDatos.Location = new Point(14, 8);
            lblCardDatos.Name = "lblCardDatos";
            lblCardDatos.TabIndex = 0;
            lblCardDatos.Text = "Datos del nodo";

            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F);
            lblId.ForeColor = Color.FromArgb(30, 41, 59);
            lblId.Location = new Point(16, 40);
            lblId.Name = "lblId";
            lblId.TabIndex = 0;
            lblId.Text = "ID del Nodo (ej. UBI-08):";

            // 
            // txtId
            // 
            txtId.Location = new Point(16, 62);
            txtId.Name = "txtId";
            txtId.Size = new Size(170, 23);
            txtId.TabIndex = 1;

            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.FromArgb(30, 41, 59);
            lblNombre.Location = new Point(202, 40);
            lblNombre.Name = "lblNombre";
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre de la Ubicación:";

            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(202, 62);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(342, 23);
            txtNombre.TabIndex = 3;

            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9F);
            lblTipo.ForeColor = Color.FromArgb(30, 41, 59);
            lblTipo.Location = new Point(16, 100);
            lblTipo.Name = "lblTipo";
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo de Punto:";

            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 9F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(16, 122);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(170, 23);
            cmbTipo.TabIndex = 5;

            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Font = new Font("Segoe UI", 9F);
            lblX.ForeColor = Color.FromArgb(30, 41, 59);
            lblX.Location = new Point(202, 100);
            lblX.Name = "lblX";
            lblX.TabIndex = 6;
            lblX.Text = "Posición X (30-850):";

            // 
            // numPosX
            // 
            numPosX.Location = new Point(202, 122);
            numPosX.Maximum = new decimal(new int[] { 850, 0, 0, 0 });
            numPosX.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numPosX.Name = "numPosX";
            numPosX.Size = new Size(160, 23);
            numPosX.TabIndex = 7;
            numPosX.Value = new decimal(new int[] { 470, 0, 0, 0 });

            // 
            // lblY
            // 
            lblY.AutoSize = true;
            lblY.Font = new Font("Segoe UI", 9F);
            lblY.ForeColor = Color.FromArgb(30, 41, 59);
            lblY.Location = new Point(378, 100);
            lblY.Name = "lblY";
            lblY.TabIndex = 8;
            lblY.Text = "Posición Y (30-470):";

            // 
            // numPosY
            // 
            numPosY.Location = new Point(378, 122);
            numPosY.Maximum = new decimal(new int[] { 470, 0, 0, 0 });
            numPosY.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numPosY.Name = "numPosY";
            numPosY.Size = new Size(166, 23);
            numPosY.TabIndex = 9;
            numPosY.Value = new decimal(new int[] { 210, 0, 0, 0 });

            // 
            // cardConexiones
            // 
            cardConexiones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardConexiones.BackColor = Color.White;
            cardConexiones.BorderStyle = BorderStyle.FixedSingle;
            cardConexiones.Controls.Add(lblConex);
            cardConexiones.Controls.Add(dgvConexiones);
            cardConexiones.Controls.Add(lblCardConexiones);
            cardConexiones.Location = new Point(20, 258);
            cardConexiones.Name = "cardConexiones";
            cardConexiones.Size = new Size(560, 240);
            cardConexiones.TabIndex = 1;

            // 
            // lblCardConexiones
            // 
            lblCardConexiones.AutoSize = true;
            lblCardConexiones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardConexiones.ForeColor = Color.FromArgb(30, 41, 59);
            lblCardConexiones.Location = new Point(14, 8);
            lblCardConexiones.Name = "lblCardConexiones";
            lblCardConexiones.TabIndex = 0;
            lblCardConexiones.Text = "Conexiones con nodos existentes";

            // 
            // lblConex
            // 
            lblConex.AutoSize = true;
            lblConex.Font = new Font("Segoe UI", 9F);
            lblConex.ForeColor = Color.FromArgb(30, 41, 59);
            lblConex.Location = new Point(16, 36);
            lblConex.Name = "lblConex";
            lblConex.TabIndex = 0;
            lblConex.Text = "Seleccione los nodos existentes a conectar y su peso/distancia (km):";

            // 
            // dgvConexiones
            // 
            dgvConexiones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvConexiones.AllowUserToAddRows = false;
            dgvConexiones.AllowUserToDeleteRows = false;
            dgvConexiones.AllowUserToResizeRows = false;
            dgvConexiones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvConexiones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConexiones.BackgroundColor = Color.White;
            dgvConexiones.BorderStyle = BorderStyle.None;
            dgvConexiones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvConexiones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvConexiones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvConexiones.ColumnHeadersHeight = 40;
            dgvConexiones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvConexiones.Columns.AddRange(new DataGridViewColumn[] {
                colConectar,
                colIdNodo,
                colNombreNodo,
                colPesoKm});
            dgvConexiones.DefaultCellStyle = dataGridViewCellStyle3;
            dgvConexiones.EnableHeadersVisualStyles = false;
            dgvConexiones.GridColor = Color.FromArgb(226, 232, 240);
            dgvConexiones.MultiSelect = false;
            dgvConexiones.Name = "dgvConexiones";
            dgvConexiones.ReadOnly = false;
            dgvConexiones.RowHeadersVisible = false;
            dgvConexiones.RowTemplate.Height = 32;
            dgvConexiones.TabIndex = 1;
            dgvConexiones.Location = new Point(14, 62);
            dgvConexiones.Size = new Size(530, 164);

            // 
            // colConectar
            // 
            colConectar.FillWeight = 22;
            colConectar.HeaderText = "Conectar";
            colConectar.Name = "Conectar";

            // 
            // colIdNodo
            // 
            colIdNodo.FillWeight = 22;
            colIdNodo.HeaderText = "ID";
            colIdNodo.Name = "IdNodo";
            colIdNodo.ReadOnly = true;

            // 
            // colNombreNodo
            // 
            colNombreNodo.FillWeight = 38;
            colNombreNodo.HeaderText = "Nombre";
            colNombreNodo.Name = "NombreNodo";
            colNombreNodo.ReadOnly = true;

            // 
            // colPesoKm
            // 
            colPesoKm.FillWeight = 28;
            colPesoKm.HeaderText = "Peso / Distancia (km)";
            colPesoKm.Name = "PesoKm";

            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(5, 150, 105);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(3, 102, 71);
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 126, 88);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(350, 512);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 36);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Agregar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardar.Click += btnGuardar_Click;

            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(51, 65, 85);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(34, 44, 57);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 54, 71);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(470, 512);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelar.DialogResult = DialogResult.Cancel;

            // 
            // FormNuevaUbicacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            CancelButton = btnCancelar;
            ClientSize = new Size(600, 562);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cardConexiones);
            Controls.Add(cardDatos);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(560, 520);
            Name = "FormNuevaUbicacion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nueva Ubicación en el Mapa";

            ((System.ComponentModel.ISupportInitialize)numPosX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPosY).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvConexiones).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            cardDatos.ResumeLayout(false);
            cardDatos.PerformLayout();
            cardConexiones.ResumeLayout(false);
            cardConexiones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Panel pnlAcento;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel cardDatos;
        private Label lblCardDatos;
        private Label lblId;
        private TextBox txtId;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblX;
        private NumericUpDown numPosX;
        private Label lblY;
        private NumericUpDown numPosY;
        private Panel cardConexiones;
        private Label lblCardConexiones;
        private Label lblConex;
        private DataGridView dgvConexiones;
        private DataGridViewCheckBoxColumn colConectar;
        private DataGridViewTextBoxColumn colIdNodo;
        private DataGridViewTextBoxColumn colNombreNodo;
        private DataGridViewTextBoxColumn colPesoKm;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
