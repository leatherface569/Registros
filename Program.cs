using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Registros.Clases;

namespace Registros
{
    /// <summary>
    /// JMB Registros de personas 
    /// </summary>
    internal class Program
    {
        static List<persona> lista = new List<persona>(); //esta es la lista de personas que se va a manejar en el programa
        static string ruta = "personas.txt"; //este es el archivo creado con su name

        // aqui esta el menu con lo que se puede hacer y asi
        static void Main(string[] args)
        {
            CargarArchivo();

            int opcion;
            do
            {
                Console.WriteLine("1 Dar de alta un registro");
                Console.WriteLine("2 Mostrar total de registros");
                Console.WriteLine("3 Eliminar un registro");
                Console.WriteLine("4 Actualizar archivo de texto");
                Console.WriteLine("5 Salir");
                Console.Write("Que quieres hacer?:");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Agregar();
                        break;
                    case 2:
                        MostrarTotal();
                        break;
                    case 3:
                        Eliminar();
                        break;
                    case 4:
                        GuardarArchivo();
                        break;
                }

            } while (opcion != 5);
        }

        // el programa permite agregar registros
        static void Agregar()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            lista.Add(new persona(id, nombre, edad));
            Console.WriteLine("Registro agregado.");
        }

        // el programa permite mostrar el total de registros
        static void MostrarTotal()
        {
            Console.WriteLine($"Total de registros: {lista.Count}");

            foreach (var p in lista)
            {
                Console.WriteLine($"{p.Id} - {p.Nombre} - {p.Edad}");
            }
        }
        // el programa permite eliminar registros por ID
        static void Eliminar()
        {
            Console.Write("Ingresa el ID a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            var persona = lista.Find(p => p.Id == id);

            if (persona != null)
            {
                lista.Remove(persona);
                Console.WriteLine("Registro eliminado.");
            }
            else
            {
                Console.WriteLine("No encontrado.");
            }
        }
        // el programa permite guardar los registros en un archivo de texto
        static void GuardarArchivo()
        {
            StreamWriter sw = new StreamWriter(ruta);

            foreach (var p in lista)
            {
                sw.WriteLine($"{p.Id},{p.Nombre},{p.Edad}");
            }

            sw.Close();
            Console.WriteLine("Archivo actualizado.");
        }

        // el programa permite cargar los registros desde un archivo de texto al iniciar
        static void CargarArchivo()
        {
            if (File.Exists(ruta))
            {
                string[] lineas = File.ReadAllLines(ruta);

                foreach (var linea in lineas)
                {
                    string[] datos = linea.Split(',');

                    lista.Add(new persona(
                        int.Parse(datos[0]),
                        datos[1],
                        int.Parse(datos[2])
                    ));
                }
            }
        }
    }
}
