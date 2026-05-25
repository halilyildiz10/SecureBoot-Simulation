# SecureStart Lab — Secure Boot Simulation / Security Tools
## OOP Nesneye Yönelik Programlama Proje Planı

> **Proje türü:** Eğitim amaçlı siber güvenlik simülasyonu  
> **Ana konu:** Secure Boot zinciri, hash doğrulama, dijital imza kontrolü, güvenlik risk analizi  
> **Önerilen dil:** C#  
> **Önerilen arayüz:** WPF veya Windows Forms  
> **Amaç:** Hem görsel olarak etkileyici hem de OOP prensiplerini güçlü gösteren kaliteli bir proje geliştirmek

---

## 1. Projenin Kısa Özeti

**SecureStart Lab**, bilgisayar açılışındaki Secure Boot mantığını eğitim amaçlı simüle eden bir masaüstü uygulamasıdır. Uygulama gerçek BIOS/UEFI ayarlarına veya gerçek işletim sistemi açılışına müdahale etmez. Bunun yerine Secure Boot sürecini nesneler üzerinden taklit eder.

Programda şu bileşenler bulunur:

```txt
Firmware / UEFI
      ↓
Bootloader
      ↓
Kernel
      ↓
Drivers
      ↓
Operating System
```

Her bileşen için şu kontroller yapılır:

- Hash değeri doğru mu?
- Dijital imza geçerli mi?
- Yayıncı güvenilir mi?
- Sertifika iptal edilmiş mi?
- Bileşen değiştirilmiş mi?
- Secure Boot zinciri devam etmeli mi?

Program bir hata bulursa boot sürecini durdurur, log üretir, risk skoru hesaplar ve kullanıcıya rapor gösterir.

---

## 2. Proje Amacı

Bu projenin amacı yalnızca çalışan bir program yapmak değil, aynı zamanda OOP dersinde kaliteli görünecek bir yapı ortaya çıkarmaktır.

Ana hedefler:

1. Secure Boot mantığını anlaşılır şekilde simüle etmek.
2. Chain of Trust yani güven zinciri kavramını göstermek.
3. Hash ve dijital imza doğrulama mantığını öğretmek.
4. Farklı güvenlik senaryolarını çalıştırmak.
5. Risk skoru ve güvenlik raporu üretmek.
6. OOP prensiplerini net şekilde kullanmak.
7. Görsel olarak etkileyici ve sunumda anlatması kolay bir proje yapmak.

---

## 3. Projenin Sınırları

Bu proje güvenli ve eğitim amaçlıdır.

### Programın yapacağı şeyler

- Secure Boot zincirini simüle eder.
- Örnek bileşenleri doğrular.
- Hash ve imza kontrolü yapar.
- Hatalı senaryoları simüle eder.
- Log ve rapor üretir.
- Güvenlik araçları sunar.

### Programın yapmayacağı şeyler

- Gerçek BIOS/UEFI ayarlarını değiştirmez.
- Gerçek Secure Boot ayarlarını açıp kapatmaz.
- Gerçek bootloader veya kernel dosyalarına müdahale etmez.
- Zararlı yazılım üretmez.
- Sisteme kalıcı değişiklik yapmaz.
- Saldırı aracı olarak çalışmaz.

Bu sınırların README dosyasında özellikle belirtilmesi gerekir.

---

## 4. Kullanılacak Teknolojiler

```txt
Programlama dili: C#
Framework: .NET
Arayüz: WPF önerilir, alternatif olarak Windows Forms
Veri saklama: JSON
Raporlama: TXT / JSON
Mimari: Katmanlı OOP mimarisi
```

### WPF önerilme sebebi

WPF kullanılırsa proje daha modern görünür. Kart yapıları, renkli durum göstergeleri, animasyonlu boot zinciri ve karanlık tema daha kolay yapılabilir.

### Windows Forms seçilirse

Windows Forms ile geliştirme daha hızlı olur. Fakat görsel kalite WPF kadar yüksek olmayabilir. Eğer süre azsa Windows Forms mantıklı seçimdir.

Benim önerim:

> Zaman varsa WPF, zaman azsa Windows Forms.

---

## 5. Ana Modüller

Proje şu ana modüllerden oluşmalıdır:

```txt
1. Secure Boot Simulation Module
2. Scenario Manager Module
3. Security Tools Module
4. Risk Analyzer Module
5. Logging Module
6. Report Generator Module
7. User Interface Module
```

---

# 6. Secure Boot Simulation Module

Bu modül projenin ana merkezidir.

Secure Boot zincirinde bileşenler sırayla kontrol edilir:

```txt
Firmware → Bootloader → Kernel → Drivers → Operating System
```

Her bileşen bir sınıf olarak temsil edilir. Bütün bileşenler ortak bir soyut sınıftan türemelidir.

Ana soyut sınıf:

```txt
BootComponent
```

Bu sınıftan türeyen sınıflar:

