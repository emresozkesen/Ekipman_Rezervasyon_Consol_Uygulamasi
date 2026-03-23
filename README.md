# 📦 Ekipman Rezervasyon Konsol Uygulaması

Bu proje, C# kullanılarak geliştirilmiş basit bir konsol tabanlı ekipman yönetim ve rezervasyon simülasyonudur. Sistem, bir öğrencinin belirli bir ekipmanı kullanma sürecini ve bu ekipmana ait bilgileri nesne yönelimli yapı ile modellemektedir.

## ⚙️ Programın Çalışma Mantığı

1. Ogrenci sınıfından bir nesne oluşturulur.
2. Öğrenciye ait bilgiler (adi, soyadi, no) atanır.
3. Sistem içerisindeki diğer sınıflar otomatik olarak nesne içinde oluşturulur.
4. Her sınıf kendi verisini getter metodları ile dışarı verir.
5. Console üzerinden tüm bilgiler kullanıcıya gösterilir.

## 🧱 Kullanılan Yapılar

### Class (Sınıf Yapısı)

* Ogrenci → Ana yapı, diğer tüm sınıfları içerir
* Urun → Ekipman bilgisi
* UrunId → Ürün kodu
* Rezervasyon → Ödünç alma, iade ve müsaitlik durumu
* Bakım → Ekipmanın bakım durumu
* Oncekı → Önceki kullanıcı bilgileri
* Kurallar → Kullanım şartları

### OOP Kullanımı

* Encapsulation: Değişkenler private tutulmuş, getter metodları ile erişim sağlanmıştır.
* Composition: Ogrenci sınıfı içinde diğer sınıflar nesne olarak tanımlanmıştır.

## 🖥️ Örnek Çıktı

Ekipman : Tornavida
Kod : 28
Ödünç Alma: Tamamlandı
İade: Henüz Yapılmadı
Müsaitlik: Mevcut
Bakım : Kontrol Edildi
Önceki Kullanıcı Adı : Kaan
Önceki Kullanıcı Soyad : Sözkesen
Önceki Kullanıcı Süresi : 1 Ay
Eğitim Şartı: Lise mezunu olmalı
Maksimum Kullanım Süresi: 2 Ay

## ⚠️ Notlar

* Oncekı sınıfı birden fazla amaç için kullanılmıştır, ayrıştırılabilir.
* Setter metodları private olduğu için dışarıdan veri değiştirilemez.
* Property yerine klasik getter/setter kullanılmıştır.
* Rezervasyon sınıfı birden fazla sorumluluk taşımaktadır.

## 🔧 Geliştirme Önerileri

* Property kullanımına geç (get; set;)
* Enum ile durum yönetimi yap
* Constructor kullanarak başlangıç değerleri ata
* Sınıfları daha küçük ve sorumluluk odaklı hale getir
* Birden fazla ekipman için liste yapısı ekle

## 🎯 Amaç

Bu proje, nesne yönelimli programlama (OOP), class yapısı ve encapsulation mantığını öğrenmek amacıyla geliştirilmiştir.
