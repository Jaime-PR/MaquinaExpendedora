using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaExpendedora
{
    class Producto
    {
        private string nombre;
        private float precio;
        private int existencia;

        public Producto(string nombre, float precio, int existencia)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

        public string MostrarInformacion()
        {
            string mostrarInformacion = "Producto: " + nombre + ", Precio: " + precio + ", Existencia: " + existencia;
            return mostrarInformacion;
        }

        public string Comprar(int cantidad)
        {
            string comprar = "";
            if (cantidad <= existencia && cantidad > 0)
            {
                existencia = existencia - cantidad;
                float total = cantidad * precio;

                comprar = "Compra realizada. El total a pagar es: " + total;
            }
            else
            {
                comprar = "Cantidad invalida o inventario insuficiente.";
            }

            return comprar;
        }

        public string Agregar(int cantidad)
        {
            string agregar = "";

            if (cantidad > 0)
            {
                existencia = existencia + cantidad;
                agregar = "Existencia actualizada. La cantidad en existencia es: " + existencia;
                return agregar;
            }
            else
            {
                agregar = "La cantidad a agregar debe ser mayor a cero.";
            }

            return agregar;
        }
    }
}
