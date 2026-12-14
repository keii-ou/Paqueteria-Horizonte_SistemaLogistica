using System.Globalization;
using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;
using SistemaGestionLogistica.Structures;

namespace SistemaGestionLogistica.Forms
{
    // Alta de un punto nuevo en el mapa: el usuario marca con qué nodos se conecta y a cuántos km
    public partial class FormNuevaUbicacion : Form
    {
        private readonly ServicioGrafoMapa _servicioMapa;

        public FormNuevaUbicacion(ServicioGrafoMapa servicioMapa)
        {
            _servicioMapa = servicioMapa ?? throw new ArgumentNullException(nameof(servicioMapa));
            InitializeComponent();

            cmbTipo.Items.Add(TipoNodoMapa.Ubicacion);
            cmbTipo.Items.Add(TipoNodoMapa.CentroEnvio);
            cmbTipo.Items.Add(TipoNodoMapa.Almacen);
            cmbTipo.SelectedIndex = 0;

            CargarSugerenciasYNodos();
        }

        private void CargarSugerenciasYNodos()
        {
            NodoMapa[] nodos = _servicioMapa.ObtenerNodos();
            txtId.Text = $"UBI-{nodos.Length + 1:00}";

            dgvConexiones.Rows.Clear();
            foreach (NodoMapa nodo in nodos)
            {
                dgvConexiones.Rows.Add(false, nodo.Id, nodo.Nombre, "5.0");
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var seleccionadas = new ListaEnlazada<(string DestinoId, double Peso)>();

                foreach (DataGridViewRow fila in dgvConexiones.Rows)
                {
                    bool marcado = Convert.ToBoolean(fila.Cells["Conectar"].Value ?? false);
                    if (!marcado)
                        continue;

                    string destinoId = fila.Cells["IdNodo"].Value?.ToString() ?? string.Empty;
                    string? textoPeso = fila.Cells["PesoKm"].Value?.ToString();

                    if (!double.TryParse(textoPeso?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double peso) ||
                        peso <= 0)
                    {
                        MessageBox.Show(
                            this,
                            $"El peso especificado para el nodo '{destinoId}' debe ser un número mayor a 0.",
                            "Peso inválido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    seleccionadas.AgregarAlFinal((destinoId, peso));
                }

                if (seleccionadas.EstaVacia)
                {
                    MessageBox.Show(
                        this,
                        "Debe seleccionar al menos un nodo existente para conectar la nueva ubicación.",
                        "Conexión requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                TipoNodoMapa tipo = (TipoNodoMapa)(cmbTipo.SelectedItem ?? TipoNodoMapa.Ubicacion);
                _servicioMapa.AgregarUbicacionConConexiones(
                    txtId.Text,
                    txtNombre.Text,
                    tipo,
                    (float)numPosX.Value,
                    (float)numPosY.Value,
                    seleccionadas.ToArray());

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"No se pudo agregar la ubicación:\n{ex.Message}",
                    "Error al agregar ubicación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
