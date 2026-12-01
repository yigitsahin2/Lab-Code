# Lab-Code
Hafta 2
Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Cihaz sınıfı, bütün cihazların ortak özelliklerini (Kimlik, Ad, AcikMi) taşıyan soyut (abstract) bir üst sınıfa dönüştürüldü. Artık doğrudan Cihaz nesnesi oluşturulamıyor. Cihazın türü sınıfın kendisinden anlaşıldığı için ayrı tutulan Tur bilgisi kaldırıldı.

Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Her cihazın kendine özgü verisi ve davranışı var: lambanın parlaklığı, klimanın hedef sıcaklığı bulunuyor, güvenlik sistemi ise yalnızca açılıp kapatılıyor. Ortak özellikler üst sınıfta tutuldu; her alt sınıf açma, kapatma ve bilgi gösterme davranışını kendisi tanımladı.

IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Yalnızca bu iki cihazın değiştirilebilen bir ayar değeri var. Güvenlik sisteminde ayarlanacak bir değer olmadığı için bu arayüzü uygulamıyor.
