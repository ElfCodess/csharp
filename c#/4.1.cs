/*
String Methods
1. Length : string tipindeki verinin uzunluğunu verir.
2. ToUpper() : string tipindeki veriyi büyük harfe çevirir.
3. ToLower() : string tipindeki veriyi küçük harfe çevirir.
4. Trim() : string tipindeki verinin başındaki ve sonundaki boşlukları kaldırır.
5. Replace() : string tipindeki verinin içindeki bir karakteri veya karakterleri başka bir karakter veya karakterlerle değiştirir.
6. Substring() : string tipindeki verinin belirli bir kısmını alır.
7. IndexOf() : string tipindeki verinin içindeki bir karakterin veya karakterlerin ilk geçtiği index numarasını verir.
8. LastIndexOf() : string tipindeki verinin içindeki bir karakterin veya karakterlerin son geçtiği index numarasını verir.
9. Contains() : string tipindeki verinin içindeki bir karakterin veya karakterlerin olup olmadığını kontrol eder.
10. StartsWith() : string tipindeki verinin belirli bir karakter veya karakterlerle başlayıp başlamadığını kontrol eder.
11. EndsWith() : string tipindeki verinin belirli bir karakter veya karakterlerle bitip bitmediğini kontrol eder.
12. Split() : string tipindeki veriyi belirli bir karakter veya karakterlerle ayırır ve bir dizi (array) olarak döndürür.
*/

string mesaj= "Elif Yavuz isimli kişi 21 yaşındadır.";
//             [0]   [1]   [2]    [3] [4]   [5]

int adet = mesaj.Length; // string tipindeki verinin uzunluğunu verir.
string buyukHarf = mesaj.ToUpper(); // string tipindeki veriyi büyük harfe çevirir.
string kucukHarf = mesaj.ToLower(); // string tipindeki veriyi küçük harfe çevirir.
string boslukKaldir = mesaj.Trim(); // string tipindeki verinin başındaki ve sonundaki boşlukları kaldırır.
string degistir = mesaj.Replace("Elif", "Zeynep Ebrar"); // string tipindeki verinin içindeki bir karakteri veya karakterleri başka bir karakter veya karakterlerle değiştirir.
string parca = mesaj.Substring(5, 5); // string tipindeki verinin belirli bir kısmını alır. (5. index'ten başlayarak 5 karakter alır.)
int index = mesaj.IndexOf("Yavuz"); // string tipindeki verinin içindeki bir karakterin veya karakterlerin ilk geçtiği index numarasını verir.
int sonIndex = mesaj.LastIndexOf("i"); // string tipindeki verinin içindeki bir karakterin veya karakterlerin son geçtiği index numarasını verir.
bool iceriyorMu = mesaj.Contains("isimli"); // string tipindeki verinin içindeki bir karakterin veya karakterlerin olup olmadığını kontrol eder.
bool basliyorMu = mesaj.StartsWith("Elif"); // string tipindeki verinin belirli bir karakter veya karakterlerle başlayıp başlamadığını kontrol eder.
bool bitiyorMu = mesaj.EndsWith("dır."); // string tipindeki verinin belirli bir karakter veya karakterlerle bitip bitmediğini kontrol eder.
string[] parcalar = mesaj.Split(' '); // string tipindeki veriyi belirli bir karakter veya karakterlerle ayırır ve bir dizi (array) olarak döndürür. (boşluk karakteri ile ayırır.) 

Console.WriteLine(adet); // çıktısı: 37
Console.WriteLine(buyukHarf); // çıktısı: ELIF YAVUZ ISIMLI KISI 21 YAŞINDADIR.
Console.WriteLine(kucukHarf); // çıktısı: elif yavuz isimli kişi 21 yaşındadır.
Console.WriteLine(boslukKaldir); // çıktısı: Elif Yavuz isimli kişi 21 yaşındadır.
Console.WriteLine(degistir); // çıktısı: Zeynep Ebrar Yavuz isimli kişi 21 yaşındadır.
Console.WriteLine(parca); // çıktısı: Yavuz
Console.WriteLine(index); // çıktısı: 5
Console.WriteLine(sonIndex); // çıktısı: 21
Console.WriteLine(iceriyorMu); // çıktısı: True
Console.WriteLine(basliyorMu); // çıktısı: True
Console.WriteLine(bitiyorMu); // çıktısı: True
Console.WriteLine(parcalar[0]); // çıktısı: Elif
Console.WriteLine(parcalar[1]); // çıktısı: Yavuz
Console.WriteLine(parcalar[2]); // çıktısı: isimli
Console.WriteLine(parcalar[3]); // çıktısı: kişi
Console.WriteLine(parcalar[4]); // çıktısı: 21
Console.WriteLine(parcalar[5]); // çıktısı: yaşındadır.