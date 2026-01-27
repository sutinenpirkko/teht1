// Esimerkkiratkaisu tehtävää 1
// Pirkko Sutinen 13.4.2021
// pirkko.sutinen@sasky.fi

using System;
using System.Runtime.InteropServices;

namespace tehtävä1
{
    class Program
    {
        static void Main(string[] args)
        {
            int i = 1;
            bool tulos;
            int iika;

            Console.WriteLine("Mikä sinun nimesi on?");
            string nimi = Console.ReadLine();

            while (i == 1) {
                Console.WriteLine("Minä ikäinen olet?");
                string ika = Console.ReadLine();

                tulos = int.TryParse(ika, out iika);

                if(tulos)
                {
                    Console.WriteLine($"Ajattele {nimi.ToUpper()}, vuonna 2031 olet jo {iika + 10} vuotta vanha");
                    i = 0;
                }
                else
                {
                    Console.WriteLine("Anna ikä numerona");
                }
            }
        }
    }
}
