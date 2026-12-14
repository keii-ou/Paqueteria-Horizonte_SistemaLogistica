using System.Drawing.Drawing2D;
using SistemaGestionLogistica.Models;

namespace SistemaGestionLogistica.Forms
{
    // Panel que dibuja el mapa con GDI+ y marca en rojo la ruta elegida
    public class PanelMapaGrafo : Panel
    {
        private NodoMapa[] _nodos = Array.Empty<NodoMapa>();
        private AristaMapa[] _aristas = Array.Empty<AristaMapa>();
        private ResultadoRutaDijkstra? _rutaResaltada;

        // Dimensiones lógicas base sobre las cuales se posicionan los nodos
        private const float AnchoLogico = 880f;
        private const float AltoLogico = 500f;

        public PanelMapaGrafo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(248, 250, 252);
            BorderStyle = BorderStyle.FixedSingle;
        }

        public void ActualizarDatos(NodoMapa[] nodos, AristaMapa[] aristas, ResultadoRutaDijkstra? rutaResaltada)
        {
            _nodos = nodos ?? Array.Empty<NodoMapa>();
            _aristas = aristas ?? Array.Empty<AristaMapa>();
            _rutaResaltada = rutaResaltada;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (_nodos.Length == 0)
                return;

            float escalaX = Math.Max(0.4f, (ClientSize.Width - 40f) / AnchoLogico);
            float escalaY = Math.Max(0.4f, (ClientSize.Height - 50f) / AltoLogico);

            PointF Escalar(NodoMapa n) => new(20f + n.PosicionX * escalaX, 32f + n.PosicionY * escalaY);

            // Dibujar todas las aristas y sus pesos
            using var penNormal = new Pen(Color.FromArgb(148, 163, 184), 2.2f);
            using var penRuta = new Pen(Color.FromArgb(220, 38, 38), 4.5f);
            using var fontPeso = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var brushFondoPeso = new SolidBrush(Color.FromArgb(240, 255, 255, 255));
            using var brushTextoPeso = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var brushTextoRuta = new SolidBrush(Color.FromArgb(185, 28, 28));

            foreach (AristaMapa arista in _aristas)
            {
                NodoMapa? origen = BuscarNodo(arista.OrigenId);
                NodoMapa? destino = BuscarNodo(arista.DestinoId);
                if (origen is null || destino is null)
                    continue;

                PointF p1 = Escalar(origen);
                PointF p2 = Escalar(destino);
                bool enRuta = AristaEnRutaResaltada(arista.OrigenId, arista.DestinoId);

                g.DrawLine(enRuta ? penRuta : penNormal, p1, p2);

                // Etiqueta de peso centrada sobre la arista
                string textoPeso = $"{arista.Peso:0.#} km";
                SizeF tam = g.MeasureString(textoPeso, fontPeso);
                float mx = (p1.X + p2.X) / 2f - tam.Width / 2f;
                float my = (p1.Y + p2.Y) / 2f - tam.Height / 2f;

                var rectPeso = new RectangleF(mx - 3, my - 1, tam.Width + 6, tam.Height + 2);
                g.FillRectangle(brushFondoPeso, rectPeso);
                using var penBordePeso = new Pen(enRuta ? Color.FromArgb(220, 38, 38) : Color.FromArgb(203, 213, 225), 1f);
                g.DrawRectangle(penBordePeso, rectPeso.X, rectPeso.Y, rectPeso.Width, rectPeso.Height);
                g.DrawString(textoPeso, fontPeso, enRuta ? brushTextoRuta : brushTextoPeso, mx, my);
            }

            // Dibujar los nodos diferenciados por tipo
            using var fontId = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var fontNombre = new Font("Segoe UI", 8f, FontStyle.Regular);
            using var brushBlanco = new SolidBrush(Color.White);
            using var brushNombre = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var penBordeNodo = new Pen(Color.White, 2.2f);
            using var penResaltado = new Pen(Color.FromArgb(220, 38, 38), 3.5f);

            const float radio = 20f;
            foreach (NodoMapa nodo in _nodos)
            {
                PointF centro = Escalar(nodo);
                Color colorNodo = nodo.Tipo switch
                {
                    TipoNodoMapa.Almacen => Color.FromArgb(29, 78, 216),     // Azul almacén
                    TipoNodoMapa.CentroEnvio => Color.FromArgb(217, 119, 6), // Ámbar centro
                    _ => Color.FromArgb(5, 150, 105)                         // Verde ubicación
                };

                bool esNodoRuta = NodoEnRutaResaltada(nodo.Id);
                var rect = new RectangleF(centro.X - radio, centro.Y - radio, radio * 2, radio * 2);

                if (esNodoRuta)
                {
                    var rectHalo = new RectangleF(centro.X - radio - 4, centro.Y - radio - 4, (radio + 4) * 2, (radio + 4) * 2);
                    g.DrawEllipse(penResaltado, rectHalo);
                }

                using var brushNodo = new SolidBrush(colorNodo);
                g.FillEllipse(brushNodo, rect);
                g.DrawEllipse(penBordeNodo, rect);

                // Código del nodo centrado dentro del círculo
                SizeF tamId = g.MeasureString(nodo.Id, fontId);
                g.DrawString(nodo.Id, fontId, brushBlanco, centro.X - tamId.Width / 2f, centro.Y - tamId.Height / 2f);

                // Nombre debajo del nodo
                SizeF tamNom = g.MeasureString(nodo.Nombre, fontNombre);
                g.DrawString(nodo.Nombre, fontNombre, brushNombre, centro.X - tamNom.Width / 2f, centro.Y + radio + 3);
            }

            // Dibujar leyenda superior
            DibujarLeyenda(g);
        }

