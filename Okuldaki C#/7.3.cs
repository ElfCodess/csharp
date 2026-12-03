// DateTime
DateTime simdi = DateTime.Now;
Console.WriteLine("Şu an: " + simdi);

Console.WriteLine ("Bugün: " + simdi.DayOfWeek);
Console.WriteLine ("Sadece Tarih: " + simdi.ToShortDateString());
Console.WriteLine ("Sadece Saat: " + simdi.ToShortTimeString());

simdi = simdi.AddYears(10);
Console.WriteLine("Gelecekte bugun: " + simdi);

DateTime dt = new DateTime(2024, 5, 15, 11, 10, 50);
Console.WriteLine("Tarih :  {0}", dt);

// süslü parantezle ilgili ufak bir örnek
int s1 = 10;
int s2 = 20;
Console.WriteLine("{0} + {1} = {2}", s1, s2, s1 + s2);

Console.WriteLine("{1} , {0} ",s1,s2);

//süslü parantezle ilgili ufak bir örnek
Random r1 = new Random();
Random r2 = new Random();

Console.WriteLine(r1.Next()); // 0 ile int.MaxValue arasında rastgele sayı üretir
Console.WriteLine(r1.Next(1000)); // 0 ile 1000 arasında rastgele sayı üretir
Console.WriteLine(r1.Next(50,100)); // 50 ile 100 arasında rastgele sayı üretir

for(int i=0; i<10; i++)
{
    Console.WriteLine(r1.Next(1000)); // 0 ile 1000 arasında rastgele sayı üretir
    Console.WriteLine(" ");
}
Console.WriteLine(    "");
for(int i=0; i<10; i++)
{
    Console.WriteLine(r2.Next(1000)); // 0 ile 1000 arasında rastgele sayı üretir
    Console.WriteLine(" ");
}

Console.WriteLine(new string('I Love You', 1000000)); 

for(int i=0; i<10; i++)
{
    Console.WriteLine(r1.Next(1000)); // 0 ile 1000 arasında rastgele sayı üretir
}