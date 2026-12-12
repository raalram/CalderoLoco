namespace CalderoLoco
{
    public class Pila<T>
    {
        private Nodo<T>? cima;//guarda una referencia al nodo cima de la pila)
        private int contador;

        //constructor
        public Pila()
        {
            cima=null;
            contador=0;
        }

        //Apilar dato
        public void Apilar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato); //creo un nuevo nodo que contiene el dato que pasamos como parámetro

            nuevo.Siguiente = cima;// nuestro nodo insertado apunta a la cima de la pil
            cima = nuevo; //actualizamos la cima para que apunte a nuestro nodo

            contador++;//incrementamos el contador
        }

        //Desapilar dato
        public T Desapilar()
        {
            if(cima==null)
            {
                throw new InvalidOperationException("La pila está vacía");
            }
            T dato= cima.Dato; //guardo el dato de la cima en una variable
            cima=cima.Siguiente; //apuntamos al siguiente nodo
            contador --;//actualizamos el contador con u elemento menos
            return dato;//devolvemos el valor de la variable dato (la acción de la cima que habíamos guardado)
        }

        //Ver cima
        public T VerCima()
        {
            if(cima==null)
            {
                throw new InvalidOperationException("La pila está vacía");
            }
            return cima.Dato;
        }

        //Comprobamos si la pila está vacía
        public bool EstaVacia()
        {
            return cima==null;
        }
    }
}