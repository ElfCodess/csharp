/*
Veri Tipi Dönüşümü
*/

Console.Write("1.sayı: ");
var sayi1 = Convert.ToInt32(Console.ReadLine());

Console.Write("2.sayı: ");
var sayi2 = Convert.ToInt32(Console.ReadLine());

var toplam = sayi1 + sayi2; 
Console.WriteLine(toplam); 

/*
Veri Dönüşümü
    1. Convert.ToInt32() : string tipindeki veriyi int tipine dönüştürür.
    2. Convert.ToDouble() : string tipindeki veriyi double tipine dönüştürür.
    3. Convert.ToDecimal() : string tipindeki veriyi decimal tipine dönüştürür.
    4. Convert.ToString() : int, double, decimal tipindeki veriyi string tipine dönüştürür.
    5. Convert.ToBoolean() : string tipindeki veriyi boolean tipine dönüştürür.
*/
/*
Veri Dönüşümü
implicit casting (kapalı dönüşüm): Bir veri tipinin başka bir veri tipine dönüştürülmesi sırasında, veri kaybı olmadan ve programcı tarafından açıkça belirtilmeden gerçekleşen dönüşümdür. 
  Örneğin, int tipindeki bir değişkenin double tipine dönüştürülmesi implicit casting ile gerçekleşir.
  => Bilinçsiz tür dönüşümü, veri kaybına neden olabilir. Bu nedenle, implicit casting kullanırken dikkatli olunmalıdır.
explicit casting (açık dönüşüm): Bir veri tipinin başka bir veri tipine dönüştürülmesi sırasında, veri kaybı olabileceği durumlarda programcı tarafından açıkça belirtilen dönüşümdür.
  Örneğin, double tipindeki bir değişkenin int tipine dönüştürülmesi explicit casting ile gerçekleşir.
    => Bilinçli tür dönüşümü, veri kaybını önlemek için kullanılır. Bu nedenle, explicit casting kullanırken dikkatli olunmalıdır.
*/
int a = 10;
long b = a; 

long c = 20;
int d = (int)c;

double e = 20.5;
float f = (float)e;

double g = 10.5;
int h = (int)g; // 10.5 => 10  

int x = 10;
string y = x.ToString(); // int tipindeki x değişkenini string tipine dönüştürür.

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);
Console.WriteLine(d);
Console.WriteLine(e);
Console.WriteLine(f);
Console.WriteLine(g);
Console.WriteLine(h);
Console.WriteLine(x);
Console.WriteLine(y);