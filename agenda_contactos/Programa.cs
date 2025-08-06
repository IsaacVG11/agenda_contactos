using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

namespace agenda_contactos
{
    class Programa
    {
        //Iniciamos nuestra lista de contactos
        static List<Contacto> agenda = new List<Contacto>();

        static byte siguienteId = 0;

        //Creamos el método para mostrar una lista
        static void MostrarContactos()
        {
            Console.Clear();
            Console.WriteLine("***** Lista de Contactos *****");

            if (agenda.Count == 0)
            {
                Console.WriteLine("No se encuentran contactos en la agenda todavía");
                return;
            }

            foreach (var c in agenda)
            {
                Console.WriteLine(c);
            }
        }


        //Creamos el método de agregar contacto
        static void AgregarContacto()
        {
            bool parar = false;

            Console.Clear();
            Console.WriteLine("***** Agregar Contacto *****");

            Console.WriteLine("Nombre completo del contacto: ");
            string nombre = Console.ReadLine();
            while (!parar)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.Clear();
                    Console.WriteLine("Error en el nombre... Digite de nuevo");
                    nombre = Console.ReadLine();
                }
                else
                {
                    parar = true;
                }
            }

            Console.WriteLine("Teléfono del contacto: ");
            string telefono = Console.ReadLine();
            parar = false;
            while (!parar)
            {
                if (string.IsNullOrWhiteSpace(telefono) || telefono.Length > 8)
                {
                    Console.Clear();
                    Console.WriteLine("Error al ingresar el #... Digite de nuevo");
                    telefono = Console.ReadLine();
                }
                else
                {
                    parar = true;
                }
            }

            Console.WriteLine("Ingrese el correo del contacto: ");
            string correo = Console.ReadLine();
            parar = false;
            while (!parar)
            {
                if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@gmail.com"))
                {
                    Console.Clear();
                    Console.WriteLine("Error al digitar correo... Digite de nuevo");
                    correo = Console.ReadLine();
                }
                else
                {
                    parar = true;
                }
            }

            Console.WriteLine("Ingrese la dirección (opcional): ");
            string direccion = Console.ReadLine();

