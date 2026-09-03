using System;

namespace Expendedoras_2027_I
{
    internal class Snack : Expendedora
    {
        public Snack(bool mantenimiento) : base(mantenimiento)
        {
            Console.WriteLine("Estás en la sección de Snacks");
            LimpiarPantalla();
            
        }
        public Snack() 
        {
            
            Console.WriteLine("Estás en la sección de Snacks");
            LimpiarPantalla();
            string codigo = MostrarProductos();
            LimpiarPantalla();
            MostrarPrecio(codigo);
        }
    }
}
