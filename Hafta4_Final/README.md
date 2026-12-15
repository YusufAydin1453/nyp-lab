# Akıllı Ev Simülatörü – Final Sürüm (v1.0)

## Projenin Amacı
Bu proje, evdeki akıllı cihazların (lamba, klima, güvenlik sistemi) konsol üzerinden yönetildiği bir C# simülasyonudur. Proje dört hafta boyunca adım adım geliştirilmiş ve her hafta nesne yönelimli programlama (OOP) ile SOLID prensiplerine uygun hale getirilmiştir.

## Temel Özellikler
- Cihazları listeleme (lambada parlaklık, klimada hedef sıcaklık ve her cihazın açık/kapalı durumu gösterilir)
- Yeni cihaz ekleme (aynı kimlikle ikinci cihaz eklenemez)
- Cihaz açma ve kapatma
- Cihaz ayarlama
  - Lamba: parlaklık 1–100 arası (başlangıç %50)
  - Klima: hedef sıcaklık 16–30 °C arası (başlangıç 24 °C)
  - Kapalı cihaz ve güvenlik sistemi ayarlanamaz; geçersiz değerde önceki ayar korunur
  - Cihaz kapatılıp açıldığında ayarlar sıfırlanmaz
- Bildirim sistemi: başarılı her işlemden sonra konsola bildirim gönderilir
- Otomasyon senaryoları:
  - **Evden Çıkış:** bütün lambalar ve klimalar kapanır, güvenlik sistemi açılır
  - **Gece:** bütün lambalar kapanır, klimalar açılıp 22 °C'ye ayarlanır, güvenlik sistemi açılır
- İşlem geçmişi: cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih ve saatle `islem_gecmisi.txt` dosyasına eklenir. Program yeniden başlatıldığında eski kayıtlar silinmez.
- Hatalı girişlerde (olmayan kimlik, geçersiz değer, geçersiz menü veya senaryo seçimi, sayı yerine yazı girilmesi, henüz oluşmamış geçmiş dosyası) program kapanmaz, kullanıcı bilgilendirilir.

## Menü
```
1 - Cihazları Listele
2 - Cihaz Ekle
3 - Cihaz Aç
4 - Cihaz Kapat
5 - Cihaz Ayarla
6 - Senaryo Çalıştır
7 - İşlem Geçmişini Göster
0 - Çıkış
```

## Proje Yapısı
```
IAyarlanabilir         IBildirimServisi        IKayitServisi          ISenaryo
     │                       │                       │                     │
     │              KonsolBildirimServisi     DosyaKayitServisi     EvdenCikisSenaryosu
     │                                                               GeceSenaryosu
Cihaz (abstract)
 ├── Lamba : IAyarlanabilir
 ├── Klima : IAyarlanabilir
 └── GuvenlikSistemi

CihazYoneticisi
 ├── Cihazları yönetir (ekle, bul, listele, aç, kapat, ayarla, senaryo çalıştır)
 ├── IBildirimServisi kullanır
 └── IKayitServisi kullanır

Program
 └── Menü
```

