namespace SistemaGestionLogistica.Structures
{
    // Cola de prioridad sobre un montículo binario: lo menor según el comparador sale primero
    public class ColaPrioridad<T>
    {
        private T[] _heap;
        private int _cantidad;
        private readonly Comparison<T> _comparador;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public ColaPrioridad(Comparison<T> comparador, int capacidadInicial = 16)
        {
            _comparador = comparador ?? throw new ArgumentNullException(nameof(comparador));
            if (capacidadInicial < 4)
                capacidadInicial = 4;
            _heap = new T[capacidadInicial];
        }

        public void Enqueue(T elemento)
        {
            if (_cantidad == _heap.Length)
                Redimensionar(_heap.Length * 2);

            _heap[_cantidad] = elemento;
            Flotar(_cantidad);
            _cantidad++;
        }

        public T Dequeue()
        {
            if (_cantidad == 0)
                throw new InvalidOperationException("La cola de prioridad está vacía.");

            T raiz = _heap[0];
            _cantidad--;
            if (_cantidad > 0)
            {
                _heap[0] = _heap[_cantidad];
                _heap[_cantidad] = default!;
                Hundir(0);
            }
            else
            {
                _heap[0] = default!;
            }

            return raiz;
        }

        public T Peek()
        {
            if (_cantidad == 0)
                throw new InvalidOperationException("La cola de prioridad está vacía.");

            return _heap[0];
        }

        public void Limpiar()
        {
            Array.Clear(_heap, 0, _cantidad);
            _cantidad = 0;
        }

        // Saca todo en orden usando una copia, para no vaciar la cola original
        public T[] ObtenerElementosOrdenados()
        {
            if (_cantidad == 0)
                return Array.Empty<T>();

            // Se clona el arreglo interno en un montículo temporal para extraer en orden estricto.
            var copia = new ColaPrioridad<T>(_comparador, _cantidad);
            Array.Copy(_heap, copia._heap, _cantidad);
            copia._cantidad = _cantidad;

            T[] ordenados = new T[_cantidad];
            for (int i = 0; i < ordenados.Length; i++)
            {
                ordenados[i] = copia.Dequeue();
            }
            return ordenados;
        }

        private void Flotar(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (_comparador(_heap[indice], _heap[padre]) >= 0)
                    break;

                Intercambiar(indice, padre);
                indice = padre;
            }
        }

        private void Hundir(int indice)
        {
            while (true)
            {
                int izquierdo = (2 * indice) + 1;
                int derecho = izquierdo + 1;
                int menor = indice;

                if (izquierdo < _cantidad && _comparador(_heap[izquierdo], _heap[menor]) < 0)
                    menor = izquierdo;

                if (derecho < _cantidad && _comparador(_heap[derecho], _heap[menor]) < 0)
                    menor = derecho;

                if (menor == indice)
                    break;

                Intercambiar(indice, menor);
                indice = menor;
            }
        }

        private void Intercambiar(int i, int j)
        {
            T temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        private void Redimensionar(int nuevaCapacidad)
        {
            T[] nuevoArreglo = new T[nuevaCapacidad];
            Array.Copy(_heap, nuevoArreglo, _cantidad);
            _heap = nuevoArreglo;
        }
    }
}
