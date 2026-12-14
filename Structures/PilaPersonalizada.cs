using System.Collections;

namespace SistemaGestionLogistica.Structures
{
    internal sealed class NodoPila<T>
    {
        public T Valor { get; }
        public NodoPila<T>? Siguiente { get; }

        public NodoPila(T valor, NodoPila<T>? siguiente)
        {
            Valor = valor;
            Siguiente = siguiente;
        }
    }

    // Pila LIFO hecha con nodos enlazados
    public class PilaPersonalizada<T> : IEnumerable<T>
    {
        private NodoPila<T>? _cima;
        private int _cantidad;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public void Push(T valor)
        {
            _cima = new NodoPila<T>(valor, _cima);
            _cantidad++;
        }

        public T Pop()
        {
            if (_cima is null)
                throw new InvalidOperationException("La pila está vacía; no se puede extraer un elemento.");

            T valor = _cima.Valor;
            _cima = _cima.Siguiente;
            _cantidad--;
            return valor;
        }

        // Variante de Pop que no truena con la pila vacía
        public bool TryPop(out T? valor)
        {
            if (_cima is null)
            {
                valor = default;
                return false;
            }

            valor = _cima.Valor;
            _cima = _cima.Siguiente;
            _cantidad--;
            return true;
        }

        public T Peek()
        {
            if (_cima is null)
                throw new InvalidOperationException("La pila está vacía.");

            return _cima.Valor;
        }

        public void Limpiar()
        {
            _cima = null;
            _cantidad = 0;
        }

        public T[] ToArray()
        {
            T[] resultado = new T[_cantidad];
            NodoPila<T>? actual = _cima;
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
            NodoPila<T>? actual = _cima;
            while (actual is not null)
            {
                yield return actual.Valor;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
