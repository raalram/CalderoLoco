using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public class CatalogoABB
    {
        private NodoABB? raiz;
    
        public int Cantidad { get; private set; }
    
        // PASO 1 · INSERTAR
        public bool Insertar(Ingrediente obj)
        {
            if (raiz == null)
            {
                raiz = new NodoABB(obj);
                Cantidad++;
                return true;
            }
    
            var actual = raiz;
            while (true)
            {
                if (obj.Id == actual.Clave) return false;      // la clave ya existe
    
                if (obj.Id < actual.Clave)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new NodoABB(obj);
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new NodoABB(obj);
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Derecho;
                }
            }
        }
    
        // PASO 2 · BUSCAR
        public Ingrediente? Buscar(int id, out int comparaciones)
        {
            comparaciones = 0;
            var actual = raiz;
            while (actual != null)
            {
                comparaciones++;
                if (id == actual.Clave) return actual.Dato;
                actual = id < actual.Clave ? actual.Izquierdo : actual.Derecho;
            }
            return null;
        }
    
        // PASO 3 · Recorrido INORDEN: izquierdo, raíz, derecho
        public List<Ingrediente> Inorden()
        {
            var resultado = new List<Ingrediente>();
            Inorden(raiz, resultado);
            return resultado;
        }
    
        private void Inorden(NodoABB? nodo, List<Ingrediente> resultado)
        {
            if (nodo == null) return;
            Inorden(nodo.Izquierdo, resultado);
            resultado.Add(nodo.Dato);
            Inorden(nodo.Derecho, resultado);
        }
    
        // PASO 4 · ALTURA (árbol vacío = -1, solo la raíz = 0)
        public int Altura()
        {
            return Altura(raiz);
        }
    
        private int Altura(NodoABB? nodo)
        {
            if (nodo == null) return -1;
            return 1 + Math.Max(Altura(nodo.Izquierdo), Altura(nodo.Derecho));
        }
    
        // PASO 5 · ELIMINAR
        public bool Eliminar(int id)
        {
            int antes = Cantidad;
            raiz = Eliminar(raiz, id);
            return Cantidad < antes;
        }
    
        private NodoABB? Eliminar(NodoABB? nodo, int id)
        {
            if (nodo == null) return null;                       // no está
    
            if (id < nodo.Clave)
            {
                nodo.Izquierdo = Eliminar(nodo.Izquierdo, id);
                return nodo;
            }
            if (id > nodo.Clave)
            {
                nodo.Derecho = Eliminar(nodo.Derecho, id);
                return nodo;
            }
    
            // Caso 1 y 2: sin hijos o con un hijo -> el padre se queda con el hijo (o null)
            if (nodo.Izquierdo == null) { Cantidad--; return nodo.Derecho; }
            if (nodo.Derecho == null)   { Cantidad--; return nodo.Izquierdo; }
    
            // Caso 3: dos hijos -> lo sustituye el predecesor (el mayor del subárbol izquierdo)
            var predecesor = nodo.Izquierdo;
            while (predecesor.Derecho != null)
                predecesor = predecesor.Derecho;
    
            nodo.Dato = predecesor.Dato;
            nodo.Izquierdo = Eliminar(nodo.Izquierdo, predecesor.Clave);
            return nodo;
        }
    
        // Dibujo del árbol girado 90°: la raíz a la izquierda, los mayores arriba
        public string Dibujar()
        {
            StringBuilder texto = new StringBuilder();
            Dibujar(raiz, 0, texto);
            return texto.ToString();
        }
    
        private void Dibujar(NodoABB? nodo, int nivel, StringBuilder texto)
        {
            if (nodo == null) return;
            Dibujar(nodo.Derecho, nivel + 1, texto);
            texto.AppendLine("  " + new string(' ', nivel * 6) + nodo.Clave);
            Dibujar(nodo.Izquierdo, nivel + 1, texto);
        }
    }
}
