namespace CalderoLoco
{
    public class Juego
    {
        //variables
        public ListaSimple<Ingrediente> Inventario;//almacenará ingredientes en la lista
        public ListaSimple<Ingrediente> Suelo { get; }
        private Pila<Accion> historial;//almacenará acciones en la pila
        private Cola<Evento> eventos;//almacenará eventos en la cola


        private bool clientePresente;
        private bool pedidoActivo;
        private bool platoPreparado;
        private bool platoServido;
        private bool recetaCorrecta;
        public bool PartidaTerminada { get; private set; }

        private int pedidoActual = 1;
        private string cliente = "";
        private string plato = "";
        private string receta = "";
        public int PedidosCorrectos { get; private set; }
        // Solo programamos el siguiente cliente cuando acaba el pedido anterior.
        public void ProgramarPedidoActual()
        {
            switch (pedidoActual)
            {
                case 1:
                    cliente = "Dragon hambriento";
                    plato = "Sopa de dragon";
                    receta = "[1] Escamas de dragon, [2] Lava de volcan, [3] Setas de fuego";
                    break;
                case 2:
                    cliente = "Bruja sonriente";
                    plato = "Filete encantado";
                    receta = "[4] Filete de vaca loca, [5] Salsa de tomates bravos, [6] Patatas hambrientas";
                    break;
                case 3:
                    cliente = "Marciano aventurero";
                    plato = "Tarta de planetas";
                    receta = "[7] Harina lunar, [8] Azucar estelar, [9] Caramelo de unicornio";
                    break;
                case 4:
                    cliente = "Serpiente encantada";
                    plato = "Sorbete de serpiente";
                    receta = "[10] Lagrimas de cocodrilo, [11] Limon dulce, [12] Baba de caracol";
                    break;
                default:
                    throw new InvalidOperationException("No quedan pedidos.");
            }
            ProgramarEvento(new Evento(TipoEvento.LlegadaCliente, cliente));
            ProgramarEvento(new Evento(TipoEvento.PedidoPocion, plato));
        }

        //constructor
        public Juego()
        {
            Inventario = new ListaSimple<Ingrediente>();
            Suelo = new ListaSimple<Ingrediente>();
            historial = new Pila<Accion>();
            eventos = new Cola<Evento>();
        }

        // Añadir ingredientes al suelo al crear la partida
        public void AñadirIngredienteInicial(Ingrediente ingrediente)
        {
            Suelo.Insertar(ingrediente);
        }

        //método Recoger
        public bool Recoger(Ingrediente ingrediente) //el método recibe por parámetro un objeto de tipo Ingrediente
        {
            ComprobarPuedeCambiarIngredientes();

            if (Suelo.Borrar(ingrediente)) 
            {
                //eliminamos el ingrediente del suelo al comprobar Borrar
                Inventario.Insertar(ingrediente);//insertamos el ingrediente en el inventario

                //creamos un objeto "Accion" que indica la acción que se ha realizado (recoger) y el ingrediente recogido
                Accion accion = new Accion(
                    TipoAccion.Recoger,
                    ingrediente
                );

                historial.Apilar(accion);//agregamos la acción a la pila
                return true;
            }
            return false;
        }

        //método Soltar
        public bool Soltar(Ingrediente ingrediente)//el método recibe por parámetro un objeto de tipo Ingrediente
        {
            ComprobarPuedeCambiarIngredientes();

            if (Inventario.Borrar(ingrediente)) //si el ingrediente está en el inventario
            {
                Suelo.Insertar(ingrediente);
                //quitamos el ingrediente del inventario al comprobar Borrar

                //creamos un objeto "Accion" que indica la acción que se ha realizado (soltar) y el ingrediente soltado
                Accion accion = new Accion(
                    TipoAccion.Soltar,
                    ingrediente
                );

                historial.Apilar(accion);//agregamos la acción a la pila
                return true;
            }
            return false;
        }

        //método Deshacer.
        public bool Deshacer()
        {
            ComprobarPuedeCambiarIngredientes();

            if (historial.EstaVacia())
            {
                return false;
            }

            // Consultamos antes de retirar: si falla el movimiento, conservamos la acción.
            Accion ultimaAccion = historial.VerCima();

            if (ultimaAccion.Tipo == TipoAccion.Recoger) //si la última acción es recoger
            {
                if (!Inventario.Borrar(ultimaAccion.Ingrediente)) //la borramos del inventario
                    throw new InvalidOperationException("No se puede deshacer: el ingrediente ya no está en el inventario.");
                Suelo.Insertar(ultimaAccion.Ingrediente);
            }
            else if (ultimaAccion.Tipo == TipoAccion.Soltar) //si la última acción es soltar
            {
                if (!Suelo.Borrar(ultimaAccion.Ingrediente))
                    throw new InvalidOperationException("No se puede deshacer: el ingrediente ya no está en el suelo.");
                Inventario.Insertar(ultimaAccion.Ingrediente); //la insertamos en el inventario
            }
            else
            {
                throw new InvalidOperationException("La acción registrada no se puede deshacer.");
            }

            historial.Desapilar();//recuperamos la última acción realizada y la retiramos de la pila
            return true;
        }

