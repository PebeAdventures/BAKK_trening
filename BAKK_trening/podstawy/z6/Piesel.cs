using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z6;
public class Piesel : IZwierze
{
    public void DajGlos()
    {
        Console.WriteLine("HauHau PIesel");
    }

    public void Jedz()
    {
        Console.WriteLine("Piesel zjadl, dziekuje");
    }
}