            Contacto contacto = new Contacto(siguienteId++, nombre, telefono, correo, direccion);
            agenda.Add(contacto);
            Console.WriteLine($"Contacto agregado correctamente: \n{contacto}");
        }


        //Creamos el método para buscar un contacto
        static void BuscarContacto()
        {
            List<Contacto> agendaBuscados = new List<Contacto>();
            Console.Clear();
            Console.WriteLine("Ingrese el nombre de la persona que quiere buscar");
            string nombre = Console.ReadLine();
            nombre = nombre.ToLower();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                foreach (var c in agenda)
                {
                    if (c.NombreCompleto.ToLower().Contains(nombre))
                    {
                        agendaBuscados.Add(c);
                    }
                }
            }
            else
            {
                Console.WriteLine("El nombre que busca no puede estar vacío");
            }

            if (agendaBuscados.Count > 0)
            {
                foreach (var c in agendaBuscados)
                {
                    Console.WriteLine(c);
                }
            }
            else
            {
                Console.WriteLine("No se encontraron resultados de la búsqueda");
            }
        }
        //Creamos el método para editar la información
        static void EditarContacto()
        {
            bool parar = false;
            Console.Clear();
            Console.WriteLine("***** Editar Contacto *****");
            MostrarContactos();
            Console.WriteLine("Ingrese el ID del contacto a editar");
            byte id = Convert.ToByte(Console.ReadLine());

            //Revisar lógica porque se sale apenas se le da un ID de un contacto
            Contacto contactoEditar = agenda.Find(c => c.Id == id);

            if (contactoEditar != null)
            {
                Console.Clear();
                while (!parar)
                {
                    Console.WriteLine($"Editando contacto:\n {contactoEditar} ");
                    Console.WriteLine("1. Editar nombre");
                    Console.WriteLine("2. Editar teléfono");
                    Console.WriteLine("3. Editar correo");
                    Console.WriteLine("4. Editar dirección");
                    Console.WriteLine("5. Terminar de editar");
                    string opcion = Console.ReadLine();
                    bool detenerEdicion = false;

                    switch (opcion)
                    {
                        case "1":
                            Console.WriteLine("Ingrese el nuevo nombre");
                            string nombre = Console.ReadLine();
                            while (!detenerEdicion)
                            {
                                if (string.IsNullOrWhiteSpace(nombre))
                                {
                                    Console.Clear();
                                    Console.WriteLine("Error en el nombre... Digite de nuevo");
                                    nombre = Console.ReadLine();
                                }
                                else
                                {
                                    contactoEditar.NombreCompleto = nombre;
                                    detenerEdicion = true;
                                }
                            }
                            break;
                        case "2":
                            Console.WriteLine("Ingrese el nuevo telefono");
                            string telefono = Console.ReadLine();
                            while (!detenerEdicion)
                            {
                                if (string.IsNullOrWhiteSpace(telefono) || telefono.Length > 8)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Error al ingresar el #... Digite de nuevo");
                                    telefono = Console.ReadLine();
                                }
                                else
                                {
                                    contactoEditar.Telefono = telefono;
                                    detenerEdicion = true;
                                }
                            }
                            break;
                        case "3":
                            Console.WriteLine("Ingrese el nuevo correo");
                            string correo = Console.ReadLine();
                            while (!detenerEdicion)
                            {
                                if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@gmail.com"))
                                {
                                    Console.Clear();
                                    Console.WriteLine("Error al digitar correo... Digite de nuevo");
                                    correo = Console.ReadLine();
                                }
                                else
                                {
                                    contactoEditar.Correo = correo;
                                    detenerEdicion = true;
                                }
                            }
                            break;
                        case "4":
                            Console.WriteLine("Ingrese la nueva dirección");
                            string direccion = Console.ReadLine();
                            contactoEditar.Direccion = direccion;
                            break;
                        case "5":
                            parar = true;
                            break;
                        default:
                            Console.WriteLine("Opción inválida");
                            break;
                    }
                    if (!parar)
                    {
                        Console.WriteLine("\nPresione cualquier tecla para continuar");
                        Console.ReadKey();
                    }
                }
            }
        }

        //Creamos el método para eliminar un contacto
        static void EliminarContacto()
        {
            Console.Clear();
            Console.WriteLine("***** Eliminar Contacto *****");
            MostrarContactos();
            Console.WriteLine("Ingrese el ID del contacto a Eliminar");
            byte id = Convert.ToByte(Console.ReadLine());
            Contacto contactoEliminar = agenda.Find(c => c.Id == id);

            if (contactoEliminar != null)
            {
                Console.Clear();
                Console.WriteLine("¿Desea eliminar este contacto permanentemente?");
                Console.WriteLine("1. Confirmar");
                Console.WriteLine("2. Cancelar");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine($"Se eliminó el contacto: {contactoEliminar}");
                        agenda.Remove(contactoEliminar);
                        break;
                    case "2":
                        Console.WriteLine("Volverá al inicio...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Contacto no existente o ingresó mal el ID");
            }

        }

        //Creamos el método para guardar los contactos en json
        static void GuardarContactos()
        {
            try
            {
                string json = JsonSerializer.Serialize(agenda, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("contactos.json", json);
                Console.WriteLine($"Guardando los contactos: {Path.GetFullPath("contactos.json")} ");
            }
            catch (Exception e )
            {
                Console.WriteLine($"Error al guardar los contactos: {e.Message}");
            }
        }
        

        //Creamos el método para cargar los contactos
        static void CargarContactos()
        {
            if (File.Exists("contactos.json"))
            {
                try
                {
                    string json = File.ReadAllText("contactos.json");
                    agenda = JsonSerializer.Deserialize<List<Contacto>>(json) ?? new List<Contacto>();

                    if (agenda.Count > 0)
                    {
                        siguienteId = (byte)(agenda.Max(c => c.Id) + 1);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error al cargar los contactos {e.Message}");
                    agenda = new List<Contacto>();
                }
            }
        }


        public static void Main(string[] args)
        {
            CargarContactos();
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("******* Agenda de Contactos *********");
                Console.WriteLine("1. Mostrar lista de contactos");
                Console.WriteLine("2. Agregar contacto");
                Console.WriteLine("3. Buscar un contacto");
                Console.WriteLine("4. Editar la información de un contacto");
                Console.WriteLine("5. Eliminar un contacto");
                Console.WriteLine("6. Salir");
                Console.WriteLine("Seleccione una opción");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        MostrarContactos();
                        break;
                    case "2":
                        AgregarContacto();
                        GuardarContactos();
                        break;
                    case "3":
                        BuscarContacto();
                        break;
                    case "4":
                        EditarContacto();
                        GuardarContactos();
                        break;
                    case "5":
                        EliminarContacto();
                        GuardarContactos();
                        break;
                    case "6":
                        salir = true;
                        GuardarContactos();
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
                if (!salir)
                {
                    Console.WriteLine("\nPresione una tecla para continuar");
                    Console.ReadKey();
                }
            }
        }
    }
}
