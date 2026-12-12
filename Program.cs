using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    internal class Program
    {
        static Juego CrearPartida(CatalogoABB catalogo)
        {
            Juego juego = new Juego();

            // Creamos los ingredientes
            Ingrediente escamas = new Ingrediente(1, "Escamas de dragón", "Escamas mágicas", 100);
            Ingrediente polvo = new Ingrediente( 2, "Lava de volcán", "Lava siempre incandescente", 150);
            Ingrediente seta = new Ingrediente( 3, "Setas de fuego", "Setas de veneno picante", 80);
            Ingrediente filete = new Ingrediente(4, "Filete de vaca loca", "Dosis de locura", 200);
            Ingrediente salsa = new Ingrediente(5, "Salsa de tomates bravos", "Salsa picante enérgica", 60);
            Ingrediente patatas = new Ingrediente(6, "Patatas hambrientas", "Patatas que nunca sacian", 120);
            Ingrediente harina = new Ingrediente(7, "Harina lunar", "Espesa", 50);
            Ingrediente azucar = new Ingrediente(8, "Azúcar estelar", "Dulce de otra galaxia", 80);
            Ingrediente caramelo = new Ingrediente(9, "Caramelo de unicornio", "Sabor a arcoiris", 100);
            Ingrediente lagrimas = new Ingrediente(10, "Lágrimas de cocodrilo", "Para no parar de llorar", 70);
            Ingrediente limon = new Ingrediente(11, "Limón dulce", "Sabor agridulce", 40);
            Ingrediente baba = new Ingrediente(12, "Baba de caracol", "Muy espumosa", 60);

            // Colocamos los ingredientes en el suelo
            juego.Suelo.Insertar(escamas);
            juego.Suelo.Insertar(polvo);
            juego.Suelo.Insertar(seta);
            juego.Suelo.Insertar(filete);
            juego.Suelo.Insertar(salsa);
            juego.Suelo.Insertar(patatas);
            juego.Suelo.Insertar(harina);
            juego.Suelo.Insertar(azucar);
            juego.Suelo.Insertar(caramelo);
            juego.Suelo.Insertar(lagrimas);
            juego.Suelo.Insertar(limon);
            juego.Suelo.Insertar(baba);

            //guardamos los ingredientes en el catálogo. Los guardamos de forma "desordenada" para que el ABB los ordene por id.
            catalogo.Insertar(patatas);  // 6: raíz
            catalogo.Insertar(seta);     // 3
            catalogo.Insertar(caramelo); // 9
            catalogo.Insertar(escamas);  // 1
            catalogo.Insertar(filete);   // 4
            catalogo.Insertar(harina);  // 7
            catalogo.Insertar(limon);   // 11
            catalogo.Insertar(polvo);   // 2
            catalogo.Insertar(salsa);   // 5
            catalogo.Insertar(azucar);  // 8
            catalogo.Insertar(lagrimas);// 10
            catalogo.Insertar(baba);    // 12

            juego.ProgramarPedidoActual();

            return juego;
        }

        static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string? linea = Console.ReadLine();

                if (linea == null) return 0;

                if (int.TryParse(linea, out int numero))
                    return numero;

                Console.WriteLine("Escribe un número.");
            }
        }

        static void Mostrar(string titulo, ListaSimple<Ingrediente> ingredientes)
        {
            Console.WriteLine(titulo);
            if (ingredientes.Cantidad() == 0)
            {
                Console.WriteLine("No hay ingredientes en esta lista.");
                return;
            }
            foreach (Ingrediente ingrediente in ingredientes.Mostrar())
            {
                Console.WriteLine(ingrediente);
            }
        }

        // Buscamos el objeto que ya esta guardado en nuestra lista.
        static Ingrediente? BuscarIngrediente(ListaSimple<Ingrediente> ingredientes, int id)
        {
            foreach (Ingrediente ingrediente in ingredientes.Mostrar())
            {
                if (ingrediente.Id == id)
                {
                    return ingrediente;
                }
            }
            return null;
        }

        // Recoger y soltar registran el movimiento una sola vez en la pila.
        static void MoverIngrediente(Juego juego, TipoAccion tipo)
        {
            ListaSimple<Ingrediente> origen;
            if (tipo == TipoAccion.Recoger)
                origen = juego.Suelo;
            else
                origen = juego.Inventario;

            if (origen.Cantidad() == 0)
            {
                Console.WriteLine(tipo == TipoAccion.Recoger
                    ? "No hay ingredientes en el suelo para recoger."
                    : "No puedes soltar: el inventario está vacío.");
                return;
            }

            Mostrar("Ingredientes disponibles:", origen);
            int id = LeerEntero("Id del ingrediente (0 para cancelar): ");
            if (id == 0) return;
            Ingrediente? ingrediente = BuscarIngrediente(origen, id);
            if (ingrediente == null)
            {
                Console.WriteLine("No se ha encontrado ese ingrediente en la lista de origen.");
                return;
            }

            if (!juego.RegistrarAccion(tipo, ingrediente))
            {
                Console.WriteLine("No se ha podido realizar el movimiento. No se ha registrado ninguna acción.");
                return;
            }

            if (tipo == TipoAccion.Recoger)
                Console.WriteLine("Has recogido: " + ingrediente.Nombre);
            else
                Console.WriteLine("Has soltado: " + ingrediente.Nombre + ". Vuelve al suelo.");
            Console.WriteLine("Acción registrada: " + tipo + ": " + ingrediente.Nombre);
        }

        static void MostrarDialogo(ArbolDialogo arbol)
        {
            while (true)
            {
                Console.WriteLine("Árbol de diálogo: 1. Conversar | 2. Recorrido del árbol en preorden | 3. Recorrido del árbol en postorden  | 4. Recorrido del árbol por niveles | 5. Estadísticas | 0. Volver");
                int opcion = LeerEntero("> ");
                switch (opcion)
                {
                    case 0:
                        return;
                    case 1:
                    {
                        NodoDialogo? actual = arbol.Raiz;
                        if (actual == null) Console.WriteLine("El árbol está vacío.");
                        while (actual != null)
                        {
                            Console.WriteLine(actual.Texto);
                            if (actual.EsFinal) break;
                            for (int i = 0; i < actual.Hijos.Count; i++)
                                Console.WriteLine((i + 1) + ". " + actual.Hijos[i].Opcion);
                            int respuesta = LeerEntero("Respuesta (0 para volver): ");
                            if (respuesta == 0) break;
                            if (respuesta < 1 || respuesta > actual.Hijos.Count)
                            {
                                Console.WriteLine("Esa respuesta no existe.");
                                continue;
                            }
                            actual = actual.Hijos[respuesta - 1];
                        }
                        break;
                    }
                    case 2:
                        if (arbol.Raiz == null) Console.WriteLine("El árbol está vacío.");
                        else Console.Write(arbol.Preorden());
                        break;
                    case 3:
                        if (arbol.Raiz == null) Console.WriteLine("El árbol está vacío.");
                        else Console.Write(arbol.Postorden());
                        break;
                    case 4:
                        if (arbol.Raiz == null) Console.WriteLine("El árbol está vacío.");
                        foreach (NodoDialogo nodo in arbol.PorNiveles())
                            Console.WriteLine(nodo.Id + ": " + nodo.Texto);
                        break;
                    case 5:
                        Console.WriteLine("Nodos: " + arbol.ContarNodos());
                        Console.WriteLine("Finales: " + arbol.ContarFinales());
                        Console.WriteLine("Altura: " + arbol.Altura());
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
        static void MostrarCatalogo(CatalogoABB catalogo)
        {
            while (true)
            {
                Console.WriteLine("Catálogo ABB: 1. Insertar | 2. Buscar por Id | 3. Inorden | 4. Altura y cantidad | 5. Dibujar | 6. Eliminar del catálogo | 0. Volver");
                int opcion = LeerEntero("> ");
                switch (opcion)
                {
                    case 0:
                        return;
                    case 1:
                        {
                            int id = LeerEntero("Id del nuevo ingrediente (0 para cancelar): ");
                            if (id == 0) break;
                            if (id < 0)
                            {
                                Console.WriteLine("El identificador debe ser positivo.");
                                break;
                            }
                            if (catalogo.Buscar(id, out _) != null)
                            {
                                Console.WriteLine("Ya existe un ingrediente con ese Id.");
                                break;
                            }
                            Console.Write("Nombre: ");
                            string? nombre = Console.ReadLine();
                            Console.Write("Descripción: ");
                            string? descripcion = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(descripcion))
                            {
                                Console.WriteLine("No se ha insertado: el nombre y la descripción son obligatorios.");
                                break;
                            }
                            Console.Write("Valor energético: ");
                            int valorEnergetico = LeerEntero("> ");
                            Ingrediente nuevo = new Ingrediente(id, nombre, descripcion, valorEnergetico);
                            if (catalogo.Insertar(nuevo))
                                Console.WriteLine("Ingrediente insertado en el catálogo. El suelo y las recetas no cambian.");
                            else
                                Console.WriteLine("No se ha insertado: el Id ya existe.");
                            break;
                        }
                    case 2:
                        {
                            int id = LeerEntero("Id que quieres buscar: ");
                            Ingrediente? encontrado = catalogo.Buscar(id, out int comparaciones);
                            if (encontrado == null)
                                Console.WriteLine("No se ha encontrado ese ingrediente en el catálogo.");
                            else
                                Console.WriteLine("Ingrediente encontrado: " + encontrado);
                            Console.WriteLine("Comparaciones: " + comparaciones);
                            break;
                        }
                    case 3:
                        if (catalogo.Cantidad == 0)
                            Console.WriteLine("El catálogo está vacío.");
                        else
                            foreach (Ingrediente ingrediente in catalogo.Inorden())
                                Console.WriteLine(ingrediente);
                        break;
                    case 4:
                        Console.WriteLine("Cantidad: " + catalogo.Cantidad);
                        Console.WriteLine("Altura: " + catalogo.Altura());
                        break;
                    case 5:
                        if (catalogo.Cantidad == 0)
                            Console.WriteLine("El catálogo está vacío.");
                        else
                            Console.Write(catalogo.Dibujar());
                        break;
                    case 6:
                        {
                            int id = LeerEntero("Id que quieres eliminar del catálogo (0 para cancelar): ");
                            if (id == 0) break;
                            if (catalogo.Eliminar(id))
                                Console.WriteLine("Ingrediente eliminado del catálogo. El suelo, el inventario y las recetas no cambian.");
                            else
                                Console.WriteLine("No se ha eliminado: ese Id no existe en el catálogo.");
                            break;
                        }
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Objetivo: completar 4 pedidos correctamente para mantener el restaurante abierto.");
            CatalogoABB catalogo = new CatalogoABB();
            Juego juego = CrearPartida(catalogo);
            ArbolDialogo dialogo = DialogoDragon.CrearDialogo();
            Console.WriteLine(juego.ProcesarEvento());
            Console.WriteLine(juego.ProcesarEvento());

            while (!juego.PartidaTerminada)
            {
                Console.WriteLine();
                Console.WriteLine("=== CALDERO LOCO ===");
                Console.WriteLine("Pedidos correctos: " + juego.PedidosCorrectos + "/4");
                Console.WriteLine("1. Ver la sala (actividad 1)");
                Console.WriteLine("2. Recoger ingrediente (registra la acción) (actividad 1)");
                Console.WriteLine("3. Soltar ingrediente (lo elimina del inventario y registra la acción) (actividad 1)");
                Console.WriteLine("4. Ver inventario (actividad 1)");
                Console.WriteLine("5. Deshacer última acción (actividad 1)");
                Console.WriteLine("6. Ver siguiente evento (actividad 1)");
                Console.WriteLine("7. Procesar evento (actividad 1)");
                Console.WriteLine("8. Preparar el plato con todo el inventario (actividad 1)");
                Console.WriteLine("9. Registrar acción: recoger o soltar (actividad 1)");
                Console.WriteLine("10. Añadir evento de llegada de un visitante (actividad 1)");
                Console.WriteLine("11. Buscar ingrediente en el inventario (actividad 1)");
                Console.WriteLine("12. Árbol de diálogo (actividad 2)");
                Console.WriteLine("13. Catálogo de ingredientes (ABB) (actividad 2)");
                Console.WriteLine("0. Salir");

                int opcion = LeerEntero("> ");
                try
                {
                    switch (opcion)
                    {
                        case 1:
                            Mostrar("En la sala hay:", juego.Suelo);
                            break;
                        case 2:
                            MoverIngrediente(juego, TipoAccion.Recoger);
                            break;
                        case 3:
                            MoverIngrediente(juego, TipoAccion.Soltar);
                            break;
                        case 4:
                            Mostrar("Inventario:", juego.Inventario);
                            break;
                        case 5:
                            if (juego.Deshacer())
                            {
                                Console.WriteLine("Se ha deshecho la última acción.");
                                Mostrar("Inventario:", juego.Inventario);
                            }
                            else
                                Console.WriteLine("No hay ninguna acción que deshacer.");
                            break;
                        case 6:
                            Console.WriteLine(juego.SiguienteEvento());
                            break;
                        case 7:
                            Console.WriteLine(juego.ProcesarEvento());
                            break;
                        case 8:
                            Console.WriteLine(juego.PrepararPlato());
                            break;
                        case 9:
                        {
                            int tipo = LeerEntero("Acción: 1. Recoger | 2. Soltar | 0. Cancelar: ");
                            if (tipo == 1) MoverIngrediente(juego, TipoAccion.Recoger);
                            else if (tipo == 2) MoverIngrediente(juego, TipoAccion.Soltar);
                            else if (tipo != 0) Console.WriteLine("Tipo de acción no válido.");
                            break;
                        }
                        case 10:
                        {
                            Console.Write("Descripción de la llegada: ");
                            string? descripcion = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(descripcion))
                                Console.WriteLine("No se ha añadido el evento: escribe una descripción.");
                            else
                            {
                                juego.ProgramarEvento(new Evento(TipoEvento.LlegadaCliente, descripcion));
                                Console.WriteLine("Evento añadido a la cola. Se procesará en orden de llegada.");
                            }
                            break;
                        }
                        case 11:
                        {
                            if (juego.Inventario.Cantidad() == 0)
                            {
                                Console.WriteLine("No puedes buscar: el inventario está vacío.");
                                break;
                            }
                            int id = LeerEntero("Id que quieres buscar: ");
                            Ingrediente? ingrediente = BuscarIngrediente(juego.Inventario, id);
                            if (ingrediente == null) Console.WriteLine("No se ha encontrado ese ingrediente en el inventario.");
                            else Console.WriteLine("Ingrediente encontrado: " + ingrediente);
                            break;
                        }
                        case 12:
                            MostrarDialogo(dialogo);
                            break;
                        case 13:
                            MostrarCatalogo(catalogo);
                            break;
                        case 0:
                            return;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine("No se puede realizar la operación: " + e.Message);
                }
            }
        }
    }
}