using System;
// See https://aka.ms/new-console-template for more information
namespace Ejercicio5
{
    class Program
    {
        public static void DespliegueObjeto(Figura f)
        {
            System.Console.WriteLine($"el area es: {f.obtenerArea():F2}");
        }
        public static void Main(string[] args)
        {
            DespliegueObjeto(new Cuadrado("rojo", 20));
            DespliegueObjeto(new Triangulo("azul", 3, 4, 5));
            DespliegueObjeto(new Redondo("amarillo", 10));

            //mis objetos en un vector;
            //C) instanciar 2 objetos de cada subclase y mostrarlos
            Figura[] figuras = {

            new Cuadrado("lila",30),
            new Cuadrado("rosa",5),
            new Triangulo("celeste",4,4,4),
            new Triangulo("morado",23,23,23),
            new Redondo("cafe",10),
            new Redondo("naranja",20)
        };
            //mostrar objetos
            for (int i = 0; i < figuras.Length; i++)
            {
                System.Console.WriteLine(figuras[i]);
            }
            //mostrar sus areas de cada figura:
            System.Console.WriteLine("--------------------------------------------------");
            for (int i = 0; i < figuras.Length; i++)
            {
                System.Console.WriteLine($"el area es: {figuras[i].obtenerArea():F2}");
            }
            Cuadrado c1= new Cuadrado("negro",5);
            Triangulo t1= new Triangulo("blanco",10,10,10);

            c1.colorFiguraMayor(t1);
        }
    }
}