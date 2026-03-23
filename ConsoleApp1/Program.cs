Ogrenci o = new Ogrenci();
o.setAdi("Emre");
o.setSoyad("Sözkesen");
o.setNo(3191);
Console.WriteLine("Ekipman :" + o.Ekipman.GetEkipman());
Console.WriteLine("Kod :" + o.kod.Getkod());
Console.WriteLine("Ödünç Alma:" + o.OduncAlma.GetOduncAlma());
Console.WriteLine("İade:" + o.Iade.GetIade());
Console.WriteLine("Müsaitlik:" + o.Musaitlik.GetMusaitlik());
Console.WriteLine("Bakım :" + o.bakım.Getbakım());
Console.WriteLine("Önceki Kullanıcı Adı :" + o.ad.GetAd());
Console.WriteLine("Önceki Kullanıcı Soyad :" + o.ad.GetSoyad());
Console.WriteLine("Önceki Kullanıcı Süresi :" + o.ad.GetSure());
Console.WriteLine("Eğitim Şartı:" + o.EgıtımSartı.GetEgıtımSartı());
Console.WriteLine("Maksımum Kullanım Süresi:" + o.MaxKullanım.GetMaxKullanım());
public class Ogrenci
{
    private string adi;
    private string soyadi;
    private int no;
    public Urun Ekipman = new Urun();
    public UrunId kod = new UrunId();
    public Rezervasyon OduncAlma = new Rezervasyon();
    public Rezervasyon Iade = new Rezervasyon();
    public Rezervasyon Musaitlik = new Rezervasyon();
    public Bakım bakım = new Bakım();
    public Oncekı ad = new Oncekı();
    public Oncekı soyad = new Oncekı();
    public Oncekı sure = new Oncekı();
    public Kurallar EgıtımSartı = new Kurallar();
    public Kurallar MaxKullanım = new Kurallar();
    public void setAdi(string adi)
    {
        this.adi = adi;
    }
    public void setNo(int no)
    {
        this.no = no;
    }
    public void setSoyad(string soyadi)
    {
        this.soyadi = soyadi;
    }
    protected void ShowName()
    {
        Console.WriteLine(String.Format("Öğrencinin Adı:{0}", adi));
    }
    protected void ShowSoyad()
    {
        Console.WriteLine(String.Format("Öğrencinin soyad:{0}", soyadi));
    }
    protected void ShowNo()
    {
        Console.WriteLine(String.Format("Öğrencinin no:{0}", no));
    }

}

public class Urun
{
    string Ekipman = "Tornavida";
    
    public string GetEkipman()
    {
        return this.Ekipman;
    }

    private void SetEkipman(string Ekipman)
    {
        this.Ekipman = Ekipman;
    }
}


public class UrunId
{
    int kod = 28;

    public int Getkod()
    {
        return this.kod;
    }

    private void SetUrunId(int kod) 
    {
        this.kod = kod;
    }
}


public class Rezervasyon
{
    string OduncAlma  = "Tamamlandı";
    string Iade ="Henüz Yapılmadı";
    string Musaitlik ="Mevcut"; 


    public string GetOduncAlma()
    {
        return this.OduncAlma;
    } 
    public string GetIade()
    {
        return this.Iade;
    }
    public string GetMusaitlik()
    {
        return this.Musaitlik;
    } 
    private void SetOduncAlma(string OduncAlma)
    {
        this.OduncAlma = OduncAlma;
    }
    private void SetIade(string Iade)
    {
        this.Iade = Iade ;
    }
    private void SetMusaitlik(string Musaitlik)
    {
        this.Musaitlik = Musaitlik;
    }
}

public class Bakım
{
    string bakım = "Kontrol Edildi";
    public string Getbakım()
    {
        return this.bakım;
    }
    private void SetBakım(string bakım)
    {
        this.bakım = bakım;
    }
}

public class Oncekı
{
    string ad = "Kaan";
    string soyad = "Sözkesen";
    string sure = "1 Ay" ;

        public string GetAd()
    {
        return this.ad;
    }
    private void SetAd (string ad)
    {
        this.ad = ad;
    }
    public string GetSoyad()
    {
        return this.soyad;
    }
    private void SetSoyad(string soyad)
    {
        this.soyad = soyad;
    }
    public string GetSure()
    {
        return this.sure;
    }
    private void SetSure(string sure)
    {
        this.sure = sure;
    }
}


public class Kurallar
{
    string EgıtımSartı = "Lise mezunu olmalı";
    string MaxKullanım = "2 Ay";
    
    public string GetEgıtımSartı()
    {
        return this.EgıtımSartı;
    }
    private void SetEgıtımSartı(string EgıtımSartı)
    {
        this.EgıtımSartı = EgıtımSartı;
    }
    public string GetMaxKullanım()
    {
        return this.MaxKullanım;
    }
    private void SetMaxKullanım(string MaxKullanım)
    {
        this.MaxKullanım = MaxKullanım;
    }
}
