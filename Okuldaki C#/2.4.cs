// iki sayından büyük olanı bulan program

Console.Write("Sayi 1: ");
int sayi1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Sayi 2: ");
int sayi2 = Convert.ToInt32(Console.ReadLine());

static int buyukSayi(int sayi1, int sayi2)
{
    if (sayi1 > sayi2)
    {
        return sayi1;
    }
    else
    {
        return sayi2;
    }
}
Console.WriteLine("Max: " + buyukSayi(sayi1, sayi2));
