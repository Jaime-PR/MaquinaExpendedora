using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaExpendedora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                ¿Por qué elegiste esos tipos de datos específicos para el precio y el inventario?
                Para el precio, elegí el tipo de dato "float", ya que este permite manejar números decimales necesarios para
                representar cantidades monetarias. Para el inventario, se eligió el tipo de dato "int", ya que este permite 
                representar números enteros, ya que no es posible tener una parte de un producto.

                ¿Cómo aplicaste el encapsulamiento para evitar que el menú principal altere el inventario de un producto directamente sin pasar por las reglas de validación?
                El encapsulamiento esta declarado en los atributos de la calse como "private", lo cual implica que no se pueda modificar desde el menú principal, debe para por 
                "Comprar" y "Agregar" los cuales realizan las validaciones.
                     
            */

            //Productos
            Producto producto1 = new Producto("Coca-Cola", 20, 100);
            Producto producto2 = new Producto("Agua", 12, 25);
            Producto producto3 = new Producto("Galletas", 18, 20);
            Producto producto4 = new Producto("Papas", 22, 40);

            //Ciclo
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("---Maquina expendedora---");
                Console.WriteLine("1. Productos");
                Console.WriteLine("2. Comprar");
                Console.WriteLine("3. Agregar");
                Console.WriteLine("4. Salir");

                Console.WriteLine("Selecciona una opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        //Mosrar los productos
                        Console.Clear();
                        Console.WriteLine("---Productos---");
                        Console.WriteLine("1.- " + producto1.MostrarInformacion());
                        Console.WriteLine("2.- " + producto2.MostrarInformacion());
                        Console.WriteLine("3.- " + producto3.MostrarInformacion());
                        Console.WriteLine("4.- " + producto4.MostrarInformacion());
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("---Comprar---");
                        Console.WriteLine("1. Coca-Cola");
                        Console.WriteLine("2. Agua");
                        Console.WriteLine("3. Galletas");
                        Console.WriteLine("4. Papas");

                        Console.WriteLine("Selecciona el producto: ");
                        int seleccion = int.Parse(Console.ReadLine());
                        Console.WriteLine("Selecciona la cantidad: ");
                        int cantidad = int.Parse(Console.ReadLine());

                        //Hacer la compra
                        switch (seleccion)
                        {
                            case 1:
                                Console.WriteLine(producto1.Comprar(cantidad));
                                break;

                            case 2:
                                Console.WriteLine(producto2.Comprar(cantidad));
                                break;

                            case 3:
                                Console.WriteLine(producto3.Comprar(cantidad));
                                break;

                            case 4:
                                Console.WriteLine(producto4.Comprar(cantidad));
                                break;

                            default:
                                Console.WriteLine("Opcion no valida.");
                                break;
                        }

                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("---Agregar---");
                        Console.WriteLine("1. Coca-Cola");
                        Console.WriteLine("2. Agua");
                        Console.WriteLine("3. Galletas");
                        Console.WriteLine("4. Papas");

                        Console.WriteLine("Selecciona el producto: ");
                        int producto = int.Parse(Console.ReadLine());
                        Console.WriteLine("Selecciona la cantidad: ");
                        int agregar = int.Parse(Console.ReadLine());

                        //Agregar productos
                        switch(producto)
                        {
                            case 1:
                                Console.WriteLine(producto1.Agregar(agregar));
                                break;
                            case 2:
                                Console.WriteLine(producto2.Agregar(agregar));
                                break;
                            case 3:
                                Console.WriteLine(producto3.Agregar(agregar));
                                break;
                            case 4:
                                Console.WriteLine(producto4.Agregar(agregar));
                                break;
                            default:
                                Console.WriteLine("Opcion no valida.");
                                break;
                        }

                        break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine("---Saliendo---");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }

                Console.WriteLine("-Presiona una tecla para continuar-");
                Console.ReadKey();
            }
            while (opcion != 4);

        }
    }
}
