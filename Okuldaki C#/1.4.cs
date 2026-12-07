// 3)  Klavyeden girilen iki sayının toplamını
// ekrana yazdıran C# programını yazınız.

Console.Write("Sayi 1: ");
int sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Sayi 2: ");
int sayi2 = Convert.ToInt32(Console.ReadLine());

int toplam = sayi1 + sayi2;
Console.WriteLine("Toplam : " + toplam);
