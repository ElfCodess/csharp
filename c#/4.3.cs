/*
DateTime
*/

var simdi = DateTime.Now;  // Şu anki tarih ve saat bilgisini verir.
Console.WriteLine(simdi); // çıktısı: 20.06.2024 14:30:45 
Console.WriteLine(simdi.Year); // çıktısı: 2024
Console.WriteLine(simdi.Month); // çıktısı: 6
Console.WriteLine(simdi.Day); // çıktısı: 20
Console.WriteLine(simdi.DayOfWeek); // çıktısı: Thursday
Console.WriteLine(simdi.Hour); // çıktısı: 14
Console.WriteLine(simdi.Minute); // çıktısı: 30
Console.WriteLine(simdi.Second); // çıktısı: 45

DateTime dogumTarihi = new DateTime(2005, 4, 7, 17, 0, 0); // 7 Nisan 2005 tarihini temsil eder.
DateTime dogumTarihiSonraki = dogumTarihi.AddDays(5); // 7 Nisan 2005 tarihine 5 gün ekler ve yeni tarihi döndürür.
DateTime dogumTarihiOnceki = dogumTarihi.AddDays(-5); // 7 Nisan 2005 tarihinden 5 gün çıkarır ve yeni tarihi döndürür.
Console.WriteLine(dogumTarihi); // çıktısı: 07.04.2005 17:00:00
Console.WriteLine(dogumTarihiSonraki); // çıktısı: 12.04.2005 17:00:00
Console.WriteLine(dogumTarihiOnceki); // çıktısı: 02.04.2005 17:00:00

var fark = simdi - dogumTarihi; // simdi ile dogumTarihi arasındaki farkı verir.
Console.WriteLine(fark.TotalDays); // çıktısı: 7100.14:30:45, yani 7100 gün, 14 saat, 30 dakika ve 45 saniye fark vardır.
Console.WriteLine(fark.TotalHours); // çıktısı: 170403.75, yani 170403 saat fark vardır.
Console.WriteLine(fark.TotalMinutes); // çıktısı: 10224225, yani 10224225 dakika fark vardır.
Console.WriteLine(fark.TotalSeconds); // çıktısı: 613453500, yani 613453500 saniye fark vardır.