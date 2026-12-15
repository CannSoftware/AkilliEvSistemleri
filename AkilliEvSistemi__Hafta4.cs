#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    GuvenlikSistemi = 3
}

// Ayarlanabilir cihazlar icin interface olusturalim
interface IAyarlanabilir
{
    bool Ayarla(int deger);
}

// Bildirim gondermek icin interface olusturalim
interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

// Bildirimleri konsola yazdiran sinifimizi olusturalim
class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine("[BILDIRIM] " + mesaj);
    }
}

// Butun cihazlarin ortak ozelliklerini tasiyan soyut sinif olusturalim
abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public CihazTuru Tur { get; set; }
    public bool AcikMi { get; private set; }

    // Constructor olusturalim
    public Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    // Cihazi acma metodumuz
    public bool Ac()
    {
        if (AcikMi == true)
        {
            return false;
        }
        else
        {
            AcikMi = true;
            return true;
        }
    }

    // Cihazi kapatma metodumuz
    public bool Kapat()
    {
        if (AcikMi == false)
        {
            return false;
        }
        else
        {
            AcikMi = false;
            return true;
        }
    }

    // Alt siniflarda yeniden yazilabilen metotumuz
    public virtual void BilgileriGoster()
    {
        Console.WriteLine("----------------------");
        Console.WriteLine("Kimlik: " + Kimlik);
        Console.WriteLine("Ad: " + Ad);
        Console.WriteLine("Tur: " + Tur);

        if (AcikMi == true)
        {
            Console.WriteLine("Durum: Acik");
        }
        else
        {
            Console.WriteLine("Durum: Kapali");
        }
    }
}

// Lamba sinifi olusturalim
class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    // Constructor olusturalim
    public Lamba(int kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Lamba)
    {
        Parlaklik = 50;
    }

    // Parlaklik ayarlama metodumuz
    public bool Ayarla(int deger)
    {
        if (AcikMi == false)
        {
            return false;
        }
        else if (deger < 1 || deger > 100)
        {
            return false;
        }
        else
        {
            Parlaklik = deger;
            return true;
        }
    }

    // Lamba bilgilerini gosterelim
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Parlaklik: %" + Parlaklik);
    }
}

// Klima sinifi olusturalim
class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    // Constructor olusturalim
    public Klima(int kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Klima)
    {
        HedefSicaklik = 24;
    }

    // Sicaklik ayarlama metodumuz
    public bool Ayarla(int deger)
    {
        if (AcikMi == false)
        {
            return false;
        }
        else if (deger < 16 || deger > 30)
        {
            return false;
        }
        else
        {
            HedefSicaklik = deger;
            return true;
        }
    }

    // Klima bilgilerini gosterelim
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Hedef Sicaklik: " + HedefSicaklik + " C");
    }
}

// Guvenlik sistemi sinifi olusturalim
class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad)
        : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }
}

// Dosya kayit ve okuma islemlerinden sorumlu sinif
class DosyaKayitServisi
{
    private readonly string dosyaYolu = "islem_gecmisi.txt";

    public void Kaydet(string mesaj)
    {
        try
        {
            File.AppendAllText(dosyaYolu,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + mesaj + Environment.NewLine);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Kayit hatasi: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Dosya erisim hatasi: " + ex.Message);
        }
    }

    public void GecmisiGoster()
    {
        Console.WriteLine("\n--- ISLEM GECMISI ---");
        try
        {
            if (File.Exists(dosyaYolu))
            {
                string gecmis = File.ReadAllText(dosyaYolu);
                if (string.IsNullOrWhiteSpace(gecmis))
                    Console.WriteLine("Henuz kayit bulunmuyor.");
                else
                    Console.WriteLine(gecmis);
            }
            else
            {
                Console.WriteLine("Henuz kayit bulunmuyor.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("Okuma hatasi: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Dosya erisim hatasi: " + ex.Message);
        }
    }
}

// Butun senaryolarin ortak interface'i
interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad { get { return "Evden Cikis Senaryosu"; } }

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariGetir())
        {
            if (cihaz is Lamba || cihaz is Klima)
                yonetici.CihazKapat(cihaz.Kimlik);
            else if (cihaz is GuvenlikSistemi)
                yonetici.CihazAc(cihaz.Kimlik);
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    public string Ad { get { return "Gece Senaryosu"; } }

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariGetir())
        {
            if (cihaz is Lamba)
                yonetici.CihazKapat(cihaz.Kimlik);
            else if (cihaz is Klima)
            {
                yonetici.CihazAc(cihaz.Kimlik);
                yonetici.CihazAyarla(cihaz.Kimlik, 24);
            }
            else if (cihaz is GuvenlikSistemi)
                yonetici.CihazAc(cihaz.Kimlik);
        }
    }
}

// Cihazlarimizi yonetmek icin ayri bir sinif olusturalim
class CihazYoneticisi
{
    // Butun cihazlari tutmak icin liste
    private List<Cihaz> cihazlar = new List<Cihaz>();

