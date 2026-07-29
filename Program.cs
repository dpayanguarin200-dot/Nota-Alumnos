using System;

namespace Nota_Alumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("+----------------------------------------+");
            Console.WriteLine("|--Sistema de Gestion de Calificaciones--|");
            Console.WriteLine("+----------------------------------------+");


            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("|---------Bienvenido Usuario-------|");
            Console.WriteLine("+----------------------------------+");



            Console.WriteLine("ingrese el Nombre del estudiante...");
            string nombre = Console.ReadLine();
            Console.WriteLine("Grupo del estudiante...");
            string grupo = Console.ReadLine();
            Console.WriteLine("Ingrese Nota del Estudiante...");
            double nota = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("====================================================================================");

            Console.WriteLine("Segun la nota del estudiante sabra si aprobo, Reprovo o debe de respetir el examen");
            
            Console.WriteLine("====================================================================================");
            
            Console.WriteLine("Informacion del estudiante");
            Console.WriteLine("Nombre : " + nombre);
            Console.WriteLine("grupo : " + grupo);
            Console.WriteLine("Nota : " + nota);

           

            

            if (nota >=7)
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("Felicitaciones, estudiante : " + nombre);
                Console.WriteLine("Aprovaste el examen con una calificacion de " + nota);


            }
            else if (nota < 10 && nota >5 )
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("Estudiante: " +nombre);
                Console.WriteLine("Debes de repetir el examen, sacaste : " + nota);

            }
            else 
            
            { 

              Console.WriteLine("Estudiante: " + nombre);
              Console.WriteLine("Has Reprovado el examen,con una calificacion de: " + nota);  
            
            }

            Console.ReadKey(); 



        }
    }
}
