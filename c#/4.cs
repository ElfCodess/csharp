/* 
Strings: Karakter Dizileri - reference => null
*/

string ad = "Elif"; // string veri tipi, birden fazla karakteri tutar. Çift tırnak içinde yazılır.
string soyad = "Yavuz"; // string veri tipi, birden fazla karakteri tutar. Çift tırnak içinde yazılır.
string yas = "21"; // string veri tipi, birden fazla karakteri tutar. Çift tırnak içinde yazılır.

string mesaj = "Merhaba, benim adım " + ad + " " + soyad + " ve ben " + yas + " yaşındayım.";
Console.WriteLine(mesaj); 

// ya da 

Console.WriteLine("adı: ");
string? ad2 = Console.ReadLine(); // kullanıcıdan veri almak için kullanılır.
Console.WriteLine("soyadı: ");
string? soyad2 = Console.ReadLine(); // kullanıcıdan veri almak için kullanılır.
Console.WriteLine("yaşı: ");
string? yas2 = Console.ReadLine(); // kullanıcıdan veri almak için kullanılır.
Console.WriteLine("Merhaba, benim adım " + ad2 + " " + soyad2 + " ve ben " + yas2 + " yaşındayım.");

// string interpolation (string birleştirme) yöntemi ile de yapılabilir.
string mesaj2 =$"{ad2} {soyad2} isimli kişi {yas2} yaşındadır.";
Console.WriteLine(mesaj2);