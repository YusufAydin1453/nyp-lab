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
