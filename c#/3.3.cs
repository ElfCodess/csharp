/*
Nullable Types
*/

int? maas = null; // Nullable int tipinde bir değişken tanımlandı ve null değeri atandı.    
bool? aktifMi = null; // Nullable bool tipinde bir değişken tanımlandı ve null değeri atandı.

Console.WriteLine(maas.HasValue); // False çıktısı gelir.
Console.WriteLine(maas.GetValueOrDefault()); // 0 çıktısı gelir.
Console.WriteLine(aktifMi.HasValue); // False çıktısı gelir.
Console.WriteLine(aktifMi.GetValueOrDefault()); // False çıktısı gelir.
 
