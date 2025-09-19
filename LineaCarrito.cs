using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaGithub
{
    public class LineaCarrito
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }
        public LineaCarrito(Producto producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }

        public void AumentarCantidad(int cantidad)
        {
            Cantidad += cantidad;
        }

        public decimal Subtotal => Producto.Precio * Cantidad;
    }
}
