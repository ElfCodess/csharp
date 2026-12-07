// klavyeden girilen iki sayı arasındaki sayıların
// toplamını bulan program

// 1. Yöntem : For döngüsü kullanarak

Console.Write("Sayi 1: ");
int sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Sayi 2: ");
int sayi2 = Convert.ToInt32(Console.ReadLine());
int toplam = 0;

for (int i = sayi1; i <= sayi2; i++)
{
    //toplam = toplam + i;
    toplam += i;
}
Console.WriteLine("Toplam : " + toplam);
