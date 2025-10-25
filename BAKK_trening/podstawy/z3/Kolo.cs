using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z3;
public class Kolo(double promien) : Figura
{
    private readonly double Pi = 3.14;
    public override double Pole()
    {
        return Pi*(promien*promien);
    }
}
