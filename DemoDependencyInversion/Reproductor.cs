using System;
using System.Collections.Generic;
using System.Text;

namespace DemoDependencyInversion
{
    public class Reproductor
    {
        private readonly IServicioMusica _servicio;

        public Reproductor(IServicioMusica servicio)
        {
            _servicio = servicio;
        }

        public void Sonar(string cancion)
        {
            _servicio.ObtenerCancion(cancion);
        }
    }
}