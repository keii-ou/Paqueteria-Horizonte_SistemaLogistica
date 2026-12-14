using System.Collections;

namespace SistemaGestionLogistica.Structures
{
    internal sealed class NodoLista<T>
    {
        public T Valor { get; set; }
        public NodoLista<T>? Siguiente { get; set; }
        public NodoLista<T>? Anterior { get; set; }

        public NodoLista(T valor)
        {
            Valor = valor;
        }
    }

    // Lista doblemente enlazada propia, sin usar las colecciones de .NET
    public class ListaEnlazada<T> : IEnumerable<T>
    {
        private NodoLista<T>? _cabeza;
        private NodoLista<T>? _cola;
        private int _cantidad;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public void AgregarAlInicio(T valor)
        {
            var nuevo = new NodoLista<T>(valor);
            if (_cabeza is null)
            {
                _cabeza = _cola = nuevo;
            }
            else
            {
                nuevo.Siguiente = _cabeza;
                _cabeza.Anterior = nuevo;
                _cabeza = nuevo;
            }
            _cantidad++;
        }

        public void AgregarAlFinal(T valor)
        {
            var nuevo = new NodoLista<T>(valor);
            if (_cola is null)
            {
                _cabeza = _cola = nuevo;
            }
            else
            {
                nuevo.Anterior = _cola;
                _cola.Siguiente = nuevo;
                _cola = nuevo;
            }
            _cantidad++;
        }

        public T? Buscar(Func<T, bool> predicado)
        {
            ArgumentNullException.ThrowIfNull(predicado);

            NodoLista<T>? actual = _cabeza;
            while (actual is not null)
            {
                if (predicado(actual.Valor))
                    return actual.Valor;
                actual = actual.Siguiente;
            }
            return default;
        }

        public bool Existe(Func<T, bool> predicado)
        {
            ArgumentNullException.ThrowIfNull(predicado);

            NodoLista<T>? actual = _cabeza;
            while (actual is not null)
            {
                if (predicado(actual.Valor))
                    return true;
                actual = actual.Siguiente;
            }
            return false;
        }

        public T ObtenerPorIndice(int indice)
        {
            if (indice < 0 || indice >= _cantidad)
                throw new ArgumentOutOfRangeException(nameof(indice), "Índice fuera de los límites de la lista.");

            NodoLista<T>? actual;
            if (indice < _cantidad / 2)
            {
                actual = _cabeza;
                for (int i = 0; i < indice; i++)
                    actual = actual!.Siguiente;
            }
            else
            {
                actual = _cola;
                for (int i = _cantidad - 1; i > indice; i--)
                    actual = actual!.Anterior;
            }
            return actual!.Valor;
        }

        public bool EliminarPrimero(Func<T, bool> predicado)
        {
            ArgumentNullException.ThrowIfNull(predicado);

            NodoLista<T>? actual = _cabeza;
            while (actual is not null)
            {
                if (predicado(actual.Valor))
                {
                    DesenlazarNodo(actual);
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public bool ReemplazarPrimero(Func<T, bool> predicado, T nuevoValor)
        {
            ArgumentNullException.ThrowIfNull(predicado);

            NodoLista<T>? actual = _cabeza;
            while (actual is not null)
            {
                if (predicado(actual.Valor))
                {
                    actual.Valor = nuevoValor;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        private void DesenlazarNodo(NodoLista<T> nodo)
        {
            if (nodo.Anterior is not null)
                nodo.Anterior.Siguiente = nodo.Siguiente;
            else
                _cabeza = nodo.Siguiente;

            if (nodo.Siguiente is not null)
                nodo.Siguiente.Anterior = nodo.Anterior;
            else
                _cola = nodo.Anterior;

            nodo.Siguiente = null;
            nodo.Anterior = null;
            _cantidad--;
        }

        public void Limpiar()
        {
            _cabeza = null;
            _cola = null;
            _cantidad = 0;
        }

        public T[] ToArray()
        {
            T[] resultado = new T[_cantidad];
            NodoLista<T>? actual = _cabeza;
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
            NodoLista<T>? actual = _cabeza;
            while (actual is not null)
            {
                yield return actual.Valor;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
