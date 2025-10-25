using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z5;
public class Student
{

    public string Imie { get; }
    private readonly string Nazwisko;
    private readonly int Wiek;
    private readonly double SredniaOcen;

    public Student(string imie, string nazwisko, int wiek, double sredniaOcen)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
        SredniaOcen = sredniaOcen;
    }

    public void WyswietlInformacje()
    {
        Console.WriteLine($"Imie: {Imie} Nazwisko {Nazwisko} Wiek: {Wiek} SredniaOcen: {SredniaOcen}");
    }
}
