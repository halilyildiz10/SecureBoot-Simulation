# Secure Boot Simulation & Security Tools

Bu proje, bilgisayarın açılış sürecindeki güven zincirini (Chain of Trust) ve güvenli önyükleme (Secure Boot) mantığını simüle eden, Nesneye Yönelik Programlama (OOP) tabanlı eğitim amaçlı bir masaüstü uygulamasıdır.

## 🚀 Özellikler
* **Açılış Zinciri Simülasyonu:** Firmware, Bootloader, Kernel ve Sürücülerin sırayla doğrulanması.
* **Güvenlik Kontrolleri:** Hash doğrulama, dijital imza ve güvenilir anahtar (Key) kontrolleri.
* **Risk Analizi:** Her açılış senaryosu için dinamik risk puanı hesaplama.
* **Güvenlik Araçları (Security Tools):** Hash üretici, imza doğrulayıcı ve parola gücü analizörü.

## 🏗️ Mimari ve OOP Yaklaşımı
Proje, C# kullanılarak tamamen Nesneye Yönelik Programlama ilkelerine (Kalıtım, Çok Biçimlilik, Kapsülleme ve Soyutlama) bağlı kalınarak geliştirilmiştir. Her açılış bileşeni soyut bir `BootComponent` sınıfından türetilmiştir.

## 📂 Test Senaryoları
Sistem farklı durumları test etmek için JSON tabanlı senaryo yönetimini destekler:
* Normal Secure Boot (Başarılı)
* Unsigned Bootloader (Yüksek Risk - Engellendi)
* Tampered Kernel (Kritik Risk - Engellendi)
* Unknown Driver (Orta Risk - Uyarı)

## 👨‍💻 Geliştirici
**Halil İbrahim Yıldız** Bilgisayar Mühendisliği