        // La opción explícita del menú ejecuta el movimiento y lo registra una sola vez.
        public bool RegistrarAccion(TipoAccion tipo, Ingrediente ingrediente)
        {
            switch (tipo)
            {
                case TipoAccion.Recoger:
                    return Recoger(ingrediente);
                case TipoAccion.Soltar:
                    return Soltar(ingrediente);
                default:
                    throw new InvalidOperationException("Tipo de acción no válido.");
            }
        }
        // Una vez preparado el plato, ya no podemos cambiar sus ingredientes.
        private void ComprobarPuedeCambiarIngredientes()
        {
            if (PartidaTerminada)
                throw new InvalidOperationException("La partida ha terminado.");

            if (platoPreparado)
            {
                throw new InvalidOperationException("El plato ya esta preparado. No puedes cambiar los ingredientes.");
            }
        }

        public string PrepararPlato()
        {
            ComprobarPuedeCambiarIngredientes();
            if (!pedidoActivo)
            {
                throw new InvalidOperationException("Primero debe llegar el cliente y hacer su pedido.");
            }

            // Los ingredientes de cada receta tienen tres Id consecutivos:
            // pedido 1: 1,2,3; pedido 2: 4,5,6; pedido 3: 7,8,9; pedido 4: 10,11,12.
            int primerId = (pedidoActual - 1) * 3 + 1; //fórmula para calcular el primer Id (2º y 3º se calculan sumando)
            bool tienePrimero = false;
            bool tieneSegundo = false;
            bool tieneTercero = false;
            foreach (Ingrediente ingrediente in Inventario.Mostrar())
            {
                if (ingrediente.Id == primerId) tienePrimero = true;
                else if (ingrediente.Id == primerId + 1) tieneSegundo = true;
                else if (ingrediente.Id == primerId + 2) tieneTercero = true;
            }
            recetaCorrecta = Inventario.Cantidad() == 3 && tienePrimero && tieneSegundo && tieneTercero;
            // Cocinar consume los ingredientes
            while (Inventario.Cantidad() > 0)
            {
                Inventario.Borrar(Inventario.Obtener(0));
            }
            while (!historial.EstaVacia())
            {
                historial.Desapilar();
            }

            platoPreparado = true;
            eventos.Encolar(new Evento(TipoEvento.ServirPocion, plato));
            return "Has preparado: " + plato + ". Usa la opcion 7 para servir y pulsa otra vez 7 para la valoracion.";
        }

        //cola de eventos (FIFO)

        public void ProgramarEvento(Evento evento) //añade un evento a la cola
        {
            eventos.Encolar(evento);
        }

        public Evento SiguienteEvento()
        {
            if (eventos.EstaVacia())
            {
                throw new InvalidOperationException(
                    "No hay eventos pendientes."
                );
            }

            return eventos.VerPrimero();
        }

        public string ProcesarEvento() //procesa los eventos para decidir qué hacer con ellos
        {
            if (eventos.EstaVacia()) //si la cola está vacía
            {
                throw new InvalidOperationException(
                    "No hay eventos pendientes."
                );
            }

            if (PartidaTerminada)
            {
                throw new InvalidOperationException("La partida ha terminado.");
            }

            // Comprobamos antes de retirar el evento.
            Evento siguiente = eventos.VerPrimero();
            switch (siguiente.Tipo)
            {
                case TipoEvento.LlegadaCliente:
                    clientePresente = true;
                    eventos.Desencolar();
                    return "Ha llegado un cliente: " + siguiente.Descripcion;

                case TipoEvento.PedidoPocion:
                    if (!clientePresente)
                        throw new InvalidOperationException("El cliente aun no ha llegado.");
                    pedidoActivo = true;
                    eventos.Desencolar();
                    return cliente + " pide: " + plato + ". Receta: " + receta + ". Recoge solo esos tres ingredientes y usa la opcion 8 para cocinar.";

                case TipoEvento.ServirPocion:
                    if (!platoPreparado || !pedidoActivo)
                        throw new InvalidOperationException("Primero debes preparar el plato pedido.");
                    platoServido = true;
                    eventos.Desencolar();
                    eventos.Encolar(new Evento(TipoEvento.ValoracionCliente, cliente + " prueba: " + plato));
                    return "Sirves " + plato + " a " + cliente + ". Usa la opcion 7 para conocer su valoracion.";

                case TipoEvento.ValoracionCliente:
                    if (!platoServido)
                        throw new InvalidOperationException("Primero debes servir el plato.");
                    eventos.Desencolar();
                    pedidoActivo = false;
                    if (!recetaCorrecta)
                    {
                        PartidaTerminada = true;
                        return "-¡¡Puaj!!¡Qué asco de comida!. Este plato está malísimo-. El restaurante cierra. Has perdido.";
                    }

                    PedidosCorrectos++;
                    if (PedidosCorrectos == 4)
                    {
                        PartidaTerminada = true;
                        return "- ¡¡Buenísimo!!Cómo se nota que tu padre fue un gran maestro.-¡Has ganado! El restaurante permanece abierto.";
                    }

                    pedidoActual++;
                    clientePresente = false;
                    platoPreparado = false;
                    platoServido = false;
                    recetaCorrecta = false;
                    ProgramarPedidoActual();
                    return "¡Pedido correcto! Llevas " + PedidosCorrectos + "/4. Usa la opcion 7 para que llegue el siguiente cliente y otra vez para su pedido.";
                default:
                    return "Evento desconocido.";
            }
        }



    }
}