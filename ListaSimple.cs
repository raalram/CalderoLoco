using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public class ListaSimple<T>
    {
        private Nodo<T>? cabeza;//guarda una referencia a un nodo (el nodo cabeza de la lista)
        private int contador;

        //Constructor
        public ListaSimple() 
        {
            cabeza = null;
            contador = 0;
        }

        //Consultar cantidad de elementos guardados en la lista
        public int Cantidad()
        {
            return contador;
        }

        // Obtener un dato por su posicion, empezando en cero.
        public T Obtener(int posicion)
        {
            if (posicion < 0 || posicion >= contador)
            {
                throw new ArgumentOutOfRangeException(nameof(posicion));
            }

            Nodo<T> actual = cabeza!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }

            return actual.Dato;
        }

        //Insertar dato
        public void Insertar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato); //creo un nuevo nodo que contiene el dato que pasamos como parámetro

            nuevo.Siguiente = cabeza;// nuestro nodo insertado apunta a la cabeza que es null
            cabeza = nuevo; //actualizamos la cabeza para que apunte a nuestro nodo

            contador++;//incrementamos el contador
        }

        //Eliminar dato
        public bool Borrar(T elemento)
        {
            // Caso 1: la lista está vacía
            if (cabeza == null)
            {
                return false;
            }

            // Caso 2: el elemento está en la cabeza
            if (EqualityComparer<T>.Default.Equals(cabeza.Dato, elemento))
            {
                cabeza = cabeza.Siguiente; //cambiamos la referencia de la cabeza al siguiente nodo
                contador--;
                return true;
            }

            // Caso 3: buscar el elemento en el resto de la lista
            Nodo<T> actual = cabeza;//creamos un nodo que referencia también a la cabeza

            while (actual.Siguiente != null &&
                   !EqualityComparer<T>.Default.Equals(actual.Siguiente.Dato, elemento)) //mientras el nodo siguiente al creado no sea nulo 
            {                                                                           //no sea igual al elemento a borrar
                actual = actual.Siguiente; //pasamos al siguiente nodo
            }

            // Si encontramos el elemento, lo eliminamos
            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;//conectamos el nodo anterior con el posterior saltando el que queremos borrar
                contador--;
                return true;
            }

            return false;// Si no encontramos el elemento, devolvemos false
        }

        //Buscar ingrediente
        public bool Buscar(T dato)
        {
            Nodo<T>? actual = cabeza; //creamos un nodo que referencia también a la cabeza

            while (actual != null) //mientras el nodo creado no sea nulo
            {
                if (EqualityComparer<T>.Default.Equals(actual.Dato, dato)) //si el dato introducido es igual al dato del nodo creado previamente
                {
                    return true;
                }

                actual = actual.Siguiente;//pasamos al siguiente nodo
            }
            return false;
        }

        //Mostrar la lista de ingredientes
        // Devuelve cada dato sin imprimir y sin crear otra lista.
        public IEnumerable<T> Mostrar()
        {
            Nodo<T>? actual = cabeza;//creamos un nodo que referencia también a la cabeza

            while (actual != null) //mientras el nodo creado no sea nulo
            {
                yield return actual.Dato; //devolvemos el dato del nodo creado
                actual = actual.Siguiente; //pasamos al siguiente nodo
            }
        }
    }
}