using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;

namespace SistemaGestionLogistica.Forms
{
    // Captura de un paquete nuevo o edición de uno existente. El estado no se pide, lo maneja el flujo de envío
    public partial class FormPaqueteEditor : Form
    {
        private readonly ServicioGrafoMapa _servicioMapa;
        private readonly bool _esEdicion;

        private bool _origenElegido;

        public Paquete? PaqueteResultado { get; private set; }

        public FormPaqueteEditor(ServicioGrafoMapa servicioMapa, Paquete? paqueteExistente = null, int idSugerido = 1011)
        {
            _servicioMapa = servicioMapa ?? throw new ArgumentNullException(nameof(servicioMapa));
            _esEdicion = paqueteExistente is not null;
            InitializeComponent();

            foreach (NodoMapa almacen in _servicioMapa.ObtenerAlmacenes())
            {
                cmbOrigen.Items.Add(almacen);
            }

            foreach (NodoMapa nodo in _servicioMapa.ObtenerNodos())
            {
                cmbRuta.Items.Add(nodo.Id);
            }

            if (paqueteExistente is not null)
            {
                Text = $"Editar Paquete #{paqueteExistente.Id}";
                numId.Value = Math.Max(numId.Minimum, paqueteExistente.Id);
                numId.Enabled = false; // La clave ID no se cambia al editar
                numPeso.Value = (decimal)Math.Max(0.01, paqueteExistente.PesoKg);
                cmbClase.Text = paqueteExistente.ClaseClave;
                cmbOrigen.SelectedItem = _servicioMapa.ResolverNodoPorRuta(paqueteExistente.Origen);
                _origenElegido = cmbOrigen.SelectedItem is not null;
                cmbRuta.Text = paqueteExistente.Ruta;
            }
            else
            {
                Text = "Nuevo Paquete";
                numId.Value = Math.Max(1, idSugerido);
                if (cmbRuta.Items.Count > 0)
                    cmbRuta.SelectedIndex = 0;
            }

            ValidarRutaEnTiempoReal();
        }

        // Mientras el usuario no escoja un origen, se sugiere el almacén más cercano al destino
        private void SugerirOrigen()
        {
            if (!_origenElegido)
                cmbOrigen.SelectedItem = _servicioMapa.ObtenerAlmacenMasCercano(cmbRuta.Text);
        }

        private void cmbOrigen_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            _origenElegido = true;
        }

        private void cmbRuta_TextChanged(object? sender, EventArgs e)
        {
            ValidarRutaEnTiempoReal();
        }

        private void cmbRuta_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ValidarRutaEnTiempoReal();
        }

        private void ValidarRutaEnTiempoReal()
        {
            SugerirOrigen();

            NodoMapa? nodo = _servicioMapa.ResolverNodoPorRuta(cmbRuta.Text);
            if (nodo is null)
            {
                lblAvisoRuta.ForeColor = Color.FromArgb(185, 28, 28);
                lblAvisoRuta.Text = "Aviso: La ruta ingresada no existe en el mapa de la ciudad. Seleccione un nodo válido.";
                btnGuardar.Enabled = false;
            }
            else
            {
                lblAvisoRuta.ForeColor = Color.FromArgb(5, 150, 105);
                lblAvisoRuta.Text = $"Destino válido: {nodo.Id} - {nodo.Nombre} ({nodo.TipoTexto})";
                btnGuardar.Enabled = true;
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (numPeso.Value <= 0)
                {
                    MessageBox.Show(this, "El peso debe ser mayor a 0 kg.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(cmbClase.Text))
                {
                    MessageBox.Show(this, "La clase/clave del paquete es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NodoMapa? nodoRuta = _servicioMapa.ResolverNodoPorRuta(cmbRuta.Text);
                if (nodoRuta is null)
                {
                    MessageBox.Show(this, "La ruta seleccionada no existe en el mapa.", "Ruta inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbOrigen.SelectedItem is not NodoMapa origen)
                {
                    MessageBox.Show(this, "Seleccione el almacén de donde sale el paquete.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // El estado no se captura aquí: lo asigna el servicio según la fase del envío
                PaqueteResultado = new Paquete(
                    id: (int)numId.Value,
                    pesoKg: (double)numPeso.Value,
                    claseClave: cmbClase.Text.Trim(),
                    estado: EstadoPaquete.Asignado,
                    ruta: nodoRuta.Id,
                    origen: origen.Id);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error al validar datos del paquete:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
