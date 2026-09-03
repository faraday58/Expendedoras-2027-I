using System;

namespace Expendedoras_2027_I
{
    internal abstract class Expendedora
    {
        private string marca;
        protected byte temperatura;
        private float precio;

        public virtual byte Temperatura { 
            get => temperatura;
            set
            {
                if( value < 11 || value > 20   )
                {

                    temperatura = 11;
                }
                else
                {
                    temperatura = value;
                }
                
            }
        }

        internal Expendedora()
        {
            marca = "AMS";
            Temperatura = 11;
            Console.WriteLine($"Marca:{marca}");
            LimpiarPantalla();
            Console.WriteLine("¡Bienvenido a la expendedora!");
            LimpiarPantalla();
            /*Console.WriteLine($"Temperatura:{Temperatura} ºC");
            LimpiarPantalla();
            string codigo =  MostrarProductos();
            MostrarPrecio(codigo );
            */
        }

        internal Expendedora(bool mantenimiento)
        {
            if (mantenimiento)
            {
                Console.WriteLine("Equipo en Modo Mantenimiento");
                Console.WriteLine($"Temperatura {Temperatura} [ºC] ");
                LimpiarPantalla();
                /*  try
                  {
                      Console.WriteLine("Ingrese la nueva temperatura de la expendedora:");
                      Temperatura = byte.Parse(Console.ReadLine());
                      Console.WriteLine($"La temperatura de la expendedora ahora es: {Temperatura} [ºC]");
                  }
                  catch (Exception)
                  {
                      Console.WriteLine("Error: Ingrese un valor numérico válido para la temperatura.");
                  }*/
                Console.WriteLine("Ingrese la nueva temperatura de la expendedora:");
                string entrada = Console.ReadLine();

                if (byte.TryParse(entrada, out byte nuevaTemperatura))
                {
                    Temperatura = nuevaTemperatura;
                    Console.WriteLine($"La temperatura de la expendedora ahora es: {Temperatura} [ºC]");
                }
                else
                {
                    Console.WriteLine("Error: Ingrese un valor numérico válido para la temperatura.");
                }


            }
            else
            {
                Console.WriteLine("Modo Mantenimiento desactivado");
            }

        }
       

        public void LimpiarPantalla()
        {
            Thread.Sleep(4000);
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
