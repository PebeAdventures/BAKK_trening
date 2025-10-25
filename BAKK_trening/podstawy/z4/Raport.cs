using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z4;
public class Raport : IDrukowanie
{
    public void Drukuj()
    {
        Console.WriteLine("Wydrukowano Raport");
    }

    public string GenerujRaport()
    {
        return "Wygenerowano raport z Raport";
    }
}
