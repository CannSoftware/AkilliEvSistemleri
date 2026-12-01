Hafta 2 - Akıllı Ev Sistemi

Bu hafta birinci haftada yaptığım akıllı ev sistemi projesini geliştirdim. Cihazlara kendi türlerine göre ayar yapabilme özelliği ekledim.

 Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Birinci haftada bütün cihazları Cihaz sınıfından oluşturuyordum. Bu hafta Cihaz sınıfını abstract (soyut) sınıfa dönüştürdüm. Kimlik, Ad, Tur ve AcikMi gibi ortak özellikleri bu sınıfta tutmaya devam ettim. Lamba, Klima ve GuvenlikSistemi sınıflarını Cihaz sınıfından türettim.

 Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Her cihazın farklı özellikleri olduğu için ayrı sınıflar oluşturdum. Lambaya parlaklık, klimaya hedef sıcaklık özelliği ekledim. Güvenlik sisteminin ise sadece açılıp kapanmasını sağladım. Böylece her cihazın kendine ait özelliklerini kendi sınıfında tutmuş oldum.

 IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Lamba ve klimanın değiştirilebilen ayarları olduğu için IAyarlanabilir interface'ini bu iki sınıfta kullandım. Güvenlik sisteminin ekstra bir ayarı olmadığı için bu sınıfta interface'i kullanmadım.

### Bu hafta eklenen özellikler

Lambanın parlaklığı 1-100 arasında ayarlanabiliyor.
Klimanın hedef sıcaklığı 16-30 derece arasında ayarlanabiliyor.
Kapalı cihazların ayarlanması engellendi.
Geçersiz değer girildiğinde önceki ayar korunuyor.
Cihazlar açılıp kapatıldığında ayarları değişmiyor.
Menüye Cihaz Ayarla seçeneği eklendi.
