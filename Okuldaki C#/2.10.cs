static int rakamlariToplami1(int sayi)
{
    int toplam = 0;
    int birler = sayi % 10;  // 45 % 10 = 5
    int onlar = sayi / 10;   // 45 / 10 = 4
    toplam = birler + onlar;
    return toplam;
}
Console.WriteLine("Rakamlarının Toplamı: " + rakamlariToplami1(sayi));

static int rakamlariToplami2(int sayi)
{
    int toplam = 0;
    int birler = sayi % 10;  // 145 % 10 = 5
    int onlar = (sayi / 10) % 10;   // (145 / 10) % 10 = 14 % 10 = 4
    int yuzler = sayi / 100;  // 145 / 100 = 1
    toplam = birler + onlar + yuzler;
    return toplam;
}
Console.WriteLine("Rakamlarının Toplamı: " + rakamlariToplami2(sayi));
