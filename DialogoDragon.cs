using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public class DialogoDragon
    {
        // Método estático para crear el árbol de diálogo del dragón
        public static ArbolDialogo CrearDialogo()
        {
            //creamos el nodo raíz
            var a = new NodoDialogo("A", null, "¡Estoy hambriento!");

            

            //agregamos los nodos hijos
            a.AgregarOpcion("B", "Está cerrado", "¡Maldita sea! tu padre trataba mejor a los clientes");

            var b=a.AgregarOpcion("C", "Adelante, está abierto", "¡Qué bien! ¿Qué hay de comer?");
            b.AgregarOpcion("D", "Sopa de dragón", "¡Qué buena! ¡Mi favorita! Sírvame un plato bien grande");
            b.AgregarOpcion("E", "Filete encantado", "¡Noooooo! eso es comida de brujas");
            b.AgregarOpcion("F", "Tarta de planetas", "¡Qué asco! demasiado contundente");
            b.AgregarOpcion("G", "Sorbete de serpiente", "¿Acaso quieres envenenarme?");

            var c=a.AgregarOpcion("H", "Solo hay bebidas", "¡Maldita sea! En fin ¿y qué me puedes ofrecer?");
            c.AgregarOpcion("I", "Agua de manantial", "¡Qué asco! ¡No puedo beber agua!");
            c.AgregarOpcion("J", "Zumo de fruta", "¡Qué bien! ¡Me encanta el zumo de fruta!");
            var d= c.AgregarOpcion("K", "Cerveza de dragón", "¿Me quieres emborrachar");
            d.AgregarOpcion("L", "No, es sin alcohol", "¡Entonces la probaré!");
            d.AgregarOpcion("M", "Sí, tiene mucho alcohol", "¡Entonces ni loco!");

            return new ArbolDialogo(a);

        } 
    }
}
