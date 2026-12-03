/* 
    C# Veri Tipleri

    Value Type 
     Tam sayı:             byte, sbyte, short, ushort, int, uint, long, ulong
     Ondalıklı sayı:       float, double, decimal
     Diğer veri tipleri:   char, boolean, struct, enum
    
    Reference Type
        string, object, dynamic, class, interface, delegate
*/

int sayi1 = 10; // int veri tipi, tam sayı değerlerini tutar.
byte sayi2 = 255; // byte veri tipi, 0-255 arası tam sayı değerlerini tutar.
float sayi3 = 3.14f; // float veri tipi, ondalıklı sayı değerlerini tutar. 'f' eklenmesi gerekir.
double sayi4 = 3.14159265359; // double veri tipi, ondalıklı sayı değerlerini tutar. Daha hassas ve geniş bir aralık sunar. İsteğe bağlı 'd' eklenebilir.
decimal sayi5 = 3.141592653589793238462643383279502m; // decimal veri tipi, ondalıklı sayı değerlerini tutar. Daha hassas ve geniş bir aralık sunar. 'm' eklenmesi gerekir.   
string metin = "Hi Guys!"; // string veri tipi, metin değerlerini tutar.
var satisDurumu = true; // boolean veri tipi, true veya false değerlerini tutar.

Console.WriteLine(sayi1);
Console.WriteLine(sayi2);
Console.WriteLine(sayi3);
Console.WriteLine(sayi4);
Console.WriteLine(sayi5);
Console.WriteLine(metin);
Console.WriteLine(satisDurumu);

/*
Stack ve Heap
    Stack: Değer tipleri (Value Type) stack üzerinde tutulur. Stack, LIFO (Last In First Out) mantığı ile çalışır. 
    Heap: Referans tipleri (Reference Type) heap üzerinde tutulur. Heap, RAM üzerinde daha büyük bir alanı kapsar ve daha uzun ömürlüdür.
*/
/* 
    Değer Tipleri (Value Type) ve Referans Tipleri (Reference Type) arasındaki farklar:
    1. Değer tipleri stack üzerinde tutulur, referans tipleri heap üzerinde tutulur.
    2. Değer tipleri kopyalandığında, yeni bir kopya oluşturulur ve orijinal değer değiştirildiğinde kopya etkilenmez. 
       Referans tipleri kopyalandığında, yeni bir referans oluşturulur ve orijinal değer değiştirildiğinde kopya da etkilenir.
    3. Değer tipleri daha hızlıdır, referans tipleri daha yavaştır.
    4. Değer tipleri daha az bellek kullanır, referans tipleri daha fazla bellek kullanır.
*/