        private void DibujarLeyenda(Graphics g)
        {
            using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var brushTxt = new SolidBrush(Color.FromArgb(30, 41, 59));

            (string Etiqueta, Color Color)[] items =
            {
                ("Almacén", Color.FromArgb(29, 78, 216)),
                ("Centro de Envío", Color.FromArgb(217, 119, 6)),
                ("Ubicación", Color.FromArgb(5, 150, 105)),
                ("Ruta Dijkstra", Color.FromArgb(220, 38, 38))
            };

            float x = 14f;
            float y = 8f;
            foreach ((string etiqueta, Color color) in items)
            {
                using var b = new SolidBrush(color);
                g.FillEllipse(b, x, y + 2, 12, 12);
                g.DrawString(etiqueta, font, brushTxt, x + 16, y);
                x += g.MeasureString(etiqueta, font).Width + 32f;
            }
        }

        private NodoMapa? BuscarNodo(string id)
        {
            foreach (NodoMapa n in _nodos)
            {
                if (string.Equals(n.Id, id, StringComparison.OrdinalIgnoreCase))
                    return n;
            }
            return null;
        }

        private bool NodoEnRutaResaltada(string id)
        {
            if (_rutaResaltada is null || !_rutaResaltada.ExisteRuta)
                return false;

            foreach (string paso in _rutaResaltada.CaminoIds)
            {
                if (string.Equals(paso, id, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private bool AristaEnRutaResaltada(string a, string b)
        {
            if (_rutaResaltada is null || !_rutaResaltada.ExisteRuta || _rutaResaltada.CaminoIds.Length < 2)
                return false;

            string[] camino = _rutaResaltada.CaminoIds;
            for (int i = 0; i < camino.Length - 1; i++)
            {
                bool directo = string.Equals(camino[i], a, StringComparison.OrdinalIgnoreCase) &&
                               string.Equals(camino[i + 1], b, StringComparison.OrdinalIgnoreCase);
                bool inverso = string.Equals(camino[i], b, StringComparison.OrdinalIgnoreCase) &&
                               string.Equals(camino[i + 1], a, StringComparison.OrdinalIgnoreCase);
                if (directo || inverso)
                    return true;
            }
            return false;
        }
    }
}
