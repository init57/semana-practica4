using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDeclases
{
    public class Nodo
    {
        public Canciones dato;
        public Nodo siguiente;
        public Nodo anterior;

        public Nodo()
        {
            siguiente = null;
            anterior = null;
        }
    }
}
