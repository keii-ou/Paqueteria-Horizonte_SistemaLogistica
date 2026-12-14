namespace SistemaGestionLogistica.Forms
{
    partial class FormPaqueteEditor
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
            lblId = new Label();
            numId = new NumericUpDown();
            lblPeso = new Label();
            numPeso = new NumericUpDown();
            lblClase = new Label();
            cmbClase = new ComboBox();
            lblOrigen = new Label();
            cmbOrigen = new ComboBox();
            lblRuta = new Label();
            cmbRuta = new ComboBox();
            lblAvisoRuta = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();

            ((System.ComponentModel.ISupportInitialize)numId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            pnlEncabezado.SuspendLayout();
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
            pnlEncabezado.Size = new Size(420, 62);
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
            lblTitulo.Location = new Point(22, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Datos del Paquete";

            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitulo.Location = new Point(24, 36);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Complete los campos y presione Guardar.";

            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.ForeColor = Color.FromArgb(51, 65, 85);
            lblId.Location = new Point(24, 80);
            lblId.Name = "lblId";
            lblId.TabIndex = 0;
            lblId.Text = "ID (Clave única):";

            // 
            // numId
            // 
            numId.Font = new Font("Segoe UI", 10F);
            numId.Location = new Point(24, 102);
            numId.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            numId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numId.Name = "numId";
            numId.Size = new Size(372, 25);
            numId.TabIndex = 1;
            numId.Value = new decimal(new int[] { 1011, 0, 0, 0 });

            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeso.ForeColor = Color.FromArgb(51, 65, 85);
            lblPeso.Location = new Point(24, 142);
            lblPeso.Name = "lblPeso";
            lblPeso.TabIndex = 2;
            lblPeso.Text = "Peso (kg):";

            // 
            // numPeso
            // 
            numPeso.DecimalPlaces = 2;
            numPeso.Font = new Font("Segoe UI", 10F);
            numPeso.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numPeso.Location = new Point(24, 164);
            numPeso.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(372, 25);
            numPeso.TabIndex = 3;
            numPeso.Value = new decimal(new int[] { 500, 0, 0, 131072 });

            // 
            // lblClase
            // 
            lblClase.AutoSize = true;
            lblClase.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClase.ForeColor = Color.FromArgb(51, 65, 85);
            lblClase.Location = new Point(24, 204);
            lblClase.Name = "lblClase";
            lblClase.TabIndex = 4;
            lblClase.Text = "Clase / Clave:";

            // 
            // cmbClase
            // 
            cmbClase.Font = new Font("Segoe UI", 10F);
            cmbClase.FormattingEnabled = true;
            cmbClase.Items.AddRange(new object[] { "Urgente", "Express", "Fragil", "Estandar", "Economica" });
            cmbClase.Location = new Point(24, 226);
            cmbClase.Name = "cmbClase";
            cmbClase.Size = new Size(372, 25);
            cmbClase.TabIndex = 5;
            cmbClase.SelectedIndex = 0;

            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrigen.ForeColor = Color.FromArgb(51, 65, 85);
            lblOrigen.Location = new Point(24, 266);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.TabIndex = 6;
            lblOrigen.Text = "Sale desde (almacén de origen):";

            // 
            // cmbOrigen
            // 
            cmbOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigen.Font = new Font("Segoe UI", 10F);
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Location = new Point(24, 288);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(372, 25);
            cmbOrigen.TabIndex = 7;
            cmbOrigen.SelectionChangeCommitted += cmbOrigen_SelectionChangeCommitted;

            // 
            // lblRuta
            // 
            lblRuta.AutoSize = true;
            lblRuta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRuta.ForeColor = Color.FromArgb(51, 65, 85);
            lblRuta.Location = new Point(24, 328);
            lblRuta.Name = "lblRuta";
            lblRuta.TabIndex = 8;
            lblRuta.Text = "Va hacia (destino en el mapa):";

            // 
            // cmbRuta
            // 
            cmbRuta.Font = new Font("Segoe UI", 10F);
            cmbRuta.FormattingEnabled = true;
            cmbRuta.Location = new Point(24, 350);
            cmbRuta.Name = "cmbRuta";
            cmbRuta.Size = new Size(372, 25);
            cmbRuta.TabIndex = 9;
            cmbRuta.SelectedIndexChanged += cmbRuta_SelectedIndexChanged;
            cmbRuta.TextChanged += cmbRuta_TextChanged;

            // 
            // lblAvisoRuta
            // 
            lblAvisoRuta.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAvisoRuta.ForeColor = Color.FromArgb(185, 28, 28);
            lblAvisoRuta.Location = new Point(24, 384);
            lblAvisoRuta.Name = "lblAvisoRuta";
            lblAvisoRuta.Size = new Size(372, 38);
            lblAvisoRuta.TabIndex = 10;
            lblAvisoRuta.Text = "";

            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(29, 78, 216);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(19, 53, 146);
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 65, 181);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(166, 434);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 36);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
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
            btnCancelar.Location = new Point(286, 434);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.DialogResult = DialogResult.Cancel;

            // 
            // FormPaqueteEditor
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(420, 490);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(lblAvisoRuta);
            Controls.Add(cmbRuta);
            Controls.Add(lblRuta);
            Controls.Add(cmbOrigen);
            Controls.Add(lblOrigen);
            Controls.Add(cmbClase);
            Controls.Add(lblClase);
            Controls.Add(numPeso);
            Controls.Add(lblPeso);
            Controls.Add(numId);
            Controls.Add(lblId);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPaqueteEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Paquete";

            ((System.ComponentModel.ISupportInitialize)numId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Panel pnlAcento;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblId;
        private NumericUpDown numId;
        private Label lblPeso;
        private NumericUpDown numPeso;
        private Label lblClase;
        private ComboBox cmbClase;
        private Label lblOrigen;
        private ComboBox cmbOrigen;
        private Label lblRuta;
        private ComboBox cmbRuta;
        private Label lblAvisoRuta;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