```txt
FirmwareComponent
BootloaderComponent
KernelComponent
DriverComponent
OperatingSystemComponent
```

Her bileşenin kendine ait `Verify()` metodu olur. Bu sayede polymorphism kullanılır.

---

## 7. Boot Bileşenleri

## 7.1 FirmwareComponent

Firmware / UEFI aşamasını temsil eder.

Kontroller:

- Secure Boot açık mı?
- UEFI key store geçerli mi?
- Firmware imzası güvenilir mi?
- Firmware bütünlüğü bozulmuş mu?

Olası sonuçlar:

```txt
Passed
Warning
Failed
Blocked
```

---

## 7.2 BootloaderComponent

Bootloader aşamasını temsil eder.

Kontroller:

- Bootloader imzası var mı?
- Bootloader güvenilir yayıncıdan mı geliyor?
- Boot path değiştirilmiş mi?
- Hash beklenen değerle uyuşuyor mu?

Örnek hata:

```txt
Unsigned Bootloader detected.
Boot process blocked.
```

---

## 7.3 KernelComponent

Kernel aşamasını temsil eder.

Kontroller:

- Kernel hash değeri doğru mu?
- Kernel imzası geçerli mi?
- Kernel kritik sistem bileşeni olarak güvenilir mi?
- Kernel değiştirilmiş mi?

Bu bileşen kritik olduğu için hata bulunursa boot süreci direkt durdurulmalıdır.

---

## 7.4 DriverComponent

Driver bileşenlerini temsil eder.

Kontroller:

- Driver imzalı mı?
- Driver kritik mi?
- Driver yayıncısı güvenilir mi?
- Driver sertifikası iptal edilmiş mi?

Kritik olmayan driver hatalarında sadece uyarı verilebilir. Kritik driver hatalarında boot süreci durdurulabilir.

---

## 7.5 OperatingSystemComponent

İşletim sistemi başlangıç aşamasını temsil eder.

Kontroller:

- Sistem politikaları doğru mu?
- Önceki tüm bileşenler doğrulandı mı?
- OS başlangıcı güvenli mi?
- Boot zinciri başarıyla tamamlandı mı?

---

# 8. Security Tools Module

Bu modül projeyi daha zengin ve profesyonel gösterir. Bunlar gerçek saldırı araçları değil, eğitim amaçlı analiz araçlarıdır.

## 8.1 Hash Generator Tool

Kullanıcı bir metin girer veya örnek dosya seçer. Program SHA-256 benzeri hash üretir.

Amaç:

- Dosya bütünlüğü mantığını göstermek
- Küçük bir değişikliğin hash sonucunu nasıl değiştirdiğini göstermek

Örnek çıktı:

```txt
Input: secure_boot_loader
Hash: A82F3E91C2...
Algorithm: SHA-256
```

---

## 8.2 Signature Verifier Tool

Simüle edilmiş dosya imzasını kontrol eder.

Olası sonuçlar:

```txt
Valid Signature
Invalid Signature
Missing Signature
Revoked Certificate
Unknown Publisher
```

---

## 8.3 Password Strength Analyzer Tool

Kullanıcının girdiği şifreyi analiz eder.

Kontrol kriterleri:

- Uzunluk
- Büyük harf
- Küçük harf
- Sayı
- Özel karakter
- Tahmin edilebilir kelimeler

Sonuç seviyeleri:

```txt
Weak
Medium
Strong
Very Strong
```

---

## 8.4 File Integrity Monitor Simulation

Bu araç örnek dosyaların değişip değişmediğini simüle eder.

Senaryolar:

- Dosya değişmedi.
- Dosya içeriği değişti.
- Dosya imzası bozuldu.
- Dosya güvenilir değil.

---

## 8.5 Boot Risk Analyzer

Seçilen senaryoya göre genel risk skoru hesaplar.

Risk seviyeleri:

```txt
0-30    Low Risk
31-60   Medium Risk
61-85   High Risk
86-100  Critical Risk
```

---

# 9. Scenario Manager Module

Bu modül hazır senaryoları yönetir.

## 9.1 Hazır Senaryolar

| Senaryo | Açıklama | Beklenen Sonuç |
|---|---|---|
| Normal Secure Boot | Tüm bileşenler güvenilir | Boot başarılı |
| Unsigned Bootloader | Bootloader imzasız | Boot durdurulur |
| Tampered Kernel | Kernel hash değeri değiştirilmiş | Boot durdurulur |
| Revoked Certificate | Sertifika iptal edilmiş | Boot engellenir |
| Unknown Driver | Bilinmeyen driver yüklenir | Uyarı veya blok |
| Secure Boot Disabled | Secure Boot kapalı | Riskli açılış |
| Hash Mismatch | Hash beklenen değerle uyuşmaz | Bütünlük hatası |
| Trusted Boot | Her şey güvenli | Başarılı açılış |

---

## 9.2 Senaryo Akışı

Örnek: Tampered Kernel

