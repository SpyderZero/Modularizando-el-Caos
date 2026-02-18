using System;
using System.ComponentModel;
using System.Collections.Generic;

namespace MiPrimeraApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Introduzca 2 números");

            double Num1 = int.Parse(Console.ReadLine()!);
            double Num2 = int.Parse(Console.ReadLine()!);
            
            List<double> funciones = new List<double>();
            funciones.Add(Sumar(Num1, Num2));
            funciones.Add(Restar(Num1, Num2));
            funciones.Add(Multiplicar(Num1, Num2));
            funciones.Add(Dividir(Num1, Num2));

            Console.WriteLine("Para saber los resultados debes ser mayor de edad. \n Introduce tu edad: ");
  
                ValidadEdad(int.Parse(Console.ReadLine()!));
                Console.WriteLine("Mentira Lol \n Tus totales son: ");
                foreach (double funcion in funciones)
            {
                Console.WriteLine($"// = {funcion}");
            }

            Console.WriteLine("¿Desea crearse un usuario?");
            string confirmacion = Console.ReadLine()!;
            string nombre = "";
            string hobby = "";
            if (confirmacion == "Si")
            {
                Console.WriteLine("Introduce tu Nombre y un Hobby");
                nombre = Console.ReadLine()!;
                hobby = Console.ReadLine()!;
            }
            else
            {
                Console.WriteLine("Meh, aun asi te lo crearé: introduce tu Nombre y un Hobby");
                nombre = Console.ReadLine()!;
                hobby = Console.ReadLine()!;
            }
            List<string> Usuario = CrearPerfil(nombre, hobby);
            Console.WriteLine($"Bien, Bienvenido {Usuario[0]} a quien le gusta {Usuario[1]}");
        }   

        public static double Sumar (double a, double b)
        {
            double resultado = a + b;
            return resultado;
        }
        public static double Restar (double a, double b)
        {
            double resultado = a - b;
            return resultado;
        }
        public static double Multiplicar (double a, double b)
        {
            double resultado = a * b;
            return resultado;
        }
        public static double Dividir (double a, double b)
        {
            double resultado = a / b;
            return resultado;
        }
        public static void ValidadEdad (int edad)
        {
            if (edad < 18)
            {
                Console.WriteLine("Acceso Denegado");
            }
            else if (edad >= 18)
            {
                Console.WriteLine("Bienvenido");
            }
        }
        public static List<string> CrearPerfil(string nombre, string hobby)
        {
            List<string> Usuario = new List<string>();
            


            if (hobby != "")
            {
                Usuario.Add(nombre);
                Usuario.Add(hobby);
            }
            else
            {
                Usuario.Add(nombre);
                Usuario.Add("Dormir");

            }

            return Usuario;
        }
    }
}
