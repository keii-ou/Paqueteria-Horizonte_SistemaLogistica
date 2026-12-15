# Paquetería Horizonte — Sistema de Gestión Logística

Aplicación de escritorio (Windows Forms, C#) para administrar paquetes, planear rutas de reparto sobre un mapa de la ciudad y comparar estructuras de datos y algoritmos. Las estructuras principales (lista enlazada, pila, cola, cola de prioridad y grafo) están implementadas a mano en la carpeta `Structures/`.

## Requisitos

- Windows 10 u 11 (el proyecto es `net10.0-windows` y usa Windows Forms).
- Visual Studio con soporte para .NET 10.
- Conexión a internet la primera vez, para restaurar el paquete NuGet `WinForms.DataVisualization` (gráficas).

## Cómo ejecutarlo

Desde Visual Studio: abrir `SistemaGestionLogistica.sln` y ejecutar (F5).

Desde la terminal, en la carpeta del proyecto:

```
dotnet run -c Release
```

Para el benchmark conviene usar **Release**; en Debug los tiempos salen más altos y menos estables.

## Datos iniciales

Al abrir el programa ya hay datos de ejemplo:

- **Mapa:** 3 almacenes (`ALM-01` a `ALM-03`), 2 centros de envío (`CEN-01`, `CEN-02`) y 7 ubicaciones de reparto (`UBI-01` a `UBI-07`), unidos por 17 conexiones con distancia en km.
- **Camiones:** 5, en los cuatro estados posibles (Disponible, En ruta, No disponible, En mantenimiento).
- **Paquetes:** 10 paquetes en estado *Asignado*, de las clases Urgente, Express, Frágil y Estándar.

## Módulos (pestañas)

### 1. Paquetes (CRUD)
Alta, edición, baja y búsqueda por Id. Cada paquete tiene Id, peso (kg), clase, estado, almacén de origen y destino (ruta). Se valida que el Id y el peso sean mayores a 0, que la clase y el destino no estén vacíos, que el estado sea válido y que el destino exista en el mapa. Si no se indica origen, se asigna el almacén más cercano al destino.

Estados: `Asignado` → `En carga` → `En ruta` → `Entregado`.

### 2. Selección de envío
Muestra los paquetes *Asignado* y *En carga*. Al confirmar, los marcados pasan a *En carga* y los desmarcados regresan a *Asignado*.

### 3. Mapa y Grafo (Dijkstra)
Dibuja el mapa y permite dar de alta o baja conexiones, agregar ubicaciones nuevas con sus conexiones y editar el estado y la ubicación de los camiones. **Calcular Ruta Óptima** obtiene el camino más corto entre dos puntos con Dijkstra (usando la cola de prioridad propia) y lo resalta en el mapa.

### 4. Gráficas Pila vs Cola
Simula repartir el mismo cargamento con una pila (LIFO) y con una cola (FIFO). Compara el tiempo simulado de entrega (manejo más viaje) y el tiempo de CPU real, en gráfica de líneas o de columnas. La gráfica se puede exportar a PNG.

### 5. Lista Prioritaria (Heap)
Ordena los paquetes con la cola de prioridad (montículo binario). Criterios disponibles: clase y peso, peso descendente, clase e Id, y entregados. La lista se exporta a JSON o CSV.

Orden de clases: Urgente → Express → Frágil → Estándar → Económica. Dentro de una clase va primero el paquete más pesado y, si empatan, el de menor Id.

### 6. Benchmark de Ordenamiento
Compara tres algoritmos de ordenamiento con 10,000, 50,000 y 100,000 paquetes simulados:

- **Heap Sort** con la `ColaPrioridad` del sistema.
- **Merge Sort**.
- **Quick Sort** (pivote por mediana de tres).

Cada combinación se repite 5 veces tras un calentamiento del compilador JIT. Los datos se generan con semilla fija, así que los tres algoritmos reciben exactamente lo mismo, y cada resultado se verifica contra `Array.Sort` con la regla oficial de prioridad.

La pestaña muestra:

- tres gráficas de líneas (tiempo, comparaciones y memoria asignada);
- tres tablas resumen y una tabla con el detalle de todas las mediciones;
- un textbox al final con el **reporte completo** (metodología, tablas, escalamiento contra n log n, ranking por tamaño y conclusiones).

Los tiempos dependen del equipo; interesa más la proporción entre algoritmos que los milisegundos absolutos.

### Despacho de rutas
Sobre la pestaña de selección, **Despachar rutas** toma los paquetes *En carga* y arma los viajes:

1. Calcula con Dijkstra el camino desde el almacén de cada paquete hasta su destino.
2. Atiende primero los urgentes y, dentro de cada grupo, los viajes más largos.
3. Sube a una misma ruta los paquetes del mismo almacén cuyo destino queda sobre el camino de otro.
4. Los paquetes despachados pasan a *En ruta*; los que no tienen destino o camino válido se quedan *En carga* y se avisa.

**Entregar ruta seleccionada** y **Entregar todas** pasan los paquetes a *Entregado*.

## Importar y exportar cargamentos

Menú **Archivo → Exportar / Importar Cargamento (JSON)** (también desde la pestaña 1). El archivo `ejemplo_cargamento.json` muestra el formato:

```json
{
  "nombreCargamento": "Cargamento Prueba Ciudad - Turno Matutino",
  "fechaExportacion": "2026-12-08T14:30:00Z",
  "paquetes": [
    { "id": 1001, "pesoKg": 4.5, "claseClave": "Urgente", "estado": "Asignado", "ruta": "UBI-01", "origen": "ALM-01" }
  ]
}
```

Al importar se omiten los paquetes con un Id que ya existe, se validan los campos obligatorios y, si un destino no existe en el mapa actual, se importa el paquete pero se muestra una advertencia.

## Estructura del proyecto

```
Program.cs                 Punto de entrada
Models/                    Paquete, Camión, estados, rutas y resultados
Services/                  Lógica: paquetes, mapa/Dijkstra, despacho, simulación, prioridad, benchmark
Structures/                Estructuras propias: ListaEnlazada, Pila, Cola, ColaPrioridad, GrafoPonderado
Forms/                     Interfaz (FormPrincipal y diálogos); FormPrincipal.Benchmark.cs arma la pestaña 6
ejemplo_cargamento.json    Cargamento de ejemplo para importar
```

La interfaz solo se encarga de mostrar datos; las reglas viven en `Services/`.
