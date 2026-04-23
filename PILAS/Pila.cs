using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PILAS
{
    internal class Pila
    {
        Nodo cima = null;
        int cant = 0;


        //agregar a pila
        public void Push(string nombre)
        {
            Nodo nuevo = new Nodo();
            nuevo.Nombre = nombre;

            nuevo.Siguiente = cima;
            cima = nuevo;
            cant++;
        }

        //mostrar pila
        public void mostrar(ListBox l)
        {
            Nodo actual = cima;

            while (actual != null)
            {
                l.Items.Add(actual.Nombre);
                actual = actual.Siguiente;
            }
        }

        //desapilar la cima y mostrar
        public string Pop()
        {
            if (cima != null)
            {
                string nom = cima.Nombre;
                cima = cima.Siguiente;
                cant--;
                return nom;
            }
            return null;
        }


        //Mostrar cima
        public string Peek()
        {
            if (cima != null)
            {
                string nom = cima.Nombre;
                return nom;
            }
            else return null;
        }

        //Contar elementos
        public int Count()
        {
            return cant;
        }

        //Limpiar elementos
        public void Clear()
        {
            cima = null;
            cant = 0;
        }

    }
}
