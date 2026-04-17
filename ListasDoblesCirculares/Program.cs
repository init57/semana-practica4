using BibliotecaDeclases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasDoblesCirculares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            listaDoble lista=new listaDoble();
            Canciones c =new Canciones("My girl",2026,"Nirvana","UMPLUDDGE");
            Canciones d = new Canciones("tres", 2026, "libido", "libido");

            lista.IngresarFin(c);
            lista.Mostrar();

            lista.IngresarInicio(d);
            lista.Mostrar();
            lista.Buscar("libido");
        }
    }
}
