using System;
using System.Collections.Generic;
using System.Text;

namespace DemoDependencyInversion
{
    public interface IServicioMusica
    {
        void ObtenerCancion(string nombre);
    }
}