```txt
1. Kullanıcı "Tampered Kernel" senaryosunu seçer.
2. ScenarioManager kernel bileşeninin CurrentHash değerini değiştirir.
3. Kullanıcı simülasyonu başlatır.
4. Firmware doğrulanır.
5. Bootloader doğrulanır.
6. Kernel doğrulaması başarısız olur.
7. Boot süreci durdurulur.
8. Log kaydı oluşturulur.
9. Risk skoru hesaplanır.
10. Rapor üretilir.
```

---

# 10. OOP Tasarımı

Bu proje OOP açısından güçlü görünmelidir. Aşağıdaki prensipler net şekilde kullanılmalıdır.

## 10.1 Encapsulation

Her sınıf kendi verisini korumalıdır. Alanlara doğrudan erişilmemeli, property ve methodlar kullanılmalıdır.

Örnek:

```txt
BootComponent kendi hash, signature ve status bilgisini tutar.
Bu bilgiler dışarıdan kontrolsüz şekilde değiştirilemez.
```

---

## 10.2 Inheritance

Boot bileşenleri ortak bir ana sınıftan türemelidir.

```txt
BootComponent
 ├── FirmwareComponent
 ├── BootloaderComponent
 ├── KernelComponent
 ├── DriverComponent
 └── OperatingSystemComponent
```

---

## 10.3 Polymorphism

Her bileşen `Verify()` metodunu farklı şekilde çalıştırmalıdır.

Örnek:

```txt
FirmwareComponent.Verify()
BootloaderComponent.Verify()
KernelComponent.Verify()
DriverComponent.Verify()
OperatingSystemComponent.Verify()
```

Hepsi aynı metod adını kullanır ama davranışları farklıdır.

---

## 10.4 Abstraction

Gereksiz detaylar gizlenir. Ortak davranışlar abstract class ve interface ile tanımlanır.

Kullanılacak interface örnekleri:

```txt
IVerifiable
IReportable
ISecurityTool
ILogger
```

---

## 10.5 Composition

SecureBootEngine birçok bileşeni içinde barındırır.

```txt
SecureBootEngine
 ├── FirmwareComponent
 ├── BootloaderComponent
 ├── KernelComponent
 ├── DriverComponent
 └── OperatingSystemComponent
```

Bu yapı composition örneğidir.

---

# 11. Sınıf Tasarımı

## 11.1 BootComponent

Ana soyut sınıf.

```txt
Class: BootComponent

Properties:
- Id
- Name
- Version
- ComponentType
- ExpectedHash
- CurrentHash
- Signature
- Publisher
- VerificationStatus
- RiskLevel
- IsCritical

Methods:
- Verify()
- CalculateHash()
- CheckSignature()
- CheckIntegrity()
- GetComponentInfo()
```

---

## 11.2 FirmwareComponent

```txt
Inherits: BootComponent

Extra Properties:
- IsSecureBootEnabled
- HasValidUEFIKeys

Extra Methods:
- CheckSecureBootEnabled()
- ValidateUEFIKeys()
```

---

## 11.3 BootloaderComponent

```txt
Inherits: BootComponent

Extra Properties:
- BootPath
- IsBootPathValid

Extra Methods:
- ValidateBootPath()
- CheckBootloaderSignature()
```

---

## 11.4 KernelComponent

```txt
Inherits: BootComponent

Extra Properties:
- KernelMode
- IsKernelProtected

Extra Methods:
- ValidateKernelIntegrity()
- CheckKernelModeSignature()
```

---

## 11.5 DriverComponent

```txt
Inherits: BootComponent

Extra Properties:
- DriverType
- IsCriticalDriver

Extra Methods:
- CheckDriverTrustLevel()
```

---

## 11.6 OperatingSystemComponent

```txt
Inherits: BootComponent

Extra Properties:
- PolicyStatus
- StartupApproved

Extra Methods:
- ValidateSystemStartup()
- CheckSystemPolicy()
```

---

# 12. Yardımcı Sınıflar

## 12.1 DigitalSignature

```txt
Class: DigitalSignature

Properties:
- SignatureId
- Issuer
- Publisher
- IsValid
- IsExpired
- IsRevoked
- CreatedDate
- ExpirationDate

Methods:
- Validate()
- Revoke()
- Expire()
- GetSignatureStatus()
```

---

## 12.2 SecurityKey

```txt
Class: SecurityKey

Properties:
- KeyId
- Owner
- KeyType
- IsTrusted
- IsRevoked

Methods:
- TrustKey()
- RevokeKey()
- ValidateKey()
```

---

## 12.3 HashResult

```txt
Class: HashResult

Properties:
- Algorithm
- OriginalValue
- CalculatedHash
- ExpectedHash
- IsMatch

Methods:
- Compare()
- GetResultMessage()
```

---

## 12.4 BootScenario

```txt
Class: BootScenario

Properties:
- ScenarioId
- ScenarioName
- Description
- TargetComponent
- ExpectedResult
- RiskModifier

Methods:
- ApplyScenario()
- ResetScenario()
```

