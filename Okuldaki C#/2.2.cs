// 2. Yöntem : Metod kullanarak

Console.Write("Sayi 1: ");
int sayi1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Sayi 2: ");
int sayi2 = Convert.ToInt32(Console.ReadLine());
static int toplam(int sayi1, int sayi2)
{   int toplam = 0;
    for (int i = sayi1; i <= sayi2; i++)
    {
        toplam += i;
    }
    return toplam;}
Console.WriteLine("Toplam : " + toplam(sayi1, sayi2));
