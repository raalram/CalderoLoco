namespace CalderoLoco
{
    public class Cola<T>
    {
        private Nodo<T>? frente;//guarda una referencia al primer nodo de la cola
        private Nodo<T>? final;//guarda una referencia al último nodo de la cola
        private int contador;

        //constructor
        public Cola()
        {
            frente=null;
            final=null;
            contador=0;
        }

        //Encolar
        public void Encolar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato); //creo un nuevo nodo que contiene el dato que pasamos como parámetro

            if(frente==null) //si la cola está vacía apuntamos con ambos nodos al elemento nuevo
            {
                frente=nuevo;
                final=nuevo;
            } 
            else //si la cola no está vacía hacemos que el último nodo apunte al nuevo y referenciamos el nuevo elemento como último
            {
                final!.Siguiente=nuevo;
                final = nuevo;
            }   
            contador++;//incrementamos el contador
        }

        //Desencolar
        public T Desencolar()
        {
            if(frente==null) //si la cola está vacía 
            {
                throw new InvalidOperationException("La cola está vacía");
            }
            T dato= frente.Dato; //guardamos el dato del primer nodo en la variable "dato"
            frente=frente.Siguiente;//movemos el frente al nodo siguiente al que estaba el primero
            if(frente==null)
            {
                final=null;
            }
            contador --;
            return dato;
        }

        //Ver el primero
        public T VerPrimero()
        {
            if (frente == null) //si el primer nodo es nulo
            {
                throw new InvalidOperationException("La cola está vacía");
            }
            return frente.Dato; //devolvemos el dato almacenado en el primer nodo
        }

        //comprobamos si la cola está vacía
        public bool EstaVacia()
        {
            return frente == null;
        }
    }
}
