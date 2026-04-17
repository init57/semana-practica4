using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDeclases
{
    public class Canciones
    {
        public string Nombre;
        public int Año;
        public string Artista;
        public string Albun;

        public Canciones(string nombre,int año,string artista,string albun)
        {
            Nombre = nombre;
            Año = año;
            Artista = artista;
            Albun = albun;
        }
        public override string ToString()
        {
            return $"Cancion: {Nombre} || Año:{Año} || Artista: {Artista} || Albun: {Albun}";
        }

    }
}
