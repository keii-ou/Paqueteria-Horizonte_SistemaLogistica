using SistemaGestionLogistica.Models;
using SistemaGestionLogistica.Services;

namespace SistemaGestionLogistica.Forms
{
    // Ventana para guardar o cargar cargamentos en JSON; los IDs repetidos se omiten
    public partial class FormImportarExportar : Form
    {
        private readonly ServicioPaquetes _servicioPaquetes;
        public bool HuboCambios { get; private set; }

        public FormImportarExportar(ServicioPaquetes servicioPaquetes)
        {
            _servicioPaquetes = servicioPaquetes ?? throw new ArgumentNullException(nameof(servicioPaquetes));
            InitializeComponent();
        }

        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnExportarJson_Click(object? sender, EventArgs e)
        {
            try
            {
                using var dialogo = new SaveFileDialog
                {
                    Title = "Exportar cargamento completo",
                    Filter = "Archivos JSON (*.json)|*.json",
                    DefaultExt = "json",
                    FileName = $"cargamento_{DateTime.Now:yyyyMMdd_HHmm}.json"
                };

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                _servicioPaquetes.ExportarCargamentoJson(dialogo.FileName, txtNombreCargamento.Text);
                lblResumen.Text = $"Exportación exitosa: {_servicioPaquetes.Cantidad} paquetes guardados.";
                txtDetalleLog.Text = $"Archivo generado correctamente en:\r\n{dialogo.FileName}";

                MessageBox.Show(
                    this,
                    $"Se exportaron {_servicioPaquetes.Cantidad} paquetes correctamente.",
                    "Exportación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Error al exportar el cargamento:\n{ex.Message}",
                    "Error de exportación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnImportarJson_Click(object? sender, EventArgs e)
        {
            try
            {
                using var dialogo = new OpenFileDialog
                {
                    Title = "Importar cargamento completo",
                    Filter = "Archivos JSON (*.json)|*.json",
                    CheckFileExists = true
                };

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                ResultadoImportacion res = _servicioPaquetes.ImportarCargamentoJson(dialogo.FileName);
                if (res.Agregados > 0)
                    HuboCambios = true;

                lblResumen.Text =
                    $"Leídos: {res.TotalLeidos} | Agregados: {res.Agregados} | Omitidos duplicados: {res.OmitidosDuplicados} | Inválidos: {res.OmitidosInvalidos}";

                txtDetalleLog.Text = res.MensajesDetalle.Length > 0
                    ? string.Join(Environment.NewLine, res.MensajesDetalle)
                    : "Todos los paquetes del archivo se importaron sin duplicados ni advertencias.";

                MessageBox.Show(
                    this,
                    $"Importación completada.\n\n" +
                    $"• Total leídos: {res.TotalLeidos}\n" +
                    $"• Paquetes agregados: {res.Agregados}\n" +
                    $"• Omitidos por ID duplicado: {res.OmitidosDuplicados}\n" +
                    $"• Omitidos por datos inválidos: {res.OmitidosInvalidos}",
                    "Resultado de importación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblResumen.Text = "Error al importar el archivo JSON.";
                txtDetalleLog.Text = ex.Message;

                MessageBox.Show(
                    this,
                    $"No se pudo importar el cargamento:\n{ex.Message}",
                    "Archivo inválido o error de lectura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
