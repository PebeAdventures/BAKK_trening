using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAKK_trening.zaawansowane;
public class Zadaniowo
{
   public string ReverseString(string str)
    {
        var chars = str.ToCharArray();
        int length = str.Length;
        char[] reversedChars = new char[length];


        for (int i = 0; i < length; i++)
        {
             reversedChars[i] = chars[length - 1 -i];
        }
        return new string(reversedChars);
    }

    public bool IsPalindrome(string str)
    {
        var noSpaceStr = str.Replace(" ", "");

        var chars = noSpaceStr.ToCharArray();
        int length = noSpaceStr.Length;
        
        for (int i = 0; i < length/2; i++)
        {
            var a = char.ToLower(chars[i]);
            var b = char.ToLower(chars[length -1 -i]);
            if (a != b)
            {
                Console.WriteLine($"Wyraz: \"{str}\" to nie palindrom");
                return false;
            }
        }
        Console.WriteLine($"Wyraz: \"{str}\" to palindrom");
        return true;
    }
    
    public int[] GenerujTabliceLiczb(int wielkoscTablicy)
    {
        int[] tablica = new int[wielkoscTablicy];
        for (int i = 0;i < wielkoscTablicy; i++)
        {
            tablica[i] = new Random().Next();
        }
        return tablica;
    }
    public (long suma, long czasMs) SumEventNumersLinqStyle(int[] numbers)
    {
        var stopwatch = Stopwatch.StartNew();
        long suma = numbers.Where(n => n % 2 == 0).Sum(x => (long)x);
        stopwatch.Stop();
        long czasMs = stopwatch.ElapsedTicks;
        return (suma, czasMs);
    }

    public (long suma, long czasMs) SumEventNumersForStyle(int[] numbers)
    {
        var stopwatch = Stopwatch.StartNew();
        long suma = 0;
        foreach ( var n in numbers)
        {
            if( n % 2 == 0)
            {
                suma +=n;
            }
        }
        long czasMs = stopwatch.ElapsedTicks;
        return (suma, czasMs);
    }
}
