using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKereskedes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Auto> autok = new List<Auto>();
            string valaszt;
            Console.WriteLine("---- AUtó adatainak felvitele ----");
            do
            {
                Console.Write("Márka: ");
                string marka = Console.ReadLine();
                Console.Write("Típus: ");
                string tipus = Console.ReadLine();
                Console.Write("Gyártási év: ");
                int gy_ev = int.Parse(Console.ReadLine());
                Console.Write("Megtett km: ");
                int km = int.Parse(Console.ReadLine());
                Console.Write("Utolso szervíz(km): ");
                int u_szerviz = int.Parse(Console.ReadLine());

                var egyAuto = new Auto(marka,tipus,gy_ev,km,u_szerviz);

                Console.WriteLine("\n Még egy autó adatainak felvitele(I/N) :");
                valaszt = Console.ReadLine();
            } while (valaszt.ToLower()=="i");

            Console.WriteLine("---- Autók listája ----");
            foreach (var item in autok)
            {
                Console.WriteLine($"{item.Marka,-10}{item.Tipus,-10}{item.GyartasiEv,-5}{item.MegtettKilometer,-7}{item.UtolsoSzerviz}");
            }



            Console.ReadKey();
        }
    }
}
