using System;


namespace Expendedoras_2027_I
{
    internal class Cafe: Expendedora
    {

        public override byte Temperatura { 
            get => base.Temperatura;
            set
            {
                if ( value < 25 ||  value > 45)
                {
                    temperatura = 40;
                }
                else
                {
                    temperatura = value;
                }

            } 
        }

        public Cafe()
        {
            Console.WriteLine("Estás en la sección de Café");
        }

        public Cafe(bool temperatura)
        {
            Console.WriteLine("Estás en la expendedora de Café");
            Console.WriteLine("Ingrese la nueva temperatura de la expendedora:");
            string entrada = Console.ReadLine();

            if ( byte.TryParse(entrada, out byte nuevaTemperatura) )
            {
                Temperatura = nuevaTemperatura;
                Console.WriteLine($"La nueva temperatura es: {Temperatura} [ºC]");
            }
            else
            {
                Console.WriteLine("Error: Ingrese un valor numérico válido para la temperatura.");
            }
        }


    }
}
