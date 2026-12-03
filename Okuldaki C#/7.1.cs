public class TV
{
    public int kanal;
    public int sesSeviyesi;
    public bool acikMi=false;

    public TV() { } //DEFAULT CONSTRUCTOR

    public void ac() {acikMi = true;
        Console.WriteLine("TV açıldı."); }
    public void kapat() {acikMi = false;
        Console.WriteLine("TV kapatıldı.");}

public void kanalAyarla(int yeniKanal)
{
    if(acikMi && yeniKanal <= 120 && yeniKanal >=1){
        kanal = yeniKanal;
        Console.WriteLine("Kanal" + "olarak ayarlandı");
    }
}
public void sesSeviyesiAyarla(int yeniSesSeviyesi)
{
    if(acikMi && yeniSesSeviyesi <=7 && yeniSesSeviyesi >=1){
        sesSeviyesi = yeniSesSeviyesi;
        Console.WriteLine("Ses seviyesi" + sesSeviyesi + "Olarak ayarlandı.");
    }
}

public void kanalYukari()
{
    if(acikMi && kanal<120)
    {
        kanal++;
        Console.WriteLine("Kanal" + kanal + "Olarak ayarlandı.");
    }
}

public void kanalAsagi()
{
    if(acikMi && kanal > 1)
    {
        kanal--;
        Console.WriteLine("Kanal" + kanal + "Olarak ayarlandı.");
    }
}

public void sesYukari()
{
    if(acikMi && sesSeviyesi < 7)
    {
        sesSeviyesi++;;
        Console.WriteLine("Ses seviyesi" + sesSeviyesi + "Olarak ayarlandı.");
    }
}

public void sesAsagi()
{
    if(acikMi && sesSeviyesi > 1)
    {
        sesSeviyesi--;
        Console.WriteLine("Ses seviyesi" + sesSeviyesi + "Olarak ayarlandı.");
    }
}
}