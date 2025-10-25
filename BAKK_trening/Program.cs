

using BAKK_trening.podstawy.z1;
using BAKK_trening.podstawy.z2;
using BAKK_trening.podstawy.z3;
using BAKK_trening.podstawy.z4;
using BAKK_trening.podstawy.z5;
using BAKK_trening.podstawy.z6;
using BAKK_trening.podstawy.z7;
using BAKK_trening.zaawansowane;

Console.WriteLine("Zadanie 1");
var opel = new Samochod("opel", "astra", 1994);
var mazda = new Samochod("mazwa", "RX", 1992);
var volvo = new Samochod("volvo", "V50", 2006);

opel.WyswietlInformacje();
mazda.WyswietlInformacje();
volvo.WyswietlInformacje();

Console.WriteLine("Zadanie 2");
Zwierzeta[] zwierzeta = new Zwierzeta[]
{
    new Pies(),
    new Kot(),
    new Krowa()
};

foreach (var z in zwierzeta)
{
    z.DajGlos();
}
Console.WriteLine("Zadanie 3");

Figura kolo = new Kolo(2.5);
Figura kwadrat = new Kwadrat(4);
Console.WriteLine(kolo.Pole());
Console.WriteLine(kwadrat.Pole());

Console.WriteLine("Zadanie 4");

List<IDrukowanie> listaDoDruku = new();
listaDoDruku.Add(new Dokument());
listaDoDruku.Add(new Raport());

foreach (var dok in listaDoDruku)
{
    dok.Drukuj();
    Console.WriteLine(dok.GenerujRaport().ToString());
}

Console.WriteLine("Zadanie 5");
Student student1 = new Student("Stefan", "Stefaniak", 20, 3.0);
student1.WyswietlInformacje();
Console.WriteLine(student1.Imie);

Console.WriteLine("Zadanie 6");
List<IZwierze> listaZwierzakow = [new Kotel(), new Piesel()];
foreach(var zwierz in listaZwierzakow)
{
    zwierz.DajGlos();
    zwierz.Jedz();
}

Console.WriteLine("Zadanie 7");
List<Osoba> lista = new() { new Nauczyciel("Jan", "Bujak", "Matematyka"), new Uczen("Basia", "Bujak", "Superancka") };
foreach (var osoba in lista)
{
    osoba.PrzedstawSie();

    if (osoba is IEdukacja nauczyciel)
    {
        nauczyciel.Ucz();
        nauczyciel.Oceniaj();
    }
}


Console.WriteLine("ZAAWANSOWANE");
Zadaniowo baseClass = new();
Console.WriteLine("Zadanie 1: Odwrócenie string \"Zadanie Trudne\"");
Console.WriteLine(baseClass.ReverseString("Zadanie Trudne"));

Console.WriteLine("Zadanie 2: Palindrom zdania: \"Kobyła ma mały bok\"");
baseClass.IsPalindrome("Kobyła ma mały bok");
baseClass.IsPalindrome("Kajak");
baseClass.IsPalindrome("Kasia ma kaktusa");

Console.WriteLine("Zadanie 3: Suma liczb z tablicy w wersji foreach i linq");
var tablicaLosowychLiczb = baseClass.GenerujTabliceLiczb(9999);
var linqStyle = baseClass.SumEventNumersLinqStyle(tablicaLosowychLiczb);
var forStyle = baseClass.SumEventNumersForStyle(tablicaLosowychLiczb);
Console.WriteLine($" suma liczb z tablica obliczona przez linq:{linqStyle.suma} w czasie: {linqStyle.czasMs}");
Console.WriteLine($" suma liczb z tablicy obliczona przez foreach: {linqStyle.suma} w czasie: {linqStyle.czasMs}");
