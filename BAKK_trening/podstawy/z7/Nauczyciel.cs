using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z7;
public class Nauczyciel : Osoba, IEdukacja 
{
    public string Przedmiot { get; }
    public Nauczyciel(string imie, string nazwisko, string przedmiot) : base(imie, nazwisko)
    {
        Przedmiot = przedmiot;
    }

    public override void PrzedstawSie()
    {
        Console.WriteLine($"Nazywam się {Imie} {Nazwisko} i uczę {Przedmiot}");
    }

    public void Ucz()
    {
        Console.WriteLine($"{Imie} prowadzi lekcję z {Przedmiot}.");
    }

    public void Oceniaj()
    {
        Console.WriteLine($"{Imie} wystawia oceny z {Przedmiot}.");
    }
}
