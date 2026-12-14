using System.Collections;

namespace SistemaGestionLogistica.Structures
{
    internal sealed class NodoCola<T>
    {
        public T Valor { get; }
        public NodoCola<T>? Siguiente { get; set; }

        public NodoCola(T valor)
        {
            Valor = valor;
        }
    }

    // Cola FIFO hecha con nodos enlazados
    public class ColaPersonalizada<T> : IEnumerable<T>
    {
        private NodoCola<T>? _frente;
        private NodoCola<T>? _final;
        private int _cantidad;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public void Enqueue(T valor)
        {
            var nuevo = new NodoCola<T>(valor);
            if (_final is null)
            {
                _frente = _final = nuevo;
            }
            else
            {
                _final.Siguiente = nuevo;
                _final = nuevo;
            }
            _cantidad++;
        }

        public T Dequeue()
        {
            if (_frente is null)
                throw new InvalidOperationException("La cola está vacía; no se puede desencolar.");

            T valor = _frente.Valor;
            _frente = _frente.Siguiente;
            if (_frente is null)
                _final = null;

            _cantidad--;
            return valor;
        }

        // Igual que Dequeue, pero sin lanzar excepción si está vacía
        public bool TryDequeue(out T? valor)
        {
            if (_frente is null)
            {
                valor = default;
                return false;
            }

            valor = Dequeue();
            return true;
        }

        public T Peek()
        {
            if (_frente is null)
                throw new InvalidOperationException("La cola está vacía.");

            return _frente.Valor;
        }

        public void Limpiar()
        {
            _frente = null;
            _final = null;
            _cantidad = 0;
        }

        public T[] ToArray()
        {
            T[] resultado = new T[_cantidad];
            NodoCola<T>? actual = _frente;
            int idx = 0;
            while (actual is not null)
            {
                resultado[idx++] = actual.Valor;
                actual = actual.Siguiente;
            }
            return resultado;
        }

        public IEnumerator<T> GetEnumerator()
        {
            NodoCola<T>? actual = _frente;
            while (actual is not null)
            {
                yield return actual.Valor;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
