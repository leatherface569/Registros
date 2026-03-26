using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registros.Clases
{
    // esta es la clase persona que se va a usar para crear objetos de tipo persona y manejar sus propiedades
    internal class persona
    {
        // aqui define las propiedades de cada persona, como su id, nombre y edad y eso
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public persona(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }
    }
}
