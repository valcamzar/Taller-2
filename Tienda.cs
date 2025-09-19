using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaGithub
{
    public class Tienda
    {
        public List<Producto> Productos { get; set; }
        public Tienda()
        {
            Productos = new List<Producto>();
        }
        public void AgregarProducto(Producto producto)
        {
            Productos.Add(producto);
        }
        public Producto BuscarProducto(string nombre)
        {
            return Productos.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }



    }
}
