using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKereskedes
{
    internal class Auto
    {
        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int GyartasiEv { get; set; }
        public int MegtettKilometer { get; set; }
        public int UtolsoSzerviz { get; set; }

        public Auto(string marka, string tipus, int gyartasiEv, int megtettKilometer, int utolsoSzerviz)
        {
            Marka = marka;
            Tipus = tipus;
            GyartasiEv = gyartasiEv;
            MegtettKilometer = megtettKilometer;
            UtolsoSzerviz = utolsoSzerviz;
        }
        public int Eletkor()
        {
            return DateTime.Now.Year - GyartasiEv;
        }
        public void SzervizSzukseges() 
        {
            Console.WriteLine(MegtettKilometer - UtolsoSzerviz >= 20000 ? "Szervíz szükséges!" : "Szervíz nem szükséges!");
        }

    }
}