---

## 12.5 LogEntry

```txt
Class: LogEntry

Properties:
- Time
- LogType
- Message
- RelatedComponent
```

---

# 13. Service Sınıfları

## 13.1 SecureBootEngine

Projenin ana çalışma motorudur.

```txt
Class: SecureBootEngine

Properties:
- Components
- CurrentScenario
- BootStatus
- RiskScore
- Logs

Methods:
- StartBootSimulation()
- VerifyComponent()
- StopBootProcess()
- CalculateRiskScore()
- GenerateFinalResult()
- ResetSimulation()
```

---

## 13.2 ScenarioManager

```txt
Class: ScenarioManager

Properties:
- Scenarios

Methods:
- LoadScenarios()
- GetScenarioByName()
- ApplyScenario()
- CreateCustomScenario()
```

---

## 13.3 RiskAnalyzer

```txt
Class: RiskAnalyzer

Methods:
- CalculateComponentRisk()
- CalculateTotalRisk()
- GetRiskLevel()
- GenerateRiskAdvice()
```

---

## 13.4 ReportGenerator

```txt
Class: ReportGenerator

Methods:
- GenerateTextReport()
- GenerateJsonReport()
- ExportReport()
```

---

## 13.5 LogManager

```txt
Class: LogManager

Properties:
- Logs

Methods:
- AddInfo()
- AddWarning()
- AddError()
- AddSuccess()
- ClearLogs()
- ExportLogs()
```

---

## 13.6 HashService

```txt
Class: HashService

Methods:
- GenerateSHA256()
- CompareHash()
- GenerateFakeHashForSimulation()
```

---

# 14. Security Tool Sınıfları

## 14.1 SecurityTool

Soyut ana sınıf.

```txt
Abstract Class: SecurityTool

Properties:
- ToolName
- Description
- LastResult

Methods:
- Run()
- GetResult()
```

---

## 14.2 HashGeneratorTool

```txt
Inherits: SecurityTool

Methods:
- Run()
- GenerateHash()
```

---

## 14.3 SignatureVerifierTool

```txt
Inherits: SecurityTool

Methods:
- Run()
- VerifySignature()
```

---

## 14.4 PasswordAnalyzerTool

```txt
Inherits: SecurityTool

Methods:
- Run()
- AnalyzePassword()
- CalculatePasswordScore()
```

---

## 14.5 IntegrityMonitorTool

```txt
Inherits: SecurityTool

Methods:
- Run()
- CompareFileState()
```

---

# 15. Enum Tasarımları

```txt
Enum BootStatus
- NotStarted
- Running
- Passed
- Failed
- Blocked

Enum VerificationStatus
- Unknown
- Valid
- Invalid
- MissingSignature
- HashMismatch
- RevokedCertificate
- UntrustedPublisher

Enum RiskLevel
- Low
- Medium
- High
- Critical

Enum ComponentType
- Firmware
- Bootloader
- Kernel
- Driver
- OperatingSystem

Enum LogType
- Info
- Success
- Warning
- Error
- Critical
```

---

# 16. Klasör Yapısı

```txt
SecureStartLab/
│
├── Models/
│   ├── BootComponent.cs
│   ├── FirmwareComponent.cs
│   ├── BootloaderComponent.cs
│   ├── KernelComponent.cs
│   ├── DriverComponent.cs
│   ├── OperatingSystemComponent.cs
│   ├── DigitalSignature.cs
│   ├── SecurityKey.cs
│   ├── HashResult.cs
│   ├── BootScenario.cs
│   └── LogEntry.cs
│
├── Enums/
│   ├── BootStatus.cs
│   ├── VerificationStatus.cs
│   ├── RiskLevel.cs
│   ├── ComponentType.cs
│   └── LogType.cs
│
├── Interfaces/
│   ├── IVerifiable.cs
│   ├── IReportable.cs
│   ├── ISecurityTool.cs
│   └── ILogger.cs
│
├── Services/
│   ├── SecureBootEngine.cs
│   ├── ScenarioManager.cs
│   ├── RiskAnalyzer.cs
│   ├── ReportGenerator.cs
│   ├── LogManager.cs
│   └── HashService.cs
│
├── SecurityTools/
│   ├── SecurityTool.cs
│   ├── HashGeneratorTool.cs
│   ├── SignatureVerifierTool.cs
│   ├── PasswordAnalyzerTool.cs
│   └── IntegrityMonitorTool.cs
│
├── Data/
│   ├── scenarios.json
│   ├── trusted_keys.json
│   └── sample_components.json
│
├── Views/
│   ├── DashboardView.xaml
│   ├── SimulationView.xaml
│   ├── ScenarioLibraryView.xaml
│   ├── SecurityToolsView.xaml
│   ├── LogsView.xaml
│   └── ReportsView.xaml
│
└── README.md
```

---

