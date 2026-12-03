/*
Dizi metotları ile ilgili örnekler
*/
/*
Dizilerdeki elemanları değiştirmek için SetValue metodu kullanılır.
SetValue metodu ile dizinin belirli bir indeksine yeni bir değer atanabilir.
*/
string[] isimler = { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya" }; // string tipinde 5 elemanlı bir dizi oluşturur ve değerlerini atar.
int[] plakalar = { 34, 6, 35, 16, 7 }; // int tipinde 5 elemanlı bir dizi oluşturur ve değerlerini atar.

isimler.SetValue("Adana", 2); // dizinin 2. elemanına Adana değerini atar.
Console.WriteLine(isimler[2]); // Adana
Console.WriteLine(isimler.Length); // 5
Console.WriteLine(Array.IndexOf(isimler, "Bursa")); // 3

Array.Sort(isimler); // diziyi alfabetik olarak sıralar.
Array.Sort(plakalar); // diziyi küçükten büyüğe sıralar.
Console.WriteLine(isimler.GetValue(0)); // Adana // dizinin 0. elemanını getirir.
Console.WriteLine(isimler.GetValue(1)); // Ankara // dizinin 1. elemanını getirir.
Console.WriteLine(plakalar.GetValue(0)); // 6 // dizinin 0. elemanını getirir.
Console.WriteLine(plakalar.GetValue(1)); // 7 // dizinin 1. elemanını getirir.

Array.Reverse(isimler); // diziyi tersine çevirir.
Array.Clear(plakalar, 0, 2); // dizinin 0. ve 1. elemanlarını temizler (null yapar).

Console.WriteLine(isimler[0]); // Antalya
Console.WriteLine(isimler[1]); // Bursa
Console.WriteLine(plakalar[0]); // 0
Console.WriteLine(plakalar[1]); // 0

