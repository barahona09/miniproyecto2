using System;
using System.Collections.Generic;
using System.Linq;

class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public double Precio { get; set; }
    public int Cantidad { get; set; }

    public override string ToString()
    {
        return $"ID: {Id}, Nombre: {Nombre}, Categoría: {Categoria}, Precio: {Precio}, Cantidad: {Cantidad}";
    }
}

class Inventario
{
    private List<Producto> productos = new List<Producto>();
    private int nextId = 1;

    public void Registrar(string nombre, string categoria, double precio, int cantidad)
    {
        Producto p = new Producto
        {
            Id = nextId++,
            Nombre = nombre,
            Categoria = categoria,
            Precio = precio,
            Cantidad = cantidad
        };
        productos.Add(p);
        Console.WriteLine("✅ Producto registrado con éxito.");
    }

    public void ConsultarPorNombre(string nombre)
    {
        var encontrados = productos.Where(p => p.Nombre.ToLower().Contains(nombre.ToLower()));
        foreach (var p in encontrados)
            Console.WriteLine(p);
    }

    public void ConsultarPorCategoria(string categoria)
    {
        var encontrados = productos.Where(p => p.Categoria.ToLower() == categoria.ToLower());
        foreach (var p in encontrados)
            Console.WriteLine(p);
    }

    public void Actualizar(int id, double nuevoPrecio, int nuevaCantidad)
    {
        var producto = productos.FirstOrDefault(p => p.Id == id);
        if (producto != null)
        {
            producto.Precio = nuevoPrecio;
            producto.Cantidad = nuevaCantidad;
            Console.WriteLine("✏️ Producto actualizado con éxito.");
        }
        else
        {
            Console.WriteLine("⚠️ Producto no encontrado.");
        }
    }

    public void Eliminar(int id)
    {
        productos.RemoveAll(p => p.Id == id);
        Console.WriteLine("🗑️ Producto eliminado.");
    }

    public void Estadisticas()
    {
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos en el inventario.");
            return;
        }

        int totalProductos = productos.Count;
        int totalUnidades = productos.Sum(p => p.Cantidad);
        double precioPromedio = productos.Average(p => p.Precio);

        Console.WriteLine("📊 Estadísticas del Inventario:");
        Console.WriteLine($"➡️ Total de productos: {totalProductos}");
        Console.WriteLine($"➡️ Total de unidades: {totalUnidades}");
        Console.WriteLine($"➡️ Precio promedio: {precioPromedio:F2}");
    }

    public void MostrarTodos()
    {
        foreach (var p in productos)
            Console.WriteLine(p);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Inventario inventario = new Inventario();
        int opcion;

        do
        {
            Console.WriteLine("\n=== Sistema de Gestión de Inventario ===");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Consultar por nombre");
            Console.WriteLine("3. Consultar por categoría");
            Console.WriteLine("4. Actualizar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Mostrar estadísticas");
            Console.WriteLine("7. Mostrar todos los productos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();
                    Console.Write("Categoría: ");
                    string categoria = Console.ReadLine();
                    Console.Write("Precio: ");
                    double precio = double.Parse(Console.ReadLine());
                    Console.Write("Cantidad: ");
                    int cantidad = int.Parse(Console.ReadLine());
                    inventario.Registrar(nombre, categoria, precio, cantidad);
                    break;

                case 2:
                    Console.Write("Ingrese el nombre a buscar: ");
                    string buscarNombre = Console.ReadLine();
                    inventario.ConsultarPorNombre(buscarNombre);
                    break;

                case 3:
                    Console.Write("Ingrese la categoría a buscar: ");
                    string buscarCategoria = Console.ReadLine();
                    inventario.ConsultarPorCategoria(buscarCategoria);
                    break;

                case 4:
                    Console.Write("ID del producto: ");
                    int idActualizar = int.Parse(Console.ReadLine());
                    Console.Write("Nuevo precio: ");
                    double nuevoPrecio = double.Parse(Console.ReadLine());
                    Console.Write("Nueva cantidad: ");
                    int nuevaCantidad = int.Parse(Console.ReadLine());
                    inventario.Actualizar(idActualizar, nuevoPrecio, nuevaCantidad);
                    break;

                case 5:
                    Console.Write("ID del producto a eliminar: ");
                    int idEliminar = int.Parse(Console.ReadLine());
                    inventario.Eliminar(idEliminar);
                    break;

                case 6:
                    inventario.Estadisticas();
                    break;

                case 7:
                    inventario.MostrarTodos();
                    break;

                case 0:
                    Console.WriteLine("👋 Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("❌ Opción no válida.");
                    break;
            }

        } while (opcion != 0);
    }
}
