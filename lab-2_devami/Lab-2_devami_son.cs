using System;
using System.Collections.Generic;

namespace CihazYonetimi
{
    public interface IAyarlanabilir
    {
        string AyarAciklamasi { get; }
        void AyarYap(int deger);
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

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
                return;
            }
            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
                return;
            }
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.Write($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int parlaklik = 50;

        public int Parlaklik
        {
            get { return parlaklik; }
            set
            {
                if (value < 1 || value > 100)
                {
                    Console.WriteLine("Parlaklık 1-100 arasında olmalıdır! Önceki değer korundu.");
                    return;
                }
                parlaklik = value;
                Console.WriteLine($"{Ad} parlaklığı %{parlaklik} yapıldı.");
            }
        }

        public string AyarAciklamasi => "Parlaklık (1-100)";

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap(int deger)
        {
            Parlaklik = deger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int hedefSicaklik = 24;

        public int HedefSicaklik
        {
            get { return hedefSicaklik; }
            set
            {
                if (value < 16 || value > 30)
                {
                    Console.WriteLine("Sıcaklık 16-30 °C arasında olmalıdır! Önceki değer korundu.");
                    return;
                }
                hedefSicaklik = value;
                Console.WriteLine($"{Ad} hedef sıcaklığı {hedefSicaklik} °C yapıldı.");
            }
        }

        public string AyarAciklamasi => "Hedef sıcaklık (16-30 °C)";

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap(int deger)
        {
            HedefSicaklik = deger;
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

    class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>();

        static void Main(string[] args)
        {
            cihazlar.Add(new Lamba(1, "Salon Lambası"));
            cihazlar.Add(new Klima(2, "Yatak Odası Kliması"));
            cihazlar.Add(new GuvenlikSistemi(3, "Kapı Alarmı"));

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
                    case "1": CihazlariListele(); break;
                    case "2": CihazEkle(); break;
                    case "3": CihazAc(); break;
                    case "4": CihazKapat(); break;
                    case "5": CihazAyarla(); break;
                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }

        static void CihazlariListele()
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

        static void CihazEkle()
        {
            int kimlik = SayiOku("Cihaz kimliği: ");

            if (CihazBul(kimlik) != null)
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
                case 1:
                    yeniCihaz = new Lamba(kimlik, ad);
                    break;
                case 2:
                    yeniCihaz = new Klima(kimlik, ad);
                    break;
                case 3:
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    break;
                default:
                    Console.WriteLine("Geçersiz cihaz türü!");
                    return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz başarıyla eklendi.");
        }

        static void CihazAc()
        {
            Cihaz cihaz = CihazBul(SayiOku("Açılacak cihazın kimliği: "));
            if (cihaz == null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }
            cihaz.Ac();
        }

        static void CihazKapat()
        {
            Cihaz cihaz = CihazBul(SayiOku("Kapatılacak cihazın kimliği: "));
            if (cihaz == null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }
            cihaz.Kapat();
        }

        static void CihazAyarla()
        {
            Cihaz cihaz = CihazBul(SayiOku("Ayarlanacak cihazın kimliği: "));
            if (cihaz == null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (!(cihaz is IAyarlanabilir ayarlanabilir))
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değil, yalnızca açılıp kapatılabilir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"{cihaz.Ad} kapalı! Ayar yapmak için önce cihazı açınız.");
                return;
            }

            int deger = SayiOku($"Yeni {ayarlanabilir.AyarAciklamasi}: ");
            ayarlanabilir.AyarYap(deger);
        }

        static Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                    return c;
            }
            return null;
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
