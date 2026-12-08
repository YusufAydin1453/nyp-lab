# Akıllı Ev Cihaz Yönetimi – 2. Hafta

Bu hafta 1. haftadaki cihaz yönetimi projesinden devam edildi. Cihaz listeleme, ekleme, açma ve kapatma özellikleri aynen çalışmaya devam ediyor. Bunlara ek olarak cihaz türlerine özel ayarlar eklendi ve kod kalıtım (inheritance), soyut sınıf (abstract class) ve arayüz (interface) kullanılarak yeniden düzenlendi.

## Yapılan Değişiklikler

### 1. `Cihaz` sınıfı soyut (abstract) yapıldı
- `Cihaz` artık bütün cihazların ortak özelliklerini taşıyan bir `abstract class`.
- `Kimlik`, `Ad` ve `AcikMi` bilgileri bu sınıfta tutulmaya devam ediyor.
- `Ac()` ve `Kapat()` metotları ortak olduğu için bu sınıfta kaldı.
- `BilgileriGoster()` metodu `virtual` yapıldı. Böylece alt sınıflar kendi bilgilerini ekleyebiliyor.
- Soyut sınıftan doğrudan nesne oluşturulamadığı için `new Cihaz(...)` artık kullanılmıyor.

### 2. Alt sınıflar oluşturuldu
`Cihaz` sınıfından türeyen üç sınıf eklendi:

| Sınıf | Özelliği | Başlangıç Değeri | Kabul Edilen Aralık |
|---|---|---|---|
| `Lamba` | `Parlaklik` | %50 | 1 – 100 |
| `Klima` | `HedefSicaklik` | 24 °C | 16 – 30 °C |
| `GuvenlikSistemi` | – (yalnızca açılıp kapatılır) | – | – |

- Bütün cihazlar 1. haftada olduğu gibi **kapalı** başlıyor.
- Her alt sınıf `BilgileriGoster()` metodunu `override` ederek kendi bilgisini gösteriyor.

### 3. `IAyarlanabilir` interface'i eklendi
```csharp
public interface IAyarlanabilir
{
    string AyarAciklamasi { get; }
    void AyarYap(int deger);
}
```
- `Lamba` ve `Klima` bu interface'i uyguluyor.
- `GuvenlikSistemi` bu interface'i **uygulamıyor**, çünkü ayarlanabilir bir cihaz değil.

### 4. Menüye "5 - Cihaz Ayarla" seçeneği eklendi
Ayarlama işleminin adımları:
1. Önce cihazın kimliği alınıyor.
2. Cihaz bulunamazsa kullanıcı bilgilendiriliyor.
3. Cihaz `IAyarlanabilir` değilse (güvenlik sistemi) ayarlanabilir olmadığı belirtiliyor.
4. Kapalı bir lamba veya klima ayarlanamıyor; kullanıcıdan önce cihazı açması isteniyor.
5. Lamba seçildiyse parlaklık, klima seçildiyse hedef sıcaklık değiştiriliyor.

### 5. Ayarların korunması
- Geçersiz bir parlaklık veya sıcaklık girildiğinde mevcut değer değiştirilmiyor. Kontrol, özelliklerin `set` bloğunda yapılıyor.
- Cihaz kapatılıp tekrar açıldığında parlaklık veya sıcaklık ayarı sıfırlanmıyor. Örneğin %70 yapılan lamba kapatılıp açılınca yine %70 kalıyor.

### 6. Listeleme güncellendi
Cihazlar listelenirken:
- Lamba için parlaklık,
- Klima için hedef sıcaklık,
- Bütün cihazlar için açık/kapalı durumu gösteriliyor.

### 7. Refactoring
- 1. haftadaki `CihazTuru` enum'u ve `Tur` özelliği kaldırıldı. Artık her cihazın türü kendi sınıfından belli olduğu için bu bilgi gereksiz hale geldi.
- Listede tür adı `GetType().Name` ile sınıf adından alınıyor.
- Yeni cihaz eklenirken seçilen türe göre ilgili alt sınıf (`Lamba`, `Klima` veya `GuvenlikSistemi`) oluşturuluyor.

## Sınıf Yapısı

```
IAyarlanabilir (interface)
├─ AyarAciklamasi
└─ AyarYap(int deger)

Cihaz (abstract)
├─ Kimlik, Ad, AcikMi
├─ Ac(), Kapat()
└─ BilgileriGoster() (virtual)
    ├─ Lamba : Cihaz, IAyarlanabilir      → Parlaklik
    ├─ Klima : Cihaz, IAyarlanabilir      → HedefSicaklik
    └─ GuvenlikSistemi : Cihaz
```

## Menü

```
1. Cihazları Listele
2. Yeni Cihaz Ekle
3. Cihaz Aç
4. Cihaz Kapat
5. Cihaz Ayarla
0. Çıkış
```

---

# 3. Hafta – Bildirim Sistemi

Bu hafta 2. haftanın kodundan devam edildi. Önceki haftanın kodu `Hafta2` klasöründe korunuyor, 3. hafta çalışması `Hafta3` klasöründe. Cihaz ekleme, listeleme, açma, kapatma ve ayarlama özellikleri aynen çalışıyor. Bunlara ek olarak başarılı her işlemden sonra bildirim gönderiliyor.

Örnek bildirimler:
```
[BİLDİRİM] Salon Lambası açıldı.
[BİLDİRİM] Salon Kliması 22 dereceye ayarlandı.
[BİLDİRİM] Güvenlik Sistemi kapatıldı.
```

## Yapılan Değişiklikler

### 1. `IBildirimServisi` interface'i eklendi
```csharp
public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}
```

