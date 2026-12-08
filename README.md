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
