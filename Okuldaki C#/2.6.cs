// 2. Yöntem

Console.Write("Notunuzu Giriniz: ");
int dNotu = Convert.ToInt32(Console.ReadLine());

static char harfNotu2(int dNotu)
{
    if (dNotu >= 90 && dNotu <= 100)
    {
        return 'A';
    }
    else if (dNotu >= 80 && dNotu < 90)
    {
        return 'B';
    }
    else if (dNotu >= 70 && dNotu < 80)
    {
        return 'C';
    }
    else if (dNotu >= 60 && dNotu < 70)
    {
        return 'D';
    }
    else
    {
        return 'F';
    }
}

Console.WriteLine("Harf Notunuz: " + harfNotu2(dNotu));
