Hafta 2 - Akıllı Ev Sistemi

Bu hafta birinci haftada yaptığım akıllı ev sistemi projesini geliştirdim. Cihazlara kendi türlerine göre ayar yapabilme özelliği ekledim.

 Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Birinci haftada bütün cihazları Cihaz sınıfından oluşturuyordum. Bu hafta Cihaz sınıfını abstract (soyut) sınıfa dönüştürdüm. Kimlik, Ad, Tur ve AcikMi gibi ortak özellikleri bu sınıfta tutmaya devam ettim. Lamba, Klima ve GuvenlikSistemi sınıflarını Cihaz sınıfından türettim.

 Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Her cihazın farklı özellikleri olduğu için ayrı sınıflar oluşturdum. Lambaya parlaklık, klimaya hedef sıcaklık özelliği ekledim. Güvenlik sisteminin ise sadece açılıp kapanmasını sağladım. Böylece her cihazın kendine ait özelliklerini kendi sınıfında tutmuş oldum.

 IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Lamba ve klimanın değiştirilebilen ayarları olduğu için IAyarlanabilir interface'ini bu iki sınıfta kullandım. Güvenlik sisteminin ekstra bir ayarı olmadığı için bu sınıfta interface'i kullanmadım.

Bu hafta eklenen özellikler

Lambanın parlaklığı 1-100 arasında ayarlanabiliyor.
Klimanın hedef sıcaklığı 16-30 derece arasında ayarlanabiliyor.
Kapalı cihazların ayarlanması engellendi.
Geçersiz değer girildiğinde önceki ayar korunuyor.
Cihazlar açılıp kapatıldığında ayarları değişmiyor.
Menüye Cihaz Ayarla seçeneği eklendi.

 3. Hafta Bildirim Sistemi

Bu hafta akilli ev sistemimize bildirim gonderme ozelligini ekledim.
Cihaz yonetimi ile bildirim gonderme islemlerini birbirinden ayirdim.
Basarili cihaz ekleme, acma, kapatma ve ayarlama islemlerinden sonra
bildirim gonderilmesini sagladim.

CihazYoneticisi neden olusturuldu?

Gecen hafta cihazlarla ilgili butun islemleri Program sinifi
icerisinde yapiyordum. Bu hafta cihaz ekleme, bulma, listeleme,
acma, kapatma ve ayarlama islemlerini CihazYoneticisi sinifina
tasidim. Boylece Program sinifinin sadece menu islemleriyle
ilgilenmesini sagladim ve kod tekrarini azalttim.

CihazYoneticisi neden dogrudan KonsolBildirimServisine bagli degildir?

Ileride konsol bildirimi yerine SMS veya baska bir bildirim
yontemi kullanabilmek icin IBildirimServisi interface'ini
olusturdum. Boylece bildirim yontemi degistiginde CihazYoneticisi
sinifinda degisiklik yapmam gerekmeyecek.

 Bildirim servisi neden constructor uzerinden verilmektedir?

CihazYoneticisi sinifinin bildirim servisini kendi icerisinde
olusturmamasi icin bildirim servisini constructor uzerinden
disaridan verdim. Bu yonteme Dependency Injection denir.
Boylece hangi bildirim servisinin kullanilacagini disaridan
belirleyebiliyorum.

Kullanilan SOLID prensipleri ve kullanim amaclari

1. Single Responsibility Principle  - Tek Sorumluluk Prensibi

Program sinifinin menu islemleriyle, CihazYoneticisi sinifinin
cihaz islemleriyle ve KonsolBildirimServisi sinifinin bildirim
gonderme islemleriyle ilgilenmesini sagladim.

2. Open/Closed Principle - Acik/Kapali Prensibi

IBildirimServisi interface'ini kullanarak CihazYoneticisi
sinifini degistirmeden yeni bildirim yontemleri ekleyebilecek
bir yapi olusturdum.

3. Liskov Substitution Principle - Liskov Yerine Gecme Prensibi