# 17. Arayüz Planı

## 17.1 Dashboard

Dashboard ekranında şunlar olmalı:

- Secure Boot durumu
- Genel güvenlik skoru
- Son çalıştırılan senaryo
- Başarılı kontrol sayısı
- Başarısız kontrol sayısı
- Risk seviyesi
- Simülasyon başlatma butonu

Örnek kartlar:

```txt
Secure Boot: Enabled
Boot Result: Passed
Risk Score: 18/100
Last Scenario: Normal Secure Boot
```

---

## 17.2 Secure Boot Simulation Ekranı

Bu ekran projenin en önemli görsel kısmıdır.

Görsel zincir:

```txt
[ Firmware ] → [ Bootloader ] → [ Kernel ] → [ Drivers ] → [ OS ]
```

Renkler:

```txt
Yeşil  = Başarılı
Sarı   = Uyarı
Kırmızı = Hata
Gri    = Henüz çalışmadı
```

Butonlar:

```txt
Start Simulation
Reset Simulation
Generate Report
View Logs
```

---

## 17.3 Scenario Library Ekranı

Kullanıcı hazır senaryolardan birini seçer.

Örnek kart:

```txt
Scenario: Tampered Kernel
Description: Kernel hash value has been changed.
Expected Result: Boot process must be blocked.
```

Butonlar:

```txt
Apply Scenario
Run Simulation
```

---

## 17.4 Security Tools Ekranı

Sekmeli yapı kullanılabilir:

```txt
Hash Generator
Signature Verifier
Password Analyzer
Integrity Monitor
Risk Analyzer
```

---

## 17.5 Logs Ekranı

Loglar tablo şeklinde gösterilir.

| Time | Type | Message |
|---|---|---|
| 14:32:10 | INFO | Boot simulation started |
| 14:32:11 | SUCCESS | Firmware verified |
| 14:32:12 | ERROR | Kernel hash mismatch |

---

## 17.6 Reports Ekranı

Rapor ekranında şu bilgiler olmalıdır:

- Senaryo adı
- Boot sonucu
- Risk skoru
- Kontrol edilen bileşenler
- Hatalar
- Öneriler
- Export butonu

---

# 18. Risk Skoru Mantığı

Risk skoru aşağıdaki kurallara göre hesaplanabilir:

```txt
Secure Boot kapalıysa: +30
Hash mismatch varsa: +25
İmza yoksa: +20
Sertifika iptal edilmişse: +30
Bilinmeyen yayıncı varsa: +15
Kritik driver hatası varsa: +20
Kernel hatası varsa: +35
Bootloader hatası varsa: +30
```

Risk seviyesi:

```txt
0-30    Low
31-60   Medium
61-85   High
86-100  Critical
```

Örnek:

```txt
Scenario: Tampered Kernel

Kernel hash mismatch: +25
Kernel critical component: +35
Unknown integrity state: +10

Total Risk Score: 70
Risk Level: High
```

---

# 19. Örnek JSON Dosyaları

## 19.1 scenarios.json

```json
[
  {
    "scenarioName": "Normal Secure Boot",
    "description": "All boot components are trusted and verified successfully.",
    "secureBootEnabled": true,
    "tamperedComponent": null,
    "expectedResult": "Boot Passed"
  },
  {
    "scenarioName": "Tampered Kernel",
    "description": "Kernel hash is changed and integrity verification fails.",
    "secureBootEnabled": true,
    "tamperedComponent": "Kernel",
    "expectedResult": "Boot Blocked"
  },
  {
    "scenarioName": "Unsigned Bootloader",
    "description": "Bootloader does not have a valid digital signature.",
    "secureBootEnabled": true,
    "tamperedComponent": "Bootloader",
    "expectedResult": "Boot Blocked"
  }
]
```

---

## 19.2 trusted_keys.json

```json
[
  {
    "keyId": "KEY-001",
    "owner": "Microsoft UEFI CA",
    "keyType": "Platform Key",
    "isTrusted": true,
    "isRevoked": false
  },
  {
    "keyId": "KEY-002",
    "owner": "Unknown Vendor",
    "keyType": "Driver Signing Key",
    "isTrusted": false,
    "isRevoked": false
  }
]
```

---

## 19.3 sample_components.json

```json
[
  {
    "name": "UEFI Firmware",
    "type": "Firmware",
    "expectedHash": "ABC123",
    "currentHash": "ABC123",
    "publisher": "Trusted Firmware Vendor",
    "isCritical": true
  },
  {
    "name": "Windows Boot Manager",
    "type": "Bootloader",
    "expectedHash": "DEF456",
    "currentHash": "DEF456",
    "publisher": "Trusted OS Vendor",
    "isCritical": true
  }
]
```

---

# 20. Rapor Formatı

Simülasyon sonunda aşağıdaki gibi rapor üretilmelidir:

