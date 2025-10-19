using System;
using System.Collections.Generic;

namespace Parcial1
{

    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public Persona(int id, string nombre, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
        }
    }

    public class Cita
    {
        public int PersonaId { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public Cita(int personaId, DateTime fecha, string descripcion)
        {
            PersonaId = personaId;
            Fecha = fecha;
            Descripcion = descripcion;
        }
    }

    class Program
    {

        static List<Persona> personas = new List<Persona>();
        static List<Cita> citas = new List<Cita>();

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n--- AgendaPro ---");
                Console.WriteLine("1. Registrar persona");
                Console.WriteLine("2. Listar personas");
                Console.WriteLine("3. Crear cita");
                Console.WriteLine("4. Listar citas por PersonaId");
                Console.WriteLine("5. Mostrar todas las citas");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione una opción: ");
                try
                {
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1: RegistrarPersona(); break;
                        case 2: ListarPersonas(); break;
                        case 3: CrearCita(); break;
                        case 4: ListarCitasPorPersona(); break;
                        case 5: MostrarTodasLasCitas(); break;
                        case 6: Console.WriteLine("Saliendo..."); break;
                        default: Console.WriteLine("Opción inválida."); break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: debe ingresar un número.");
                    opcion = 0;
                }

            } while (opcion != 6);
        }

        static void RegistrarPersona()
        {
            try
            {
                Console.Write("Ingrese ID: ");
                int id = int.Parse(Console.ReadLine());

                if (personas.Exists(p => p.Id == id))
                {
                    Console.WriteLine("Error: ID ya existe.");
                    return;
                }

                Console.Write("Ingrese nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese teléfono: ");
                string telefono = Console.ReadLine();

                personas.Add(new Persona(id, nombre, telefono));
                Console.WriteLine("Persona registrada con éxito.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: ID debe ser un número.");
            }
        }

        static void ListarPersonas()
        {
            Console.WriteLine("\n--- Lista de Personas ---");
            foreach (var persona in personas)
            {
                Console.WriteLine($"ID: {persona.Id}, Nombre: {persona.Nombre}, Teléfono: {persona.Telefono}");
            }
        }

        static void CrearCita()
        {
            try
            {
                Console.Write("Ingrese ID de la persona: ");
                int personaId = int.Parse(Console.ReadLine());

                if (!personas.Exists(p => p.Id == personaId))
                {
                    Console.WriteLine("Error: Persona no encontrada.");
                    return;
                }

                Console.Write("Ingrese fecha (YYYY-MM-DD): ");
                DateTime fecha = DateTime.Parse(Console.ReadLine());

                Console.Write("Ingrese descripción: ");
                string descripcion = Console.ReadLine();

                citas.Add(new Cita(personaId, fecha, descripcion));
                Console.WriteLine("Cita creada con éxito.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error en el formato de los datos.");
            }
        }

        static void ListarCitasPorPersona()
        {
            try
            {
                Console.Write("Ingrese ID de la persona: ");
                int personaId = int.Parse(Console.ReadLine());

                var citasPersona = citas.FindAll(c => c.PersonaId == personaId);

                if (citasPersona.Count == 0)
                {
                    Console.WriteLine("No hay citas para esta persona.");
                    return;
                }

                Console.WriteLine($"\n--- Citas de Persona ID {personaId} ---");
                foreach (var cita in citasPersona)
                {
                    Console.WriteLine($"{cita.Fecha.ToShortDateString()} - {cita.Descripcion}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: ID debe ser un número.");
            }
        }

        static void MostrarTodasLasCitas()
        {
            Console.WriteLine("\n--- Todas las Citas ---");
            foreach (var cita in citas)
            {
                Console.WriteLine($"{cita.PersonaId} | {cita.Fecha.ToShortDateString()} | {cita.Descripcion}");
            }
        }
    }
}