Lamba, Klima ve GuvenlikSistemi siniflarini Cihaz sinifindan
turettim. Boylece bu cihazlari Cihaz tipindeki listede
tutabildim ve ortak metotlari kullanabildim.

4. Interface Segregation Principle  - Arayuz Ayrimi Prensibi

IAyarlanabilir interface'ini sadece Lamba ve Klima siniflarinda
kullandim. GuvenlikSistemi sinifi ayarlanabilir olmadigi icin
bu interface'i kullanmadim.

5. Dependency Inversion Principle  - Bagimliligin Tersine Cevrilmesi Prensibi

CihazYoneticisi sinifini dogrudan KonsolBildirimServisi sinifina
baglamak yerine IBildirimServisi interface'ine bagladim.
Boylece somut bir sinif yerine soyut bir yapiya bagimli
olmasini sagladim.

Akıllı Ev Sistemi — Hafta 4 (Final)

Projenin amaci

akıllı ev cihazlarını nesneye yönelik programlama kullanarak yönetmek, otomasyon senaryoları uygulamak ve işlem geçmişini saklamak diyebiliriz.

Temel özellikler
 Lamba, klima ve güvenlik sistemi ekleme, listeleme, açma ve kapatma.
 Açık lambalarda %1–100 parlaklık, açık klimalarda 16–30 °C sıcaklık ayarı.
 Evden Çıkış: tüm lambalar ve klimalar kapanır, güvenlik sistemleri açılır.
 Gece: lambalar kapanır, klimalar açılıp 24 °C yapılır, güvenlik sistemleri açılır.
 Başarılı işlemler konsola bildirilir ve islem_gecmisi.txt dosyasına tarih ve saat ile eklenir. Önceki kayıtlar korunur. Cihaz durumları ise yeniden başlatıldığında başlangıç değerlerine döner.
 Geçersiz girişlerde kullanıcı uyarılır; program çalışmaya devam eder.

Kullanılan OOP kavramları

Soyutlama: Cihaz soyut sınıfı ortak cihaz özelliklerini tanımlar.
Kalıtım: Lamba, Klima ve GuvenlikSistemi, Cihaz sınıfından türetilir.
Kapsülleme: cihaz durumu ve ayar değerleri private set ile korunur.
Çok biçimlilik: BilgileriGoster metodu alt sınıflarda override edilir; senaryolar ISenaryo üzerinden çalıştırılır.
Interface: IAyarlanabilir, IBildirimServisi ve ISenaryo ortak sözleşmeler sağlar.

Kullanılan SOLID prensipleri

  SRP: cihaz yönetimi, bildirim, senaryo ve dosya işlemleri ayrı sınıflara ayrıldı.
  OCP: yeni senaryolar ISenaryo uygulanarak eklenebilir; mevcut senaryo çalıştırma metodu değişmez. Menü listesinin güncellenmesi gerekir.
  LSP: cihaz alt sınıfları ortak Cihaz türü üzerinden kullanılabilir.
  ISP: yalnızca ayarlanabilir cihazlar IAyarlanabilir interface'ini uygular.
  DIP: cihaz yöneticisi bildirim için somut sınıf yerine IBildirimServisi kullanır. Dosya servisi ise somut sınıf olarak enjekte edilir.

Programı çalıştırma

Visual Studio'da mevcut C# konsol projesini açın. C# 8 veya daha yeni bir sürüm kullanmanız gerekmektedir. 
Final kaynak kodunun projedeki tek Program ve cihaz sınıfı tanımlarını içerdiğinden emin olun. Ctrl + Shift + B ile derleyin, Ctrl + F5 ile sorunsuz şekilde çalıştırın.


1 - Cihazlari Listele
2 - Cihaz Ekle
3 - Cihaz Ac
4 - Cihaz Kapat
5 - Cihaz Ayarla
6 - Senaryo Calistir
7 - Islem Gecmisini Goster
0 - Cikis