    // Bildirim servisimizi tutalim
    private IBildirimServisi bildirimServisi;
    private DosyaKayitServisi dosyaKayitServisi;

    // Bildirim servisini constructor uzerinden disaridan alalim
    public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.dosyaKayitServisi = dosyaKayitServisi;

        // Baslangicta bulunan cihazlar
        cihazlar.Add(new Lamba(1, "Salon Lambasi"));
        cihazlar.Add(new Klima(2, "Yatak Odasi Klimasi"));
        cihazlar.Add(new GuvenlikSistemi(3, "Ev Alarmi"));
    }

    // Basarili islemleri hem bildirime hem dosyaya gonderelim
    private void IslemiBildirVeKaydet(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        dosyaKayitServisi.Kaydet(mesaj);
    }

    public IEnumerable<Cihaz> CihazlariGetir()
    {
        return cihazlar.AsReadOnly();
    }

    // Senaryonun turunu bilmeden interface uzerinden calistiralim
    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(this);
        IslemiBildirVeKaydet(senaryo.Ad + " calistirildi.");
    }

    // Kimlige gore cihaz bulma metodumuz
    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                return cihaz;
            }
        }

        return null;
    }

    // Cihazlari listeleme metodumuz
    public void CihazlariListele()
    {
        Console.WriteLine("\n--- CIHAZ LISTESI ---");

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    // Yeni cihaz ekleme metodumuz
    public void CihazEkle(int kimlik, string ad, int turSecimi)
    {
        if (kimlik <= 0)
        {
            Console.WriteLine("Gecersiz kimlik!");
            return;
        }

        // Ayni kimlige sahip cihaz var mi kontrol edelim
        if (CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimlige sahip cihaz zaten var!");
            return;
        }

        // Cihaz adi bos mu kontrol edelim
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adi bos olamaz!");
            return;
        }

        Cihaz yeniCihaz;

        // Secilen ture gore cihazimizi olusturalim
        if (turSecimi == 1)
        {
            yeniCihaz = new Lamba(kimlik, ad);
        }
        else if (turSecimi == 2)
        {
            yeniCihaz = new Klima(kimlik, ad);
        }
        else if (turSecimi == 3)
        {
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        }
        else
        {
            Console.WriteLine("Gecersiz cihaz turu!");
            return;
        }

        cihazlar.Add(yeniCihaz);

        // Cihaz basariyla eklendiyse bildirim gonderelim
        IslemiBildirVeKaydet(yeniCihaz.Ad + " sisteme eklendi.");
    }

    // Cihaz acma metodumuz
    public void CihazAc(int kimlik)
    {
        Cihaz? bulunanCihaz = CihazBul(kimlik);

        if (bulunanCihaz == null)
        {
            Console.WriteLine("Boyle bir cihaz bulunamadi!");
        }
        else
        {
            // Cihaz basariyla acildiysa bildirim gonderelim
            if (bulunanCihaz.Ac() == true)
            {
                IslemiBildirVeKaydet(bulunanCihaz.Ad + " acildi.");
            }
            else
            {
                Console.WriteLine("Bu cihaz zaten acik.");
            }
        }
    }

    // Cihaz kapatma metodumuz
    public void CihazKapat(int kimlik)
    {
        Cihaz? bulunanCihaz = CihazBul(kimlik);

        if (bulunanCihaz == null)
        {
            Console.WriteLine("Boyle bir cihaz bulunamadi!");
        }
        else
        {
            // Cihaz basariyla kapatildiysa bildirim gonderelim
            if (bulunanCihaz.Kapat() == true)
            {
                IslemiBildirVeKaydet(bulunanCihaz.Ad + " kapatildi.");
            }
            else
            {
                Console.WriteLine("Bu cihaz zaten kapali.");
            }
        }
    }

    // Cihaz ayarlama metodumuz
    public void CihazAyarla(int kimlik, int deger)
    {
        Cihaz? bulunanCihaz = CihazBul(kimlik);

        // Cihaz bulunamadiysa
        if (bulunanCihaz == null)
        {
            Console.WriteLine("Boyle bir cihaz bulunamadi!");
            return;
        }

        // Cihaz ayarlanabilir degilse
        if (!(bulunanCihaz is IAyarlanabilir))
        {
            Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
            return;
        }

        // Cihaz kapaliysa
        if (bulunanCihaz.AcikMi == false)
        {
            Console.WriteLine("Kapali cihaz ayarlanamaz!");
            return;
        }

        // Interface uzerinden ayarlama yapalim
        IAyarlanabilir ayarlanabilirCihaz =
            (IAyarlanabilir)bulunanCihaz;

        // Ayarlama basarili olduysa bildirim gonderelim
        if (ayarlanabilirCihaz.Ayarla(deger) == true)
        {
            if (bulunanCihaz is Lamba)
            {
                IslemiBildirVeKaydet(
                    bulunanCihaz.Ad + " parlakligi %" + deger + " olarak ayarlandi.");
            }
            else if (bulunanCihaz is Klima)
            {
                IslemiBildirVeKaydet(
                    bulunanCihaz.Ad + " " + deger + " dereceye ayarlandi.");
            }
        }
        else
        {
            // Gecersiz ayar yapildiysa kullaniciyi bilgilendirelim
            if (bulunanCihaz is Lamba)
            {
                Lamba lamba = (Lamba)bulunanCihaz;

                Console.WriteLine("Parlaklik 1-100 arasinda olmalidir!");
                Console.WriteLine("Mevcut parlaklik: %" + lamba.Parlaklik);
            }
            else if (bulunanCihaz is Klima)
            {
                Klima klima = (Klima)bulunanCihaz;

                Console.WriteLine("Sicaklik 16-30 derece arasinda olmalidir!");
                Console.WriteLine("Mevcut sicaklik: " + klima.HedefSicaklik + " C");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Bildirim servisimizi olusturalim
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();

        DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();

        // Bildirim servisini cihaz yoneticisine disaridan verelim
        CihazYoneticisi cihazYoneticisi =
            new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

        List<ISenaryo> senaryolar = new List<ISenaryo>();
        senaryolar.Add(new EvdenCikisSenaryosu());
        senaryolar.Add(new GeceSenaryosu());

        int secim;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== AKILLI EV SISTEMI =====");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");

            string? giris = Console.ReadLine();
            if (giris == null)
            {
                break;
            }

            if (!int.TryParse(giris, out secim))
            {
                Console.WriteLine("Lutfen sayi giriniz.");
                continue;
            }

            // 1 - Cihazlari listeleme
            if (secim == 1)
            {
                cihazYoneticisi.CihazlariListele();
            }

            // 2 - Yeni cihaz ekleme
            else if (secim == 2)
            {
                Console.Write("Cihaz kimligi giriniz: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                Console.Write("Cihaz adi giriniz: ");
                string ad = Console.ReadLine() ?? "";

                Console.WriteLine("Cihaz turunu seciniz:");
                Console.WriteLine("1 - Lamba");
                Console.WriteLine("2 - Klima");
                Console.WriteLine("3 - Guvenlik Sistemi");
                Console.Write("Tur: ");

                int turSecimi;

                if (!int.TryParse(Console.ReadLine(), out turSecimi))
                {
                    Console.WriteLine("Gecersiz cihaz turu!");
                    continue;
                }

                cihazYoneticisi.CihazEkle(kimlik, ad, turSecimi);
            }

            // 3 - Cihaz acma
            else if (secim == 3)
            {
                Console.Write("Acilacak cihazin kimligi: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                cihazYoneticisi.CihazAc(kimlik);
            }

            // 4 - Cihaz kapatma
            else if (secim == 4)
            {
                Console.Write("Kapatilacak cihazin kimligi: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                cihazYoneticisi.CihazKapat(kimlik);
            }

            // 5 - Cihaz ayarlama
            else if (secim == 5)
            {
                Console.Write("Ayarlanacak cihazin kimligi: ");
                int kimlik;

                if (!int.TryParse(Console.ReadLine(), out kimlik))
                {
                    Console.WriteLine("Gecersiz kimlik!");
                    continue;
                }

                // Ayarlanacak degeri kullanicidan alalim
                Console.Write("Yeni ayar degeri (Lamba: 1-100, Klima: 16-30): ");

                int deger;

                if (!int.TryParse(Console.ReadLine(), out deger))
                {
                    Console.WriteLine("Gecersiz deger girdiniz!");
                    continue;
                }

                cihazYoneticisi.CihazAyarla(kimlik, deger);
            }

            // 6 - Senaryo calistirma
            else if (secim == 6)
            {
                Console.WriteLine("--- SENARYOLAR ---");
                for (int i = 0; i < senaryolar.Count; i++)
                {
                    Console.WriteLine((i + 1) + " - " + senaryolar[i].Ad);
                }
                Console.Write("Senaryo seciniz: ");
                int senaryoSecimi;
                if (!int.TryParse(Console.ReadLine(), out senaryoSecimi) ||
                    senaryoSecimi < 1 || senaryoSecimi > senaryolar.Count)
                {
                    Console.WriteLine("Gecersiz senaryo secimi!");
                    continue;
                }
                cihazYoneticisi.SenaryoCalistir(senaryolar[senaryoSecimi - 1]);
            }
            // 7 - Islem gecmisini gosterme
            else if (secim == 7)
            {
                dosyaKayitServisi.GecmisiGoster();
            }
            // 0 - Cikis
            else if (secim == 0)
            {
                Console.WriteLine("Program kapatiliyor...");
                break;
            }
            else
            {
                Console.WriteLine("Gecersiz secim yaptiniz!");
            }
        }
    }
}
