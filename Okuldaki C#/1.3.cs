// 2) Klavyeden girilen bir sayıyı 10 defa ekrana yazdıran C# programını 

Console.Write("Sayi: ");
int sayi = Convert.ToInt32(Console.ReadLine()); //Convert.ToInt32() metodu, kullanıcıdan alınan string türündeki sayıyı int türüne dönüştürür. 
for (int i = 0; i < 11; i++){ //for döngüsü, i=0'dan başlar, i<11 olduğu sürece döngü devam eder, her döngüde i 1 artar.
    Console.WriteLine(sayi);} //Console.WriteLine() metodu, sayıyı ekrana yazdırır.
