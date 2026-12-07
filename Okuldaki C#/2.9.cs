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

static int rakamlariToplami3(int sayi)  // 123
{
    int toplam = 0;
    while (sayi != 0)  // 0 dan farklı ise   // 123 != 0 , 12 != 0, 1 != 0, 0 != 0
    {
        int rakam = sayi % 10;  // 123 % 10 = 3 , 12 % 10 = 2, 1 % 10 = 1
        toplam += rakam;  // toplam = 0 + 3 + 2 + 1 
        sayi = sayi / 10;  //  sayi = 123 / 10 = 12  , 12 / 10 = 1, 1 / 10 = 0
    }
    return toplam;  // 6
}
Console.WriteLine("Rakamlarının Toplamı: " + rakamlariToplami3(sayi));
