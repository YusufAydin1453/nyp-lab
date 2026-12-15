using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CihazYonetimi.Hafta4
{
    public interface IAyarlanabilir
    {
        string AyarAciklamasi { get; }
        string MevcutAyar { get; }
        bool AyarYap(int deger);
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public interface IKayitServisi
    {
        void Kaydet(string islem);
        List<string> GecmisiGetir();
    }

    public interface ISenaryo
    {
        string Ad { get; }
        string Aciklama { get; }
        void Calistir(CihazYoneticisi yonetici);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    public class DosyaKayitServisi : IKayitServisi
    {
        private readonly string dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        public void Kaydet(string islem)
        {
            try
            {
                string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {islem}{Environment.NewLine}";
                File.AppendAllText(dosyaYolu, satir, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"İşlem dosyaya kaydedilemedi: {ex.Message}");
            }
        }

        public List<string> GecmisiGetir()
        {
            List<string> kayitlar = new List<string>();

            try
            {
                if (!File.Exists(dosyaYolu))
                    return kayitlar;

                foreach (string satir in File.ReadAllLines(dosyaYolu, Encoding.UTF8))
                {
                    if (!string.IsNullOrWhiteSpace(satir))
                        kayitlar.Add(satir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"İşlem geçmişi okunamadı: {ex.Message}");
            }

            return kayitlar;
        }
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public bool Ac()
        {
            if (AcikMi)
                return false;

            AcikMi = true;
            return true;
        }

        public bool Kapat()
        {
            if (!AcikMi)
                return false;

            AcikMi = false;
            return true;
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.Write($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; } = 50;

        public string AyarAciklamasi => "parlaklık (1-100)";
        public string MevcutAyar => $"%{Parlaklik} parlaklığa";

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public bool AyarYap(int deger)
        {
            if (deger < 1 || deger > 100)
                return false;

            Parlaklik = deger;
            return true;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; } = 24;

        public string AyarAciklamasi => "hedef sıcaklık (16-30 °C)";
        public string MevcutAyar => $"{HedefSicaklik} dereceye";

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public bool AyarYap(int deger)
        {
            if (deger < 16 || deger > 30)
                return false;

            HedefSicaklik = deger;
            return true;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine();
        }
    }

    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış";
        public string Aciklama => "Bütün lambalar ve klimalar kapanır, güvenlik sistemi açılır.";

        public void Calistir(CihazYoneticisi yonetici)
        {
            foreach (Cihaz cihaz in yonetici.Cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                    yonetici.CihazKapat(cihaz.Kimlik, out _);
                else if (cihaz is GuvenlikSistemi)
                    yonetici.CihazAc(cihaz.Kimlik, out _);
            }
        }
    }

    public class GeceSenaryosu : ISenaryo
    {
        private const int GeceSicakligi = 22;

        public string Ad => "Gece";
        public string Aciklama => $"Bütün lambalar kapanır, klimalar açılıp {GeceSicakligi} °C'ye ayarlanır, güvenlik sistemi açılır.";

        public void Calistir(CihazYoneticisi yonetici)
        {
            foreach (Cihaz cihaz in yonetici.Cihazlar)
            {
                if (cihaz is Lamba)
                {
                    yonetici.CihazKapat(cihaz.Kimlik, out _);
                }
                else if (cihaz is Klima)
                {
                    yonetici.CihazAc(cihaz.Kimlik, out _);
                    yonetici.CihazAyarla(cihaz.Kimlik, GeceSicakligi, out _);
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    yonetici.CihazAc(cihaz.Kimlik, out _);
                }
            }
        }
    }

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar = new List<Cihaz>();
        private readonly IBildirimServisi bildirimServisi;
        private readonly IKayitServisi kayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
        {
            this.bildirimServisi = bildirimServisi;
            this.kayitServisi = kayitServisi;
        }

        public IReadOnlyList<Cihaz> Cihazlar => cihazlar.AsReadOnly();

        private void IslemTamamlandi(string mesaj)
        {
            bildirimServisi.BildirimGonder(mesaj);
            kayitServisi.Kaydet(mesaj);
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
        }

        public void BaslangicCihaziEkle(Cihaz cihaz)
        {
            if (cihaz != null && CihazBul(cihaz.Kimlik) == null)
                cihazlar.Add(cihaz);
        }

        public bool CihazEkle(Cihaz cihaz, out string hata)
        {
            hata = null;

            if (cihaz == null)
            {
                hata = "Geçersiz cihaz!";
                return false;
            }

            if (CihazBul(cihaz.Kimlik) != null)
            {
                hata = "Bu kimliğe sahip bir cihaz zaten var!";
                return false;
            }

            cihazlar.Add(cihaz);
            IslemTamamlandi($"{cihaz.Ad} ({cihaz.GetType().Name}) sisteme eklendi.");
            return true;
        }

        public void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz yok.");
                return;
            }

            foreach (Cihaz c in cihazlar)
            {
                c.BilgileriGoster();
            }
        }

        public bool CihazAc(int kimlik, out string hata)
        {
            hata = null;
            Cihaz cihaz = CihazBul(kimlik);

            if (cihaz == null)
            {
                hata = "Bu kimliğe sahip bir cihaz bulunamadı!";
                return false;
            }

            if (!cihaz.Ac())
            {
                hata = $"{cihaz.Ad} zaten açık.";
                return false;
            }

            IslemTamamlandi($"{cihaz.Ad} açıldı.");
            return true;
        }

        public bool CihazKapat(int kimlik, out string hata)
        {
            hata = null;
            Cihaz cihaz = CihazBul(kimlik);

            if (cihaz == null)
            {
                hata = "Bu kimliğe sahip bir cihaz bulunamadı!";
                return false;
            }

            if (!cihaz.Kapat())
            {
                hata = $"{cihaz.Ad} zaten kapalı.";
                return false;
            }

            IslemTamamlandi($"{cihaz.Ad} kapatıldı.");
            return true;
        }

        public IAyarlanabilir AyarlanabilirCihazBul(int kimlik, out string hata)
        {
            hata = null;
            Cihaz cihaz = CihazBul(kimlik);

            if (cihaz == null)
            {
                hata = "Bu kimliğe sahip bir cihaz bulunamadı!";
                return null;
            }

            if (!(cihaz is IAyarlanabilir ayarlanabilir))
            {
                hata = $"{cihaz.Ad} ayarlanabilir bir cihaz değil, yalnızca açılıp kapatılabilir.";
                return null;
            }

            if (!cihaz.AcikMi)
            {
                hata = $"{cihaz.Ad} kapalı! Ayar yapmak için önce cihazı açınız.";
                return null;
            }

            return ayarlanabilir;
        }

        public bool CihazAyarla(int kimlik, int deger, out string hata)
        {
            IAyarlanabilir ayarlanabilir = AyarlanabilirCihazBul(kimlik, out hata);
            if (ayarlanabilir == null)
                return false;

            if (!ayarlanabilir.AyarYap(deger))
            {
                hata = $"Geçersiz değer! Geçerli aralık: {ayarlanabilir.AyarAciklamasi}. Önceki ayar korundu.";
                return false;
            }

            Cihaz cihaz = CihazBul(kimlik);
            IslemTamamlandi($"{cihaz.Ad} {ayarlanabilir.MevcutAyar} ayarlandı.");
            return true;
        }

        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null)
                return;

            senaryo.Calistir(this);
            IslemTamamlandi($"{senaryo.Ad} senaryosu çalıştırıldı.");
        }

        public List<string> IslemGecmisiniGetir()
        {
            return kayitServisi.GecmisiGetir();
        }
    }

    class Program
    {
        static CihazYoneticisi yonetici;

        static readonly List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

            yonetici.BaslangicCihaziEkle(new Lamba(1, "Salon Lambası"));
            yonetici.BaslangicCihaziEkle(new Lamba(2, "Yatak Odası Lambası"));
            yonetici.BaslangicCihaziEkle(new Klima(3, "Salon Kliması"));
            yonetici.BaslangicCihaziEkle(new GuvenlikSistemi(4, "Güvenlik Sistemi"));

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV SİMÜLATÖRÜ =====");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Çalıştır");
                Console.WriteLine("7 - İşlem Geçmişini Göster");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": yonetici.CihazlariListele(); break;
                    case "2": CihazEkleMenu(); break;
                    case "3": CihazAcMenu(); break;
                    case "4": CihazKapatMenu(); break;
                    case "5": CihazAyarlaMenu(); break;
                    case "6": SenaryoCalistirMenu(); break;
                    case "7": IslemGecmisiniGosterMenu(); break;
                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz menü seçimi! Lütfen 0-7 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        static void CihazEkleMenu()
        {
            int kimlik = SayiOku("Cihaz kimliği: ");

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz!");
                return;
            }

            Console.WriteLine("Cihaz türleri:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - GuvenlikSistemi");

            Cihaz yeniCihaz;
            switch (SayiOku("Tür seçiniz: "))
            {
                case 1: yeniCihaz = new Lamba(kimlik, ad); break;
                case 2: yeniCihaz = new Klima(kimlik, ad); break;
                case 3: yeniCihaz = new GuvenlikSistemi(kimlik, ad); break;
                default:
                    Console.WriteLine("Geçersiz cihaz türü!");
                    return;
            }

            if (!yonetici.CihazEkle(yeniCihaz, out string hata))
                Console.WriteLine(hata);
        }

        static void CihazAcMenu()
        {
            int kimlik = SayiOku("Açılacak cihazın kimliği: ");
            if (!yonetici.CihazAc(kimlik, out string hata))
                Console.WriteLine(hata);
        }

        static void CihazKapatMenu()
        {
            int kimlik = SayiOku("Kapatılacak cihazın kimliği: ");
            if (!yonetici.CihazKapat(kimlik, out string hata))
                Console.WriteLine(hata);
        }

        static void CihazAyarlaMenu()
        {
            int kimlik = SayiOku("Ayarlanacak cihazın kimliği: ");

            IAyarlanabilir ayarlanabilir = yonetici.AyarlanabilirCihazBul(kimlik, out string hata);
            if (ayarlanabilir == null)
            {
                Console.WriteLine(hata);
                return;
            }

            int deger = SayiOku($"Yeni {ayarlanabilir.AyarAciklamasi}: ");
            if (!yonetici.CihazAyarla(kimlik, deger, out hata))
                Console.WriteLine(hata);
        }

        static void SenaryoCalistirMenu()
        {
            Console.WriteLine("Mevcut senaryolar:");
            for (int i = 0; i < senaryolar.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}: {senaryolar[i].Aciklama}");
            }

            int secim = SayiOku("Senaryo seçiniz: ");
            if (secim < 1 || secim > senaryolar.Count)
            {
                Console.WriteLine("Geçersiz senaryo seçimi!");
                return;
            }

            ISenaryo senaryo = senaryolar[secim - 1];
            yonetici.SenaryoCalistir(senaryo);
        }

        static void IslemGecmisiniGosterMenu()
        {
            List<string> kayitlar = yonetici.IslemGecmisiniGetir();

            if (kayitlar.Count == 0)
            {
                Console.WriteLine("Henüz kayıt bulunmamaktadır.");
                return;
            }

            Console.WriteLine("===== İŞLEM GEÇMİŞİ =====");
            foreach (string kayit in kayitlar)
            {
                Console.WriteLine(kayit);
            }
        }

        static int SayiOku(string mesaj)
        {
            int sayi;
            Console.Write(mesaj);
            while (!int.TryParse(Console.ReadLine(), out sayi))
            {
                Console.Write("Lütfen geçerli bir sayı giriniz: ");
            }
            return sayi;
        }
    }
}
