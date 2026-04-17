using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDeclases
{
    public class listaDoble
    {
        public Nodo primero;
            
        public void IngresarFin(Canciones x)
        {
            Nodo nuevo=new Nodo();
            nuevo.dato = x;

            if(primero==null)
            {
                primero = nuevo;

            }
            else
            {
                Nodo ultimo = primero.anterior;

                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                nuevo.siguiente = primero;
                primero.anterior = nuevo;
            }
        }
        public void IngresarInicio(Canciones y)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = y;

            if (primero == null)
            {
                primero = nuevo;
                primero.siguiente = primero;
                primero.anterior = primero;
            }
            else
            {
                Nodo ultimo = primero.anterior;

                nuevo.siguiente = primero;
                nuevo.anterior = ultimo;

                primero.anterior = nuevo;
                nuevo.siguiente = ultimo;

                primero = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodo temp=primero;
            do
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;

            } while (temp != null);
        }
        public void Buscar(string artista)
        {
            Nodo temp = primero;
            do
            {
                if (temp.dato.Artista == artista)
                {
                    Console.WriteLine($"dato encontrado: {temp.dato}");
                }
                temp = temp.siguiente;

            } while (temp != primero);
            
            
        }
       
    }
}
