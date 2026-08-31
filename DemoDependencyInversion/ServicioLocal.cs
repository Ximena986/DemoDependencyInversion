using System;
using System.Collections.Generic;
using System.Text;

namespace DemoDependencyInversion
{
    public class ServicioLocal : IServicioMusica
    {
        public void ObtenerCancion(string nombre)
        {
            Console.WriteLine($"[Archivo Local]: Leyendo archivo MP3 de la memoria para '{nombre}'.");
        }
    }
}