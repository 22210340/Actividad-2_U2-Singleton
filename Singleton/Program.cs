using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class Central_911
    {
        private static Central_911 _instance;
        private static readonly object _lock = new object();

        public string Central { get; private set; }

        private Central_911()
        {
            Central = "Central 911";
        }

        public static Central_911 Obtener_Instancia()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Central_911();
                    }
                }
            }

            return _instance;
        }

        public void ConectarLlamada(Operador operador, string tipoEmergencia)
        {
            Console.WriteLine("\nLlamada conectada con el operador " + operador.Nombre);
            operador.AtiendeEmergencia(tipoEmergencia);
        }
    }


    public class Operador
    {
        public int Id_Operador { get; set; }

        public string Nombre { get; set; }

        public Operador(int id, string nombre)
        {
            Id_Operador = id;
            Nombre = nombre;
        }

        public void AtiendeEmergencia(string tipoEmergencia)
        {
            Console.WriteLine($"Operador {Nombre} atendiendo emergencia de tipo: {tipoEmergencia}");

            switch (tipoEmergencia)
            {
                case "Intento de suicidio":
                    Console.WriteLine("Enviando unidades de apoyo y rescate");
                    break;

                case "Incendio":
                    Console.WriteLine("Enviando bomberos.");
                    break;

                case "Accidente":
                    Console.WriteLine("Enviado paramedicos y oficiales.");
                    break;

                case "Violeta":
                    Console.WriteLine("Enviando una patrulla.");
                    break;

                default:
                    Console.WriteLine("Tipo de emergencia no reconocido.");
                    break;
            }
        }
    }




    internal class Program
    {
        static void Main(string[] args)
        {
            Central_911 central = Central_911.Obtener_Instancia();
            Random rnd = new Random();

            string[] nombres = { "Carlos", "Monica", "Raul", "Laura", "Ana", "Pedro" };
            string[] emergencias = { "Incendio", "Accidente", "Violeta", "Intento de suicidio" };

            List<Operador> operadores = new List<Operador>();

            for (int i = 0; i < 5; i++)
            {
                string nombreAleatorio = nombres[rnd.Next(nombres.Length)];
                operadores.Add(new Operador(i + 1, nombreAleatorio));
            }

            for (int i = 0; i < 4; i++)
            {
                Operador opSeleccionado = operadores[rnd.Next(operadores.Count)];
                string emergencia = emergencias[rnd.Next(emergencias.Length)];

                central.ConectarLlamada(opSeleccionado, emergencia);
            }

            Console.WriteLine("\nReferenceEquals: " + ReferenceEquals(central, Central_911.Obtener_Instancia()));
            Console.ReadKey();
        }
    }
}
