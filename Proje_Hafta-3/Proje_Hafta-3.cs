using System;
using System.Collections.Generic;

namespace CihazYonetimi.Hafta3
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

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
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

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar = new List<Cihaz>();
        private readonly IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            this.bildirimServisi = bildirimServisi;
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} sisteme eklendi.");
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

            bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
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

            bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} {ayarlanabilir.MevcutAyar} ayarlandı.");
            return true;
        }
    }

    class Program
    {
        static CihazYoneticisi yonetici;

        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            yonetici = new CihazYoneticisi(bildirimServisi);

            string hata;
            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"), out hata);
            yonetici.CihazEkle(new Klima(2, "Salon Kliması"), out hata);
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Güvenlik Sistemi"), out hata);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== CİHAZ YÖNETİMİ =====");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": yonetici.CihazlariListele(); break;
                    case "2": CihazEkleMenu(); break;
                    case "3": CihazAcMenu(); break;
                    case "4": CihazKapatMenu(); break;
                    case "5": CihazAyarlaMenu(); break;
                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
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
            Console.WriteLine("1. Lamba");
            Console.WriteLine("2. Klima");
            Console.WriteLine("3. GuvenlikSistemi");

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