```txt
SecureStart Lab - Boot Security Report

Scenario Name:
Tampered Kernel

Boot Result:
Blocked

Risk Score:
70/100

Risk Level:
High

Checked Components:
1. Firmware - Passed
2. Bootloader - Passed
3. Kernel - Failed
4. Drivers - Not Checked
5. Operating System - Not Started

Detected Issues:
- Kernel hash does not match expected value.
- Kernel integrity verification failed.
- Boot process was blocked for security reasons.

Recommendation:
The system should not continue booting when kernel integrity fails.
Restore the original kernel image or verify it with a trusted signature.
```

---

# 21. Program Akışı

```txt
1. Kullanıcı programı açar.
2. Dashboard ekranı görünür.
3. Kullanıcı Scenario Library ekranına girer.
4. Bir senaryo seçer.
5. Program seçilen senaryoyu uygular.
6. Kullanıcı Start Simulation butonuna basar.
7. SecureBootEngine bileşenleri sırayla kontrol eder.
8. Her adım LogManager tarafından kaydedilir.
9. Hata çıkarsa boot süreci durdurulur.
10. RiskAnalyzer risk skorunu hesaplar.
11. ReportGenerator final raporu üretir.
12. Kullanıcı sonucu ekranda görür.
```

---

# 22. Mermaid Class Diagram

```mermaid
classDiagram
    class BootComponent {
        <<abstract>>
        -string Id
        -string Name
        -string Version
        -string ExpectedHash
        -string CurrentHash
        -DigitalSignature Signature
        -VerificationStatus Status
        +Verify()
        +CalculateHash()
        +CheckSignature()
        +CheckIntegrity()
    }

    class FirmwareComponent {
        +CheckSecureBootEnabled()
        +ValidateUEFIKeys()
    }

    class BootloaderComponent {
        +ValidateBootPath()
        +CheckBootloaderSignature()
    }

    class KernelComponent {
        +ValidateKernelIntegrity()
        +CheckKernelModeSignature()
    }

    class DriverComponent {
        -string DriverType
        -bool IsCriticalDriver
        +CheckDriverTrustLevel()
    }

    class OperatingSystemComponent {
        +ValidateSystemStartup()
        +CheckSystemPolicy()
    }

    class SecureBootEngine {
        -List~BootComponent~ Components
        -BootStatus BootStatus
        -int RiskScore
        +StartBootSimulation()
        +VerifyComponent()
        +StopBootProcess()
        +CalculateRiskScore()
        +GenerateFinalResult()
    }

    class ScenarioManager {
        -List~BootScenario~ Scenarios
        +LoadScenarios()
        +ApplyScenario()
        +CreateCustomScenario()
    }

    class RiskAnalyzer {
        +CalculateComponentRisk()
        +CalculateTotalRisk()
        +GetRiskLevel()
    }

    class LogManager {
        -List~LogEntry~ Logs
        +AddInfo()
        +AddWarning()
        +AddError()
        +AddSuccess()
    }

    class SecurityTool {
        <<abstract>>
        -string ToolName
        -string Description
        +Run()
        +GetResult()
    }

    class HashGeneratorTool {
        +GenerateHash()
    }

    class SignatureVerifierTool {
        +VerifySignature()
    }

    class PasswordAnalyzerTool {
        +AnalyzePassword()
    }

    BootComponent <|-- FirmwareComponent
    BootComponent <|-- BootloaderComponent
    BootComponent <|-- KernelComponent
    BootComponent <|-- DriverComponent
    BootComponent <|-- OperatingSystemComponent

    SecurityTool <|-- HashGeneratorTool
    SecurityTool <|-- SignatureVerifierTool
    SecurityTool <|-- PasswordAnalyzerTool

    SecureBootEngine --> BootComponent
    SecureBootEngine --> RiskAnalyzer
    SecureBootEngine --> LogManager
    ScenarioManager --> SecureBootEngine
```

---

# 23. Minimum Teslim Özellikleri

Projenin teslim edilebilir olması için en az şunlar yapılmalıdır:

- Secure Boot zinciri simülasyonu
- En az 5 boot bileşeni
- En az 6 hazır senaryo
- Hash kontrolü
- Dijital imza kontrolü
- Risk skoru
- Log sistemi
- Rapor üretme
- En az 3 güvenlik aracı
- Abstract class kullanımı
- Interface kullanımı
- Inheritance kullanımı
- Polymorphism kullanımı
- Temiz klasör yapısı
- README dosyası

---

# 24. Ekstra Kaliteli Özellikler

Vakit kalırsa şu özellikler eklenebilir:

- Karanlık tema
- Animasyonlu boot zinciri
- Renkli risk göstergesi
- JSON’dan senaryo yükleme
- Kullanıcının özel senaryo oluşturması
- Raporu TXT olarak dışa aktarma
- Grafiksel risk paneli
- Boot timeline görünümü
- Güvenilir anahtar listesi yönetimi
- Sertifika detay ekranı
- Uygulama içi kısa eğitim notları
- Hatalı bileşenleri kırmızı parlatma efekti
- Dashboard üzerinde güvenlik yüzdesi göstergesi

