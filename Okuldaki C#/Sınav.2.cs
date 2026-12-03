using System; // Araclar için temel sınıf

class Arac // Araclar için temel sınıf
{
    private string marka = "Bilinmiyor";   // varsayılan marka
    private int hiz; // aracın hızı
    public static int aracSayisi = 0; // oluşturulan araç sayısını takip etmek için static değişken

    public Arac() // varsayılan yapıcı
    {
        aracSayisi++; // araç sayısını artır
    }
/* Burada ne yaptık?
class Arac, araçlar için temel bir sınıf olarak tanımlanmıştır. Bu sınıfın içinde marka ve hız gibi özellikler bulunmaktadır. Ayrıca, oluşturulan araç sayısını takip etmek için static bir değişken olan aracSayisi kullanılmıştır.
*/
    public Arac(string marka) // marka parametresi ile araç oluşturma
    {
        this.marka = marka; // aracın markasını ayarla
        aracSayisi++; // araç sayısını artır
    }
/* Burada ne yaptık?
Bu yapıcı, bir marka parametresi alır ve aracın markasını ayarlar.
aracSayisi değişkenini artırarak oluşturulan araç sayısını takip eder.
*/
    public Arac(string marka, int hiz) // marka ve hız parametreleri ile araç oluşturma
    {
        this.marka = marka; // aracın markasını ayarla
        this.hiz = hiz; // aracın hızını ayarla
        aracSayisi++; // araç sayısını artır
    }
    /* Burada ne yaptık?
Bu yapıcı, marka ve hız parametrelerini alır ve aracın markasını ve hızını ayarlar.
aracSayisi değişkenini artırarak oluşturulan araç sayısını takip eder.
*/
    public virtual void yazdir()
    {
        Console.WriteLine("Araç sayısı: " + aracSayisi);
    }

    public string getMarka() { return marka; }
    public void setMarka(string marka) { this.marka = marka; }
    public int getHiz() { return hiz; }
    public void setHiz(int hiz) { this.hiz = hiz; }
    public static int getAracSayisi() { return aracSayisi; }
}

class Araba : Arac
{
    private int kapiSayisi;
    private double fiyat;

    public Araba() : base() { }

    public Araba(int kapiSayisi, double fiyat, string marka) : base(marka)
    {
        this.kapiSayisi = kapiSayisi;
        this.fiyat = fiyat;
    }

    public double vergiHesapla()
    {
        return fiyat * 0.18;
    }

    public override void yazdir()
    {
        Console.WriteLine("Araba markası: " + getMarka());
        Console.WriteLine("Araba vergisi: " + vergiHesapla());
        Console.WriteLine("Toplam araç sayısı: " + getAracSayisi());
    }
}

class Motosiklet : Arac
{
    private int motorHacmi;
    private double fiyat;

    public Motosiklet() : base() { }

    public Motosiklet(int motorHacmi, double fiyat, string marka) : base(marka)
    {
        this.motorHacmi = motorHacmi;
        this.fiyat = fiyat;
    }

    public double vergiHesapla()
    {
        return fiyat * 0.10;
    }

    public override void yazdir()
    {
        Console.WriteLine("Motosiklet markası: " + getMarka());
        Console.WriteLine("Motosiklet vergisi: " + vergiHesapla());
        Console.WriteLine("Toplam araç sayısı: " + getAracSayisi());
    }
}

class Program
{
    static void Main()
    {
        Araba a = new Araba(4, 1000000, "Toyota");
        Motosiklet m = new Motosiklet(600, 300000, "Yamaha");

        a.yazdir();
        Console.WriteLine();
        m.yazdir();
    }
}