using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public  class NodoDialogo
    {
        public string Id;//identificador del nodo
        public string? Opcion; //lo que elige el jugador para llegar al nodo
        public string Texto; // lo que dice el personaje
        public List<NodoDialogo> Hijos;// las respuestas posibles (hijos)

        public NodoDialogo(string id, string? opcion, string texto)
        {
            Id = id;
            Opcion = opcion;
            Texto = texto;
            Hijos = new List<NodoDialogo>();
        }

        // Grado del nodo = número de hijos
        public int Grado => Hijos.Count;

        // Hoja = nodo sin hijos = un FINAL de la conversación
        public bool EsFinal => Hijos.Count == 0;


        //Añadir una opción de diálogo al nodo actual y devolver el nuevo nodo creado
        public NodoDialogo AgregarOpcion(string id, string opcion, string texto)
        {
            NodoDialogo nuevoNodo = new NodoDialogo(id, opcion, texto);
            Hijos.Add(nuevoNodo);
            return nuevoNodo;
        }
    }
}