---

# 25. Geliştirme Aşamaları

## Phase 1 — OOP Altyapısı

Yapılacaklar:

- Enumlar oluşturulur.
- BootComponent abstract class oluşturulur.
- Firmware, Bootloader, Kernel, Driver ve OS sınıfları oluşturulur.
- DigitalSignature, SecurityKey, HashResult sınıfları hazırlanır.
- Basit Verify metodları yazılır.

Çıktı:

```txt
Bileşenler nesne olarak oluşturulabilir ve doğrulanabilir.
```

---

## Phase 2 — SecureBootEngine

Yapılacaklar:

- SecureBootEngine sınıfı oluşturulur.
- Bileşenler sırayla kontrol edilir.
- Hata çıkarsa boot durdurulur.
- Boot sonucu belirlenir.

Çıktı:

```txt
Normal ve hatalı boot akışları çalışır.
```

---

## Phase 3 — Scenario Manager

Yapılacaklar:

- BootScenario sınıfı oluşturulur.
- Hazır senaryolar tanımlanır.
- Senaryo seçme sistemi yapılır.
- Seçilen senaryoya göre bileşenler değiştirilir.

Çıktı:

```txt
Kullanıcı farklı boot senaryolarını çalıştırabilir.
```

---

## Phase 4 — Log ve Rapor Sistemi

Yapılacaklar:

- LogEntry sınıfı oluşturulur.
- LogManager hazırlanır.
- Her doğrulama adımı loglanır.
- ReportGenerator ile final raporu oluşturulur.

Çıktı:

```txt
Simülasyon sonunda detaylı rapor üretilebilir.
```

---

## Phase 5 — Security Tools

Yapılacaklar:

- SecurityTool abstract class oluşturulur.
- HashGeneratorTool yazılır.
- SignatureVerifierTool yazılır.
- PasswordAnalyzerTool yazılır.
- IntegrityMonitorTool yazılır.

Çıktı:

```txt
Ek güvenlik araçları kullanılabilir.
```

---

## Phase 6 — UI Tasarımı

Yapılacaklar:

- Dashboard ekranı
- Simulation ekranı
- Scenario Library ekranı
- Security Tools ekranı
- Logs ekranı
- Reports ekranı
- About ekranı

Çıktı:

```txt
Program sunuma hazır görsel arayüze sahip olur.
```

---

## Phase 7 — Test ve Son Rötuş

Yapılacaklar:

- Tüm senaryolar test edilir.
- Hatalı girişler kontrol edilir.
- README hazırlanır.
- Rapor örnekleri alınır.
- Ekran görüntüleri hazırlanır.
- Sunumda anlatılacak noktalar belirlenir.

Çıktı:

```txt
Teslim edilebilir final proje.
```

---

# 26. README İçeriği

README dosyasında şu başlıklar bulunmalıdır:

```txt
1. Project Name
2. Project Description
3. Purpose of the Project
4. Technologies Used
5. OOP Principles Used
6. Features
7. Secure Boot Simulation Flow
8. Security Tools
9. Screenshots
10. How to Run
11. Example Scenarios
12. Safety Notice
13. Contributors
```

---

# 27. Sunumda Vurgulanacak Noktalar

Sunum sırasında özellikle şunlar anlatılmalıdır:

## OOP açısından

- Abstract class kullanıldı.
- Inheritance yapısı kuruldu.
- Polymorphism ile her bileşenin Verify metodu farklı çalıştı.
- Interface yapısı kullanıldı.
- Sınıflar sorumluluklarına göre ayrıldı.
- Engine, Manager, Tool ve Model sınıfları ayrıştırıldı.

## Siber güvenlik açısından

- Secure Boot mantığı simüle edildi.
- Chain of Trust kavramı gösterildi.
- Hash kontrolü uygulandı.
- Dijital imza kontrolü simüle edildi.
- Güvenilmeyen bileşenler tespit edildi.
- Risk skoru hesaplandı.
- Güvenlik raporu oluşturuldu.

## Görsellik açısından

- Boot zinciri görsel gösterildi.
- Başarılı ve hatalı bileşenler renklerle ayrıldı.
- Loglar anlaşılır şekilde sunuldu.
- Dashboard sistemi eklendi.
- Rapor ekranı oluşturuldu.

---

# 28. Final Demo Senaryosu

Sunumda en etkili demo şu şekilde yapılabilir:

```txt
1. Program açılır.
2. Dashboard gösterilir.
3. Normal Secure Boot senaryosu çalıştırılır.
4. Tüm bileşenler yeşil olur.
5. Boot başarılı görünür.
6. Daha sonra Tampered Kernel senaryosu seçilir.
7. Simülasyon başlatılır.
8. Firmware ve Bootloader başarılı olur.
9. Kernel kırmızı olur.
10. Boot süreci durdurulur.
11. Log ekranında hata gösterilir.
12. Risk skoru yüksek çıkar.
13. Final raporu gösterilir.
```

