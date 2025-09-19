using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaGithub
{
    public class CarritoDeCompras
    {
        private readonly List<LineaCarrito> _lineas = new List<LineaCarrito>();
        public bool Vacio => !_lineas.Any();
        public decimal Total => _lineas.Sum(l => l.Subtotal);

        public void Agregar(Producto p, int cantidad)
        {
            var existente = _lineas.FirstOrDefault(l => l.Producto == p);
            if (existente != null) existente.AumentarCantidad(cantidad);
            else _lineas.Add(new LineaCarrito(p, cantidad));
        }

        public void MostrarTicket()
        {
            Console.WriteLine("--- Ticket de compra ---");
            if (Vacio)
            {
                Console.WriteLine("No compraste ningun producto.");
                return;
            }

            foreach (var l in _lineas)
                Console.WriteLine($"{l.Producto.Nombre} x{l.Cantidad} - S/ {l.Subtotal:F2}");

            Console.WriteLine($"TOTAL: S/ {Total:F2}");
            Console.WriteLine("------------------------");
        }
    }
}