## Kullanılan OOP Kavramları
| Kavram | Projede kullanımı |
|---|---|
| **Sınıf ve Nesne** | `Lamba`, `Klima`, `CihazYoneticisi` gibi sınıflar ve bunlardan oluşturulan nesneler |
| **Kapsülleme (Encapsulation)** | `Kimlik`, `Ad`, `AcikMi`, `Parlaklik`, `HedefSicaklik` özellikleri `private set` ile korunur, sadece sınıfın kendi metotlarıyla değiştirilebilir. Cihaz listesi dışarıya salt okunur verilir. |
| **Kalıtım (Inheritance)** | `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türer |
| **Soyutlama (Abstraction)** | `Cihaz` soyut (`abstract`) bir sınıftır; ayrıca `IAyarlanabilir`, `IBildirimServisi`, `IKayitServisi` ve `ISenaryo` arayüzleri kullanılır |
| **Çok Biçimlilik (Polymorphism)** | `BilgileriGoster()` her cihazda `override` edilir. Senaryolar `ISenaryo`, servisler kendi arayüzleri üzerinden çalıştırılır. |
| **Enum** | 1. haftada cihaz türleri için kullanıldı; kalıtım gelince gereksiz kaldığı için refactoring ile kaldırıldı |

## Kullanılan SOLID Prensipleri
| Prensip | Projede nerede kullanıldı? | Amacı |
|---|---|---|
| **S – Single Responsibility** | `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimi, `DosyaKayitServisi` dosya işlemlerini yönetir. Cihaz sınıfları sadece kendi durumlarından sorumludur. | Her sınıfın tek bir sorumluluğu olsun, kod anlaşılır ve bakımı kolay olsun. |
| **O – Open/Closed** | Yeni bir senaryo, bildirim yöntemi (ör. SMS) veya kayıt yöntemi, mevcut sınıflar değiştirilmeden yeni sınıf eklenerek sisteme katılabilir. | Sistem genişlemeye açık, değişikliğe kapalı olsun. |
| **L – Liskov Substitution** | Bütün cihazlar `Cihaz` yerine; bütün senaryolar `ISenaryo` yerine; bütün servisler kendi arayüzlerinin yerine kullanılabilir. | Alt sınıflar üst türün yerine geçtiğinde program doğru çalışsın. |
| **I – Interface Segregation** | Ayar özelliği ayrı `IAyarlanabilir` arayüzündedir; `GuvenlikSistemi` kullanmadığı ayar metotlarını uygulamak zorunda değildir. Bildirim, kayıt ve senaryo için de ayrı küçük arayüzler vardır. | Sınıflar ihtiyaç duymadıkları metotlara zorlanmasın. |
| **D – Dependency Inversion** | `CihazYoneticisi`, somut sınıflara değil `IBildirimServisi` ve `IKayitServisi` arayüzlerine bağlıdır; bu servisler constructor üzerinden dışarıdan verilir. | Üst seviye sınıflar alt seviye ayrıntılara değil soyutlamalara bağlı olsun. |

## Programın Çalıştırılması
1. Repository'yi bilgisayarınıza indirin (`Code > Download ZIP` veya `git clone`).
2. Visual Studio'da yeni bir **Console App (C#)** projesi açın.
3. `Hafta4/Program.cs` dosyasının içeriğini projedeki `Program.cs` dosyasına yapıştırın.
4. **F5** veya **Ctrl + F5** ile programı çalıştırın.

Komut satırından çalıştırmak için (.NET SDK kurulu olmalıdır):
```
dotnet new console -n AkilliEv
cd AkilliEv
(Program.cs dosyasını Hafta4/Program.cs ile değiştirin)
dotnet run
```

`islem_gecmisi.txt` dosyası, programın çalıştığı klasörde (Visual Studio'da genellikle `bin/Debug/netX.0/`) otomatik oluşturulur.

## Haftalık Gelişim
| Hafta | Eklenenler |
|---|---|
| 1. Hafta | `Cihaz` sınıfı, `CihazTuru` enum'u, `List<Cihaz>`, menü, aynı kimlik ve olmayan cihaz kontrolleri |
| 2. Hafta | Soyut `Cihaz` sınıfı, `Lamba`, `Klima`, `GuvenlikSistemi` alt sınıfları, `IAyarlanabilir` arayüzü, cihaz ayarlama, enum'un kaldırılması |
| 3. Hafta | `CihazYoneticisi`, `IBildirimServisi`, `KonsolBildirimServisi`, constructor ile bağımlılık verme |
| 4. Hafta | `ISenaryo`, `EvdenCikisSenaryosu`, `GeceSenaryosu`, `IKayitServisi`, `DosyaKayitServisi`, işlem geçmişi |

Her haftanın kodu kendi klasöründe (`Hafta2`, `Hafta3`, `Hafta4`) korunmaktadır.
