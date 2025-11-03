using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2
{
    internal class Ventas
    {
        public static void RecibeEXCEL(string mensaje)
        {
            if (mensaje == "Es EXCEL")
            {
                Console.WriteLine("OK");
            }
            else
            {
                Console.WriteLine("ERROR");
            }

        }
    }
}
