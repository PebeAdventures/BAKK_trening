using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z7;
public abstract class Osoba
{
    private readonly string imie;
    private readonly string nazwisko;

    protected Osoba(string imie, string nazwisko)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
    }
    protected string Imie => imie;
    protected string Nazwisko => nazwisko;

    public abstract void PrzedstawSie();
}
