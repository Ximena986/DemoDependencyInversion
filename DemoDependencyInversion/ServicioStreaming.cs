using System;
using System.Collections.Generic;
using System.Text;

namespace DemoDependencyInversion
{
    public class ServicioStreaming : IServicioMusica
    {
        public void ObtenerCancion(string nombre)
        {
            Console.WriteLine($"[Streaming]: Descargando y reproduciendo la canción '{nombre}'.");
        }
    }
}