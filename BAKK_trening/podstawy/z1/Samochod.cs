using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.podstawy.z1;
public class Samochod
{
    private string Marka;
    private string Model;
    private int RokProdukcji;

    public Samochod(string marka, string model, int rokProdukcji)
    {
        Marka = marka;
        Model = model;
        RokProdukcji = rokProdukcji;
    }

    public void WyswietlInformacje()
    {
        Console.WriteLine($"Marka: {Marka}, model: {Model}, rok produkcji: {RokProdukcji}");
    }
}
