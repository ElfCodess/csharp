// Girilen notu harf notuna çeviren program

Console.Write("Notunuzu Giriniz: ");
int dNotu = Convert.ToInt32(Console.ReadLine());

static void harfNotu(int dNotu)
{
    if (dNotu >= 90 && dNotu <= 100)
    {
        Console.WriteLine("Harf Notunuz: AA");
    }
    else if (dNotu >= 80 && dNotu < 90)
    {
        Console.WriteLine("Harf Notunuz: BA");
    }
    else if (dNotu >= 70 && dNotu < 80)
    {
        Console.WriteLine("Harf Notunuz: BB");
    }
    else if (dNotu >= 60 && dNotu < 70)
    {
        Console.WriteLine("Harf Notunuz: CB");
    }
    else if (dNotu >= 50 && dNotu < 60)
    {
        Console.WriteLine("Harf Notunuz: CC");
    }
    else
    {
        Console.WriteLine("Harf Notunuz: FF");
    }
}
harfNotu(dNotu);
