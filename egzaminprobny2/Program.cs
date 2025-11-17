using System;

class Czworkowa
{
    private bool[] tablica = new bool[10000];

    public Czworkowa()
    {
        WypelnijTablice();
    }

    private bool CzyCzworkowa(int liczba)
    {
        if (liczba.ToString().Contains('7'))
            return true;
        int suma = 0;
        int temp = liczba;
        while (temp > 0)
        {
            suma += temp % 10;
            temp /= 10;
        }
        if (suma % 10 == 7)
            return true;
        return false;
    }
    private void WypelnijTablice()
    {
        for (int i = 1; i <= 10000; i++)
        {
            tablica[i - 1] = CzyCzworkowa(i);
        }
    }
    public bool JestCzworkowa(int liczba)
    {
        return tablica[liczba - 1];
    }
    class Program
    {
        static void Main()
        {
            Czworkowa cz = new Czworkowa();

            Console.WriteLine("Program sprawdza czy liczba jest siodemkowa");
            Console.WriteLine("Podaj Liczbe");
            int n = int.Parse(Console.ReadLine());

            if (cz.JestCzworkowa(n))
                Console.WriteLine("Liczba" + n + "jest liczba siodemkowa");
            else
                Console.WriteLine("liczba" + n + "nie jest liczba siodemkowa");

            Console.ReadKey();
        }
    }

}