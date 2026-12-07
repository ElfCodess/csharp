// Arttırma Metodu

int x = 5;

Console.WriteLine("Metod çağrılmadan önce x in değeri: " + x);  // x = 5
arttir(x);  
Console.WriteLine("Metod çağrıldıktan sonra x in değeri: " + x);

static void arttir(int x)
{
    x++;
    Console.WriteLine("Metodun içindeki x in değeri: " + x); // x = 6
}
