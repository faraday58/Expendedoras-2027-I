using System;

namespace Expendedoras_2027_I
{
    internal class Expendedora
    {
        private string marca;
        private byte temperatura;
        private float precio;

        internal Expendedora()
        {
            marca = "AMS";
            temperatura = 11;
            Console.WriteLine($"Marca:{marca}");
            LimpiarPantalla();
            Console.WriteLine("¡Bienvenido a la expendedora!");
            LimpiarPantalla();
            Console.WriteLine($"Temperatura:{temperatura} ºC");
            LimpiarPantalla();
            string codigo =  MostrarProductos();
            MostrarPrecio(codigo );

        }
       

        public void LimpiarPantalla()
        {
            Thread.Sleep(2000);
            Console.Clear();
        }

        public string MostrarProductos()
        {
            Console.WriteLine(" AB) Takis \t FD) Barritas ");
            Console.WriteLine("Ingrese el código del producto a elegir:");
            string codigo = Console.ReadLine();
            return codigo;
        }

        public void MostrarPrecio(string codigo)
        {
            switch (codigo)
            {
                case "AB":
                    precio = 20.0f;
                    Console.WriteLine($"El precio de Takis es ${precio}");
                    break;
                case "FD":
                    precio = 15.0f;
                    Console.WriteLine($"El precio de Barritas es ${precio}");
                    break;
                default:
                    Console.WriteLine("El código ingresado no corresponde a un producto");
                    break;
            }
        }
    }
}
