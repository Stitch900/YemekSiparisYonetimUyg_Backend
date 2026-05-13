Visual Studio ortamında C# ASP.NET Core Web API kullanılarak geliştirilen Backend projesi için sade ve teknik odaklı çalışma mantığı ile tanıtım metni aşağıdadır:
Yemek Sipariş Sistemi - Backend (Web API) Projesi

Bu proje, sistemin iş mantığını, veritabanı yönetimini ve güvenliğini sağlayan merkezi sunucu yapılandırmasıdır. Visual Studio üzerinden geliştirilen sistem, mobil ve frontend arayüzlerinden gelen talepleri işleyerek veritabanı ile senkronize bir şekilde çalışmaktadır.
Çalışma Mantığı ve Mimari

1. Sistem, istemci (client) tarafı ile sunucu tarafı arasındaki iletişimi RESTful API mimarisi üzerinden JSON formatında yürütmektedir. Arka plan çalışma mantığı şu temel süreçleri kapsar:

    Veri Yönetimi: Microsoft SQL Server üzerinde kurulan ilişkisel veritabanı yapısı, Entity Framework Core kullanılarak yönetilmektedir.

    İş Mantığı (Business Logic): İstemciden gelen talepler, Controller katmanında karşılanarak gerekli validasyonlardan geçirilir ve veritabanı katmanına iletilir.

    Kimlik Doğrulama: JWT (JSON Web Token) altyapısı sayesinde, her isteğin başında kullanıcı rolleri (Admin, Restoran Sahibi, Müşteri) ve oturum geçerliliği kontrol edilmektedir.

Teknik Görevler ve İşlevler 

Backend tarafındaki teknik karşılıklar şunlardır:
5. Ödeme ve İşlem Güvenliği

    Ödeme API Entegrasyonu: Müşteriden gelen ödeme taleplerini işleyerek veritabanında sipariş kaydı oluşturan sahte (mock) ödeme servisi yapısı kurulmuştur.

    İşlem (Transaction) Yönetimi: Ödeme onayı alınmadan siparişin veritabanına kaydedilmemesi sağlanarak veri tutarlılığı korunur.

6. Veritabanı ve API Dokümantasyonu (Swagger)

    Swagger OpenAPI: API üzerindeki tüm uç noktaların (endpoints) parametreleri, dönüş tipleri ve yetki gereksinimleri Swagger arayüzü ile dökümante edilmiştir.

    CRUD İşlemleri: Restoran, menü ve ürün yönetimi için gerekli olan oluşturma, listeleme, güncelleme ve silme (CRUD) API'leri standartlara uygun olarak yapılandırılmıştır.

7. Rol Bazlı Erişim Kontrolü

    Yetkilendirme: Admin kullanıcılarının restoran ekleme/silme, restoran sahiplerinin menü yönetme ve müşterilerin sipariş verme yetkileri sunucu tarafında kesin olarak ayrılmıştır.

    Güvenlik Protokolleri: Şifreler veritabanında açık metin yerine hashlenmiş bir şekilde saklanarak kullanıcı güvenliği optimize edilmiştir.

8. Dinamik Veri Filtreleme ve Sıralama

    Sıralama Mantığı: Restoran puan ortalamalarının sunucu tarafında hesaplanarak (puanA vs puanB) istemciye sıralı bir şekilde gönderilmesini sağlayan algoritmalar içerir.

    Arama Motoru: Veritabanı seviyesinde ürün ve restoran isimleri üzerinden hızlı filtreleme yapan SQL sorguları entegre edilmiştir.

Teknoloji Yığını:

    Framework: C# ASP.NET Core Web API

    Database: Microsoft SQL Server

    Tools: Visual Studio, Swagger UI
