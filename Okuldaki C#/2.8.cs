// Ebob (Obeb)
/*
 Ebob(10,20) = 10

10 -> 2,5,10
20 -> 2,4,5,10,20

*/

Console.Write("Sayi 1: ");
int sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Sayi 2: ");
int sayi2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("iki sayının EBOB'u: " + ebob(sayi1, sayi2));

static int ebob(int sayi1, int sayi2)
{
    int ebobu = 1;
    for (int i = 1; i <= sayi1 && i <= sayi2; i++)
    {
        if (sayi1 % i == 0 && sayi2 % i == 0)  // 10 % 10 ==0 && 20 % 10 == 0
        {
            ebobu = i; // ebob = 1, 2, 5, 10
        }
    }
    return ebobu;  // ebob = 10
}

// Girilen sayının rakamları toplamını bulan program

Console.Write("Sayi: ");
int sayi = Convert.ToInt32(Console.ReadLine());

// 45 -> 4+5 = 9
