using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z6;
public class Kotel : IZwierze
{
    public void DajGlos()
    {
        Console.WriteLine("MiauMiau Kotel");
    }

    public void Jedz()
    {
        Console.WriteLine("Kot zjadl, daj wiecej niewolniku");
    }
}