Bu demo hem görsel hem teknik olarak güçlü görünür.

---

# 29. Başka Bir Yapay Zekaya Verilecek Uygulama Promptu

Aşağıdaki prompt doğrudan başka bir yapay zekaya verilebilir:

```txt
C# ile nesne yönelimli programlama prensiplerini güçlü şekilde gösteren bir masaüstü uygulaması geliştir.

Proje adı: SecureStart Lab

Proje amacı:
Secure Boot sürecini eğitim amaçlı simüle eden ve yanında temel güvenlik araçları sunan bir uygulama yapılacak. Uygulama gerçek BIOS/UEFI sistemine veya gerçek işletim sistemi açılışına müdahale etmeyecek. Sadece simülasyon mantığıyla çalışacak.

Teknoloji:
- C#
- .NET
- Tercihen WPF, olmazsa Windows Forms
- JSON dosyaları ile örnek veri saklama

Ana özellikler:
1. Secure Boot simülasyonu
2. Firmware, Bootloader, Kernel, Driver ve Operating System bileşenleri
3. Her bileşen için hash kontrolü, dijital imza kontrolü ve güvenilirlik kontrolü
4. Hazır senaryo sistemi
5. Risk skoru hesaplama
6. Log sistemi
7. Rapor üretme
8. Güvenlik araçları:
   - Hash Generator
   - Signature Verifier
   - Password Strength Analyzer
   - File Integrity Monitor Simulation

OOP gereksinimleri:
- BootComponent adında abstract class oluştur.
- FirmwareComponent, BootloaderComponent, KernelComponent, DriverComponent ve OperatingSystemComponent bu sınıftan miras alsın.
- Her bileşen Verify() metodunu kendi davranışına göre override etsin.
- IVerifiable, IReportable, ISecurityTool ve ILogger interface’leri kullanılsın.
- SecurityTool adında abstract class oluşturulsun.
- HashGeneratorTool, SignatureVerifierTool, PasswordAnalyzerTool ve IntegrityMonitorTool bu sınıftan türesin.
- Encapsulation, inheritance, polymorphism, abstraction ve composition net şekilde uygulansın.

Ekranlar:
1. Dashboard
2. Secure Boot Simulation
3. Scenario Library
4. Security Tools
5. Logs
6. Reports
7. About Project

Hazır senaryolar:
- Normal Secure Boot
- Unsigned Bootloader
- Tampered Kernel
- Revoked Certificate
- Unknown Driver
- Secure Boot Disabled
- Hash Mismatch
- Trusted Boot

Simülasyon akışı:
Firmware doğrulanır, ardından Bootloader, Kernel, Drivers ve Operating System sırayla kontrol edilir. Bir kritik bileşen doğrulamadan geçemezse boot işlemi durdurulur. Sonuç loglanır, risk skoru hesaplanır ve rapor oluşturulur.

UI beklentisi:
Modern, sade ve anlaşılır bir arayüz olsun. Boot zinciri görsel olarak gösterilsin. Her bileşenin durumu renkle belli olsun:
- Yeşil: başarılı
- Sarı: uyarı
- Kırmızı: hata
- Gri: çalışmadı

Teslim edilecekler:
- Tam çalışan proje
- Temiz klasör yapısı
- Yorum satırları
- README.md
- Örnek senaryolar
- Örnek rapor çıktısı
```

---

# 30. Son Değerlendirme

Bu proje OOP dersi için güçlü bir tercihtir çünkü yalnızca basit CRUD uygulaması değildir. Gerçek dünyadan bir güvenlik kavramını nesne yönelimli şekilde modellemektedir.

Projenin güçlü tarafları:

- Konusu dikkat çekici.
- OOP prensiplerine çok uygun.
- Görsel simülasyon yapılabilir.
- Senaryo sistemiyle canlı demo yapılabilir.
- Siber güvenlik tarafı projeyi daha özel gösterir.
- Hoca karşısında anlatılabilecek teknik derinlik vardır.

En iyi final hali:

```txt
SecureStart Lab açılır.

Dashboard üzerinde:
- Secure Boot: Enabled
- System Trust Score: 92%
- Last Boot: Successful
- Active Scenario: Normal Secure Boot

Kullanıcı "Tampered Kernel" senaryosunu seçer.

Simulation ekranında:
Firmware yeşil olur.
Bootloader yeşil olur.
Kernel kırmızı olur.
Boot zinciri Kernel aşamasında durur.

Log ekranı:
[OK] Firmware verified.
[OK] Bootloader verified.
[ERROR] Kernel hash mismatch.
[BLOCKED] Boot process stopped.

Rapor:
Risk Score: 70/100
Risk Level: High
Recommendation: Restore trusted kernel image.
```

Bu haliyle proje hem teknik hem görsel hem de OOP açısından kaliteli bir final projesi olur.