### 2. `KonsolBildirimServisi` sınıfı eklendi
`IBildirimServisi`'ni uygular ve bildirimleri konsola `[BİLDİRİM] ...` şeklinde yazar.

### 3. `CihazYoneticisi` sınıfı eklendi
Cihaz listesi ve cihazlar üzerindeki bütün işlemler `Program`'dan alınıp bu sınıfa taşındı:
- `CihazEkle`
- `CihazBul`
- `CihazlariListele`
- `CihazAc`
- `CihazKapat`
- `CihazAyarla` (ve ayar öncesi kontroller için `AyarlanabilirCihazBul`)

Bildirim servisi `CihazYoneticisi`'nin içinde oluşturulmuyor, constructor üzerinden dışarıdan veriliyor:
```csharp
IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
```

Başarılı bir ekleme, açma, kapatma veya ayarlama işleminden sonra `CihazYoneticisi` bildirim gönderiyor.

### 4. Cihaz sınıfları sadeleştirildi
- `Lamba`, `Klima` ve `GuvenlikSistemi` artık ekrana mesaj yazmıyor ve bildirimle hiç ilgilenmiyor.
- `Ac()`, `Kapat()` ve `AyarYap()` metotları işlemin başarılı olup olmadığını `bool` olarak döndürüyor. Mesajı ve bildirimi `CihazYoneticisi` hazırlıyor.
- `IAyarlanabilir` interface'ine bildirim metninde kullanılmak üzere `MevcutAyar` özelliği eklendi.

### 5. Hata durumları
Geçersiz cihaz kimliği, aynı kimlikle ikinci cihaz, kapalı cihazı ayarlama, ayarlanamayan cihaz (güvenlik sistemi) veya geçersiz ayar değeri girildiğinde kullanıcı bilgilendiriliyor ve program çalışmaya devam ediyor. Bu durumlarda bildirim gönderilmiyor.

### 6. `Program` sadeleşti
`Program` artık yalnızca menüyü yönetiyor; kullanıcıdan bilgi alıp işlemi `CihazYoneticisi`'ne iletiyor.

## Yapı

```
Program
   └── Menü

CihazYoneticisi
   ├── Cihazları yönetir
   └── IBildirimServisi kullanır
              ↓
     KonsolBildirimServisi

Cihaz (abstract)
   ├── Lamba : IAyarlanabilir
   ├── Klima : IAyarlanabilir
   └── GuvenlikSistemi
```

## Sorular ve Cevaplar

### CihazYoneticisi neden oluşturuldu?
2. haftada `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup cihaz ekleme, bulma, açma, kapatma ve ayarlama işlerini yapıyordu. Tek bir sınıfın bu kadar sorumluluğu olması kodu karmaşıklaştırıyordu. `CihazYoneticisi` ile cihaz işlemleri tek bir yerde toplandı, `Program` ise sadece menüden sorumlu kaldı.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
`CihazYoneticisi` somut bir sınıfa değil, `IBildirimServisi` arayüzüne bağlıdır. Böylece ileride SMS veya e-posta gibi yeni bir bildirim yöntemi eklendiğinde (örneğin `SmsBildirimServisi`) `CihazYoneticisi` sınıfında hiçbir değişiklik yapmak gerekmez. Yeni sınıfın `IBildirimServisi`'ni uygulaması yeterlidir.

### Bildirim servisi neden constructor üzerinden verilmektedir?
Bildirim servisi `CihazYoneticisi`'nin içinde `new KonsolBildirimServisi()` ile oluşturulsaydı sınıf yine konsol bildirimine bağlı kalırdı. Servis dışarıdan, constructor ile verildiği için hangi servisin kullanılacağına `Program` karar verir. Bu yönteme **Dependency Injection (bağımlılık enjeksiyonu)** denir. Bildirim yöntemini değiştirmek için sadece `Main` içindeki tek satırı değiştirmek yeterlidir.

### Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?

| Prensip | Projede nerede kullanıldı? | Amacı |
|---|---|---|
| **S – Single Responsibility (Tek Sorumluluk)** | `Program` sadece menüyü, `CihazYoneticisi` sadece cihaz işlemlerini, `KonsolBildirimServisi` sadece bildirim göndermeyi, cihaz sınıfları sadece kendi durumlarını yönetir. | Her sınıfın tek bir değişme sebebi olsun, kod daha anlaşılır ve bakımı kolay olsun. |
| **O – Open/Closed (Açık/Kapalı)** | Yeni bir bildirim yöntemi veya yeni bir cihaz türü, mevcut sınıflar değiştirilmeden yeni sınıf eklenerek sisteme katılabilir. | Sistem genişlemeye açık, değişikliğe kapalı olsun. |
| **L – Liskov Substitution (Yerine Geçme)** | `Lamba`, `Klima` ve `GuvenlikSistemi` her yerde `Cihaz` olarak kullanılabiliyor. `IBildirimServisi`'ni uygulayan her sınıf da birbirinin yerine geçebiliyor. | Alt sınıflar, üst sınıfın yerine kullanıldığında program doğru çalışmaya devam etsin. |
| **I – Interface Segregation (Arayüz Ayrımı)** | Ayar özelliği `Cihaz` sınıfına değil ayrı `IAyarlanabilir` interface'ine konuldu. `GuvenlikSistemi` kullanmadığı ayar metotlarını uygulamak zorunda kalmıyor. | Sınıflar ihtiyaç duymadıkları metotları uygulamaya zorlanmasın. |
| **D – Dependency Inversion (Bağımlılığı Tersine Çevirme)** | `CihazYoneticisi`, `KonsolBildirimServisi`'ne değil `IBildirimServisi` soyutlamasına bağlı ve servis constructor ile veriliyor. | Üst seviye sınıflar alt seviye sınıflara değil soyutlamalara bağlı olsun. |
