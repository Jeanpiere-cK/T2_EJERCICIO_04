using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol abb = new Arbol();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Insertar Paciente | 2. Mostrar pacientes| 3. Eliminar | 4. Buscar | 5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();
                        Console.Write("DNI: ");
                        int dni = int.Parse(Console.ReadLine());

                        abb.Insertar(ref abb.raiz_principal, nombre, dni);


                        PresioneTecla();
                        break;

                    case 2:
                        Console.WriteLine("\n--- Lista de Pacientes ---");
                        abb.InOrden(ref abb.raiz_principal);

                        PresioneTecla();
                        break;

                    case 3:
                        Console.Write("DNI a eliminar: ");
                        int dniEliminar = int.Parse(Console.ReadLine());

                        abb.raiz_principal = abb.Depurar(abb.raiz_principal, dniEliminar);


                        PresioneTecla();
                        break;

                    case 4:
                        Console.Write("DNI a buscar: ");
                        int dniBuscar = int.Parse(Console.ReadLine());

                        abb.Buscar(abb.raiz_principal, dniBuscar);

                        PresioneTecla();
                        break;

                    case 5:
                        Console.WriteLine("\nSaliendo del programa... ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                        PresioneTecla();
                        break;
                }

            } while (opcion != 5);
        }
        static void PresioneTecla()
        {
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}