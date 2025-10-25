using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z7;
public class Uczen : Osoba
{
    public string Klasa { get; }
    public Uczen(string imie, string nazwisko, string klasa) : base(imie, nazwisko)
    {
        Klasa = klasa;
    }

    public override void PrzedstawSie()
    {
        Console.WriteLine($"Nazywam się {Imie} {Nazwisko} z klasy {Klasa}");
    }
}
