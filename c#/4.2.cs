// Uygulamalar
// 1
string kurs_adi = ".NET 10 ile C# Programlama Dili";

// 1- Kaç karaktere sahip
// 2- Hepsini küçük harf yapınız.
// 3- "." ile mi başlamaktadır?
// 4- C# bilgisi hangi konumda bulunmaktadır?
// 5- String "C#' bilgisi içeriyor mu?
// 6- 'Dili' kelimesi yerine 'Dersleri' yazınız (replace)

//1 
int karakterSayisi = kurs_adi.Length;
//2
string kucukHarf = kurs_adi.ToLower();
//3
bool basliyorMu = kurs_adi.StartsWith(".");
//4
int konum = kurs_adi.IndexOf("C#");
//5
bool iceriyorMu = kurs_adi.Contains("C#");
//6
string degistir = kurs_adi.Replace("Dili", "Dersleri");

Console.WriteLine(karakterSayisi); // çıktısı: 31
Console.WriteLine(kucukHarf); // çıktısı: .net 10 ile c# programlama dili
Console.WriteLine(basliyorMu); // çıktısı: True
Console.WriteLine(konum); // çıktısı: 12
Console.WriteLine(iceriyorMu); // çıktısı: True
Console.WriteLine(degistir); // çıktısı: .NET 10 ile C# Programlama Dersleri
