using System; 
class GeometrikNesne // Geometrik nesneler için temel sınıf
{
    private string renk = "Kırmızı";   // varsayılan renk kırmızı
    private bool doluMu; // nesnenin doluluk durumu
    public static int nesneSayisi = 0; // oluşturulan nesne sayısını takip etmek için static değişken

    public GeometrikNesne() // varsayılan yapıcı
    {
        nesneSayisi++; // nesne sayısını artır
    }

    public GeometrikNesne(string renk) // renk parametresi ile nesne oluşturma
    {
        this.renk = renk; // nesnenin rengini ayarla
        nesneSayisi++; // nesne sayısını artır
    }

    public GeometrikNesne(string renk, bool doluMu) // renk ve doluluk durumu parametreleri ile nesne oluşturma
    {
        this.renk = renk; // nesnenin rengini ayarla
        this.doluMu = doluMu; // nesnenin doluluk durumunu ayarla
        nesneSayisi++; // nesne sayısını artır
    }

    public virtual void yazdir() // nesne bilgilerini yazdırmak için sanal metot
    {
        Console.WriteLine("Nesne sayısı: " + nesneSayisi);
    }

    public string getRenk() { return renk; } // nesnenin rengini almak için metot
    public void setRenk(string renk) { this.renk = renk; } // nesnenin rengini ayarlamak için metot
    public bool isDoluMu() { return doluMu; } // nesnenin doluluk durumunu almak için metot
    public void setDoluMu(bool doluMu) { this.doluMu = doluMu; } // nesnenin doluluk durumunu ayarlamak için metot
    public static int getNesneSayisi() { return nesneSayisi; } // oluşturulan nesne sayısını almak için static metot
}

class Ucgen : GeometrikNesne    // Üçgen sınıfı, GeometrikNesne sınıfından türetilmiştir
{
    private int solkenar; // üçgenin sol kenar uzunluğu
    private int sagkenar; // üçgenin sağ kenar uzunluğu
    private int taban; // üçgenin taban uzunluğu
    private int yukseklik; // üçgenin yüksekliği

    public Ucgen() : base() { } // varsayılan yapıcı, GeometrikNesne sınıfının varsayılan yapıcısını çağırır

    public Ucgen(int solkenar, int sagkenar, int taban, int yukseklik, string renk) // parametreli yapıcı, GeometrikNesne sınıfının renk parametreli yapıcısını çağırır
        : base(renk) // GeometrikNesne sınıfının renk parametreli yapıcısını çağırır
    {
        this.solkenar = solkenar; // üçgenin sol kenar uzunluğunu ayarlar
        this.sagkenar = sagkenar; // üçgenin sağ kenar uzunluğunu ayarlar
        this.taban = taban; // üçgenin taban uzunluğunu ayarlar
        this.yukseklik = yukseklik; // üçgenin yüksekliğini ayarlar
    }

    public double cevreHesapla() // üçgenin çevresini hesaplayan metot
    {
        return solkenar + sagkenar + taban; // üçgenin çevresi = sol kenar + sağ kenar + taban
    }

    public double alanHesapla() // üçgenin alanını hesaplayan metot
    {   
        return (taban * yukseklik) / 2.0; // üçgenin alanı = (taban * yükseklik) / 2
    }

    public override void yazdir() // GeometrikNesne sınıfının yazdir() metodunu geçersiz kılar ve üçgenin bilgilerini yazdırır
    {
        Console.WriteLine("Üçgen çevresi: " + cevreHesapla()); // üçgenin çevresini yazdırır
        Console.WriteLine("Üçgen alanı: " + alanHesapla()); // üçgenin alanını yazdırır
        Console.WriteLine("Üçgen rengi: " + getRenk()); // üçgenin rengini yazdırır
        Console.WriteLine("Toplam nesne sayısı: " + getNesneSayisi()); // oluşturulan toplam nesne sayısını yazdırır
    }
}

class Kare : GeometrikNesne // Kare sınıfı, GeometrikNesne sınıfından türetilmiştir
{
    private int kenar; // karenin kenar uzunluğu
    public Kare() : base() { } // varsayılan yapıcı, GeometrikNesne sınıfının varsayılan yapıcısını çağırır

    public Kare(int kenar) : base() // parametreli yapıcı, GeometrikNesne sınıfının varsayılan yapıcısını çağırır
    {
        this.kenar = kenar; // karenin kenar uzunluğunu ayarlar
    }

    public Kare(int kenar, string renk) : base(renk) // parametreli yapıcı, GeometrikNesne sınıfının renk parametreli yapıcısını çağırır
    {
        this.kenar = kenar; // karenin kenar uzunluğunu ayarlar
    }

    public double cevreHesapla() // karenin çevresini hesaplayan metot
    {
        return 4 * kenar; // karenin çevresi = 4 * kenar
    }

    public double alanHesapla() // karenin alanını hesaplayan metot
    {
        return kenar * kenar; // karenin alanı = kenar * kenar
    }

    public override void yazdir() // GeometrikNesne sınıfının yazdir() metodunu geçersiz kılar ve karenin bilgilerini yazdırır
    {
        Console.WriteLine("Kare çevresi: " + cevreHesapla()); // karenin çevresini yazdırır
        Console.WriteLine("Kare alanı: " + alanHesapla()); // karenin alanını yazdırır
        Console.WriteLine("Kare rengi: " + getRenk());  // karenin rengini yazdırır
        Console.WriteLine("Toplam nesne sayısı: " + getNesneSayisi()); // oluşturulan toplam nesne sayısını yazdırır
    }
}

class Program // Program sınıfı, uygulamanın giriş noktası
{
    static void Main() // Main metodu, uygulamanın başlangıç noktası
    {
        Ucgen u = new Ucgen(3, 4, 5, 3, "Mavi"); // renk verilmedi → Kırmızı
        Kare k = new Kare(4);   // renk verilmedi → Kırmızı

        u.yazdir(); // üçgenin bilgilerini yazdır
        Console.WriteLine(); // boş satır
        k.yazdir(); // karenin bilgilerini yazdır
    }
}