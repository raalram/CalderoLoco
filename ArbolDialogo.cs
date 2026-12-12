using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public  class ArbolDialogo
    {
        public NodoDialogo ? Raiz { get; } //premite referencia nula

        public ArbolDialogo(NodoDialogo? raiz) //admite una raíz nula
        {
            Raiz = raiz;
        }

                                    //-----RECORRIDOS DEL ÁRBOL-----//
         
        //1.- Recorrido en PREORDEN: 1º la raiz y después cada hijo, de izquierda a derecha. Devuelve el guión completo del diálogo para mostrarlo desde Program.
        public string Preorden()
        {
            //comprobamos si la raíz existe
            if (Raiz == null)
            {
                return string.Empty;
            }
            StringBuilder texto = new StringBuilder();
            Preorden(Raiz, 0, texto);
            return texto.ToString();
        }
        private void Preorden(NodoDialogo nodo, int nivel, StringBuilder texto)
        {
            // Para que se vea la jerarquía: sangría de 4 espacios por nivel:
            string sangria = new string(' ', nivel * 4);
            string opcion = nodo.Opcion == null ? "" : $"[{nodo.Opcion}] → ";
            string fin = nodo.EsFinal ? "   (FIN)" : "";
            texto.AppendLine($"  {sangria}{nodo.Id}: {opcion}«{nodo.Texto}»{fin}");

            // Llama a Preorden para cada hijo, con nivel + 1.
            foreach (NodoDialogo hijo in nodo.Hijos)
            {
                Preorden(hijo, nivel + 1, texto);
            }
        }

        // 2.-Recorrido en POSTORDEN: primero cada hijo y después el nodo actual. Devuelve el guión completo del diálogo para mostrarlo desde Program.
        public string Postorden()
        {
            if (Raiz == null)
            {
                return string.Empty;
            }

            StringBuilder texto = new StringBuilder();
            Postorden(Raiz, texto);
            return texto.ToString();
        }
        private void Postorden(NodoDialogo nodo, StringBuilder texto)
        {
            foreach (NodoDialogo hijo in nodo.Hijos)
            {
                Postorden(hijo, texto);
            }

            // Añadimos el padre después de recorrer todos sus hijos.
            texto.AppendLine(nodo.Id + ": " + nodo.Texto);
        }

        // 3.- Recorrido por NIVELES: primero la raíz, después todos los hijos de la raíz, después todos los nietos, etc.
        public IEnumerable<NodoDialogo> PorNiveles()
        {
            //comprobamos si la raíz existe
            if (Raiz == null)
            {
                yield break;
            }
            // Usamos una cola
            Cola<NodoDialogo> cola = new Cola<NodoDialogo>();
            cola.Encolar(Raiz);
            while (!cola.EstaVacia())
            {
                NodoDialogo nodo = cola.Desencolar();
                yield return nodo;
                foreach (NodoDialogo hijo in nodo.Hijos)
                {
                    cola.Encolar(hijo);
                }
            }
        }

                                    //-----ESTADÍSTICAS DEL ÁRBOL-----//
        
        //a.- Contar todos los nodos (todas las frases)
        public int ContarNodos()
        {
            //comprobamos si la raíz existe
            if (Raiz == null)
            {
                return 0;
            }
            return ContarNodos(Raiz);
        }

        private int ContarNodos(NodoDialogo nodo)
        {
            // Este nodo cuenta 1, más los nodos de cada uno de sus subárboles.
            int contador = 1;
            foreach (NodoDialogo hijo in nodo.Hijos)
            {
                contador += ContarNodos(hijo);
            }
            return contador;
        }

        //b.- Contar hojas (los nodos finales)
        public int ContarFinales()
        {
            //comprobamos si la raíz existe
            if (Raiz == null)
            {
                return 0;
            }
            return ContarFinales(Raiz);
        }

        private int ContarFinales(NodoDialogo nodo)
        {
            // Si el nodo EsFinal (es una hoja), cuenta 1. Si no, suma los finales de cada hijo.
            if (nodo.EsFinal)
            {
                return 1;
            }
            int contador = 0;
            foreach (NodoDialogo hijo in nodo.Hijos)
            {
                contador += ContarFinales(hijo);
            }
            return contador;
        }

        // Altura del árbol: número de aristas del camino más largo desde la raíz hasta una hoja.
        public int Altura()
        {
            //comprobamos si la raíz existe
            if (Raiz == null)
            {
                return -1;
            }
            return Altura(Raiz);
        }

        private int Altura(NodoDialogo nodo)
        {
            // Altura de una hoja = 0.
            // Altura de un nodo = 1 + la MAYOR altura de sus hijos (usa Math.Max para comparar y quedarse con el valor mayor).
            if (nodo.EsFinal)
            {
                return 0;
            }
            int alturaMaxima = 0;
            foreach (NodoDialogo hijo in nodo.Hijos)
            {
                alturaMaxima = Math.Max(alturaMaxima, Altura(hijo));
            }
            return 1 + alturaMaxima;
        }

        
    }
}
