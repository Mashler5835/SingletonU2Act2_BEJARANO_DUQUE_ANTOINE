using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonU2Act2_BEJARANO_DUQUE_ANTOINE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE EMERGENCIAS 911 ===\n");

            // Obtener la instancia única de Central_911
            Central_911 llamada1 = Central_911.Obtener_Instancia();
            Central_911 llamada2 = Central_911.Obtener_Instancia();
            Central_911 llamada3 = Central_911.Obtener_Instancia();

            // Operadores que atenderan
            Operador op1 = new Operador(1, "Laura");
            Operador op2 = new Operador(2, "Carlos");
            Operador op3 = new Operador(3, "Miguel");
            Operador op4 = new Operador(4, "Ana");
            Operador op5 = new Operador(5, "Roberto");

            
            Console.WriteLine("--- Registrando llamadas de emergencia ---");

            llamada1.ConectarLLamada(op1, "Incendio");
            llamada2.ConectarLLamada(op2, "Violeta");
            llamada3.ConectarLLamada(op3, "Accidente");
            llamada1.ConectarLLamada(op4, "Intento de suicidio");
            llamada2.ConectarLLamada(op5, "Asesinato");
         
            

            // Verificar que es la misma instancia
            Console.WriteLine("\n=== VERIFICACIÓN DE INSTANCIA ÚNICA ===");
            Console.WriteLine($"¿llamada1 y llamada2 son la misma instancia? {ReferenceEquals(llamada1, llamada2)}");
            Console.WriteLine($"¿llamada1 y llamada3 son la misma instancia? {ReferenceEquals(llamada1, llamada3)}");
            Console.WriteLine($"¿llamada2 y llamada3 son la misma instancia? {ReferenceEquals(llamada2, llamada3)}");

            Console.WriteLine($"\nInstancia 1: {llamada1.Central}");
            Console.WriteLine($"Instancia 2: {llamada2.Central}");
            Console.WriteLine($"Instancia 3: {llamada3.Central}");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
