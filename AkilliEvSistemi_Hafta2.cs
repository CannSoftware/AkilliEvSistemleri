
using System;
using System.Collections.Generic;

enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    GuvenlikSistemi = 3
}

// Ayarlanabilir cihazlar icin interface olusturalim
interface IAyarlanabilir
{
    void Ayarla(int deger);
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
    public void Ac()
    {
        if (AcikMi == true)
        {
            Console.WriteLine("Bu cihaz zaten acik.");
        }
        else
        {
            AcikMi = true;
            Console.WriteLine(Ad + " acildi.");
        }
    }

    // Cihazi kapatma metodumuz
    public void Kapat()
    {
        if (AcikMi == false)
        {
            Console.WriteLine("Bu cihaz zaten kapali.");
        }
        else
        {
            AcikMi = false;
            Console.WriteLine(Ad + " kapatildi.");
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
    public void Ayarla(int deger)
    {
        if (AcikMi == false)
        {
            Console.WriteLine("Kapali lamba ayarlanamaz!");
        }
        else if (deger < 1 || deger > 100)
        {
            Console.WriteLine("Parlaklik 1-100 arasinda olmalidir!");
            Console.WriteLine("Mevcut parlaklik: %" + Parlaklik);
        }
        else
        {
            Parlaklik = deger;
            Console.WriteLine("Parlaklik %" + Parlaklik + " olarak ayarlandi.");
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
    public void Ayarla(int deger)
    {
        if (AcikMi == false)
        {
            Console.WriteLine("Kapali klima ayarlanamaz!");
        }
        else if (deger < 16 || deger > 30)
        {
            Console.WriteLine("Sicaklik 16-30 derece arasinda olmalidir!");
            Console.WriteLine("Mevcut sicaklik: " + HedefSicaklik + " C");
        }
        else
        {
            HedefSicaklik = deger;
            Console.WriteLine("Hedef sicaklik " + HedefSicaklik + " C olarak ayarlandi.");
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

class Program
{
    static void Main(string[] args)
    {
        // Butun cihazlari tutmak icin liste
        List<Cihaz> cihazlar = new List<Cihaz>();

        // Baslangicta bulunan cihazlar
        cihazlar.Add(new Lamba(1, "Salon Lambasi"));
        cihazlar.Add(new Klima(2, "Yatak Odasi Klimasi"));
        cihazlar.Add(new GuvenlikSistemi(3, "Ev Alarmi"));

        int secim = 0;

        while (secim != 6)
        {
            Console.WriteLine();
            Console.WriteLine("===== AKILLI EV SISTEMI =====");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Cikis");
            Console.Write("Seciminiz: ");

            if (!int.TryParse(Console.ReadLine(), out secim))
            {
                Console.WriteLine("Lutfen sayi giriniz.");
                continue;
            }

            // 1 - Cihazlari listeleme
            if (secim == 1)
            {
                Console.WriteLine("\n--- CIHAZ LISTESI ---");

                foreach (Cihaz cihaz in cihazlar)
                {
                    cihaz.BilgileriGoster();
                }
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

                bool varMi = false;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        varMi = true;
                        break;
                    }
                }

                if (varMi == true)
                {
                    Console.WriteLine("Bu kimlige sahip cihaz zaten var!");
                }
                else
                {
                    Console.Write("Cihaz adi giriniz: ");
                    string ad = Console.ReadLine();

                    Console.WriteLine("Cihaz turunu seciniz:");
                    Console.WriteLine("1 - Lamba");
                    Console.WriteLine("2 - Klima");
                    Console.WriteLine("3 - Guvenlik Sistemi");
                    Console.Write("Tur: ");

                    int turSecimi;

                    if (!int.TryParse(Console.ReadLine(), out turSecimi)
                        || turSecimi < 1 || turSecimi > 3)
                    {
                        Console.WriteLine("Gecersiz cihaz turu!");
                        continue;
                    }

                    Cihaz yeniCihaz;

                    if (turSecimi == 1)
                    {
                        yeniCihaz = new Lamba(kimlik, ad);
                    }
                    else if (turSecimi == 2)
                    {
                        yeniCihaz = new Klima(kimlik, ad);
                    }
                    else
                    {
                        yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    }

                    cihazlar.Add(yeniCihaz);

                    Console.WriteLine("Yeni cihaz eklendi.");
                }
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

                Cihaz bulunanCihaz = null;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        bulunanCihaz = cihaz;
                        break;
                    }
                }

                if (bulunanCihaz != null)
                {
                    bulunanCihaz.Ac();
                }
                else
                {
                    Console.WriteLine("Boyle bir cihaz bulunamadi!");
                }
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

                Cihaz bulunanCihaz = null;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        bulunanCihaz = cihaz;
                        break;
                    }
                }

                if (bulunanCihaz != null)
                {
                    bulunanCihaz.Kapat();
                }
                else
                {
                    Console.WriteLine("Boyle bir cihaz bulunamadi!");
                }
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

                Cihaz bulunanCihaz = null;

                foreach (Cihaz cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        bulunanCihaz = cihaz;
                        break;
                    }
                }

                // Cihaz bulunamadiysa
                if (bulunanCihaz == null)
                {
                    Console.WriteLine("Boyle bir cihaz bulunamadi!");
                    continue;
                }

                // Cihaz ayarlanabilir degilse
                if (!(bulunanCihaz is IAyarlanabilir))
                {
                    Console.WriteLine("Bu cihaz ayarlanabilir degildir!");
                    continue;
                }

                // Cihaz kapaliysa
                if (bulunanCihaz.AcikMi == false)
                {
                    Console.WriteLine("Kapali cihaz ayarlanamaz!");
                    continue;
                }

                // Cihaz turune gore deger isteme
                if (bulunanCihaz is Lamba)
                {
                    Console.Write("Yeni parlaklik degeri (1-100): ");
                }
                else if (bulunanCihaz is Klima)
                {
                    Console.Write("Yeni hedef sicaklik (16-30): ");
                }

                int deger;

                if (!int.TryParse(Console.ReadLine(), out deger))
                {
                    Console.WriteLine("Gecersiz deger girdiniz!");
                    continue;
                }

                // Interface uzerinden ayarlama
                IAyarlanabilir ayarlanabilirCihaz =
                    (IAyarlanabilir)bulunanCihaz;

                ayarlanabilirCihaz.Ayarla(deger);
            }

            // 6 - Cikis
            else if (secim == 6)
            {
                Console.WriteLine("Program kapatiliyor...");
            }
            else
            {
                Console.WriteLine("Gecersiz secim yaptiniz!");
            }
        }
    }
}
