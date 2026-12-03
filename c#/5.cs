/*
Arrays (Diziler)
*/

var kursadlar = ".net 10 ile C# programlama dersleri".Split(" "); // Split metodu ile string tipindeki veriyi belirli bir karaktere göre böler ve diziye dönüştürür.
Console.WriteLine(kursadlar[0]); // .net
Console.WriteLine(kursadlar[1]); // 10
Console.WriteLine(kursadlar[2]); // ile
Console.WriteLine(kursadlar[3]); // C#

var kursadlar = ".net 10 ile C# programlama dersleri".Split(" ");
string[] isimler = new string[5]; // string tipinde 5 elemanlı bir dizi oluşturur.
isimler[0] = "Ali"; // dizinin 0. elemanına Ali değerini atar.
isimler[1] = "Veli"; // dizinin 1. elemanına Veli değerini atar.
isimler[2] = "Ayşe"; // dizinin 2. elemanına Ayşe değerini atar.
isimler[3] = "Mehmet"; // dizinin 3. elemanına Mehmet değerini atar.
isimler[4] = "Fatma"; // dizinin 4. elemanına Fatma değerini atar.
Console.WriteLine(isimler[0]); // Ali
Console.WriteLine(isimler[1]); // Veli
Console.WriteLine(isimler[2]); // Ayşe
Console.WriteLine(isimler[3]); // Mehmet
Console.WriteLine(isimler[4]); // Fatma

int[] sayilar = new int[5]; // int tipinde 5 elemanlı bir dizi oluşturur.
sayilar[0] = 10; // dizinin 0. elemanına 10 değerini atar.
sayilar[1] = 20; // dizinin 1. elemanına 20 değerini atar.
sayilar[2] = 30; // dizinin 2. elemanına 30 değerini atar.
sayilar[3] = 40; // dizinin 3. elemanına 40 değerini atar.
sayilar[4] = 50; // dizinin 4. elemanına 50 değerini atar.
Console.WriteLine(sayilar[0]); // 10
Console.WriteLine(sayilar[1]); // 20
Console.WriteLine(sayilar[2]); // 30
Console.WriteLine(sayilar[3]); // 40
Console.WriteLine(sayilar[4]); // 50

Console.WriteLine($"{sayilar[0]}: numaralı öğrencinin adı {isimler[0]}"); //Çıktı: 10: numaralı öğrencinin adı Ali
Console.WriteLine($"{sayilar[1]}: numaralı öğrencinin adı {isimler[1]}"); //Çıktı: 20: numaralı öğrencinin adı Veli
Console.WriteLine($"{sayilar[2]}: numaralı öğrencinin adı {isimler[2]}"); //Çıktı: 30: numaralı öğrencinin adı Ayşe
Console.WriteLine($"{sayilar[3]}: numaralı öğrencinin adı {isimler[3]}"); //Çıktı: 40: numaralı öğrencinin adı Mehmet
Console.WriteLine($"{sayilar[4]}: numaralı öğrencinin adı {isimler[4]}"); //Çıktı: 50: numaralı öğrencinin adı Fatma

string[] isimler = { "Ali", "Veli", "Ayşe", "Mehmet", "Fatma" }; // string tipinde 5 elemanlı bir dizi oluşturur ve değerlerini atar.
int [] sayilar = { 10, 20, 30, 40, 50 }; // int tipinde 5 elemanlı bir dizi oluşturur ve değerlerini atar.

Console.WriteLine($"{sayilar[0]}: numaralı öğrencinin adı {isimler[0]}"); //Çıktı: 10: numaralı öğrencinin adı Ali
Console.WriteLine($"{sayilar[1]}: numaralı öğrencinin adı {isimler[1]}"); //Çıktı: 20: numaralı öğrencinin adı Veli
Console.WriteLine($"{sayilar[2]}: numaralı öğrencinin adı {isimler[2]}"); //Çıktı: 30: numaralı öğrencinin adı Ayşe
Console.WriteLine($"{sayilar[3]}: numaralı öğrencinin adı {isimler[3]}"); //Çıktı: 40: numaralı öğrencinin adı Mehmet
Console.WriteLine($"{sayilar[4]}: numaralı öğrencinin adı {isimler[4]}"); //Çıktı: 50: numaralı öğrencinin adı Fatma