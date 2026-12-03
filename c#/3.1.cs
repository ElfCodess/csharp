/*
  Veri Tipi Dönüşümüne Neden İhtiyaç Duyarız?
    1. Farklı veri tipleri ile işlem yapmak istediğimizde, veri tiplerini birbirine dönüştürmemiz gerekebilir.
    2. Kullanıcıdan alınan veriler genellikle string tipindedir. Bu verileri sayısal işlemler için uygun veri tipine dönüştürmemiz gerekebilir.
    3. Veri tabanından çekilen veriler genellikle string tipindedir. Bu verileri sayısal işlemler için uygun veri tipine dönüştürmemiz gerekebilir.
    4. Farklı veri tipleri ile işlem yaparken, veri kaybını önlemek için veri tiplerini birbirine dönüştürmemiz gerekebilir.
*/
Console.Write("1.sayı: ");
var sayi1 = Console.ReadLine();

Console.Write("2.sayı: ");
var sayi2 = Console.ReadLine();

var toplam = sayi1 + sayi2; // string + string = string 
Console.WriteLine(toplam); // yani 10 + 20 = 1020 şeklinde gösterir.
