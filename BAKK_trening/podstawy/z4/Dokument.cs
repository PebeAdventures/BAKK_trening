using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z4;
public class Dokument : IDrukowanie
{
    public void Drukuj()
    {
        Console.WriteLine("Wydrukowano Dokument");
    }

    public string GenerujRaport()
    {
        return "Wygenerowany raport z Dokument";
    }
}
