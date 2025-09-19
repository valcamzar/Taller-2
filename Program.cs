using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaGithub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tienda tienda = new Tienda();
            tienda.AgregarProducto(new Producto("Manzana", 1.50m, 100));
            tienda.AgregarProducto(new Producto("Banana", 0.80m, 150));
            tienda.AgregarProducto(new Producto("Naranja", 1.20m, 200));
            CarritoDeCompras carrito = new CarritoDeCompras();
            Console.WriteLine("Bienvenido a la tienda!");
            while (true)
            {
                Console.WriteLine("Productos disponibles:");
                foreach (var producto in tienda.Productos)
                {
                    Console.WriteLine($"{producto.Nombre} - S/ {producto.Precio} (Stock: {producto.Cantidad})");
                }
                Console.Write("Ingrese el nombre del producto que desea agregar al carrito (o 'salir' para finalizar): ");
                string input = Console.ReadLine();
                if (input.Equals("salir", StringComparison.OrdinalIgnoreCase)) break;
                var productoSeleccionado = tienda.BuscarProducto(input);
                if (productoSeleccionado == null)
                {
                    Console.WriteLine("Producto no encontrado. Intente nuevamente.");
                    continue;
                }
                Console.Write("Ingrese la cantidad: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Cantidad inválida. Intente nuevamente.");
                    continue;
                }
                if (cantidad > productoSeleccionado.Cantidad)
                {
                    Console.WriteLine($"No hay suficiente stock. Stock disponible: {productoSeleccionado.Cantidad}");
                    continue;
                }
                carrito.Agregar(productoSeleccionado, cantidad);
                productoSeleccionado.Cantidad -= cantidad; 
                Console.WriteLine($"{cantidad} {productoSeleccionado.Nombre}(s) agregado(s) al carrito.");
                carrito.MostrarTicket();
            }
            carrito.MostrarTicket();
            Console.WriteLine("Gracias por su compra!");
        }
    }
}
