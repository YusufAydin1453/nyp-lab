using System;
using System.Collections.Generic;

namespace CihazYonetimi
{
    
    public enum CihazTuru
    {
        Bilgisayar = 1,
        Telefon,
        Tablet,
        Yazici,
        Televizyon
    }

    
    public class Cihaz
    {
        
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

       
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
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

        
        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz{
        private int parlaklik = 100;

        public int parlaklik{

            get { return parlaklik; }
            set { 
                
                if (value < 0 || value > 100){

                    ConsoleWriteLine("parlaklik sifir yuz arasinda olmalidir, onceki deger degistirilmedi.")
                    return;
                } 
                parlaklik = value;
                Console.WriteLine($"{Ad} parlakigi %{parlaklik} yapildi.");
                
                }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad, Cihazturu.Lamba)
        {}

        public override void BilgileriGoster(){

            base.BilgileriGoster();
            Console.WriteLine($" | Parlaklik: %{Parlaklik}");
        }


        


    }


    public class Klima : Cihaz{

        private int hedefSicaklik = 22;


        public int HedefSicaklik{
            get{ return hedefSicaklik; }
            set{
                if( value <16 || value > 30){
                    Console:writeLine("sicaklik 16-30 dereec araliginda olmalidir. ilk sicaklik degistirilmedi");
                    return;
                }
                hedefSicaklik = value;
                Console.WriteLine($"{Ad} hedef sicakligi {hedefSicaklik} derece yapıldı.");
            }
        }

        public Klima( int kimlik, string ad) : base(kimlik, ad, Cihazturu.Klima){

        }
        
        public override void BilgileriGoster(){

            base.BilgileriGoster();
            Console.WriteLine($" | Hedef Sıcaklık: {HedefSicaklik} derece");
        }
    }


    public class GuvenlikSistemi : Cihaz{

        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi){

        }

        public override void BilgileriGoster(){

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
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        CihazEkle();
                        break;
                    case "3":
                        CihazAc();
                        break;
                    case "4":
                        CihazKapat();
                        break;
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
            foreach (CihazTuru t in Enum.GetValues(typeof(CihazTuru)))
            {
                Console.WriteLine($"{(int)t}. {t}");
            }

            int turNo = SayiOku("Tür seçiniz: ");
            if (!Enum.IsDefined(typeof(CihazTuru), turNo))
            {
                Console.WriteLine("Geçersiz cihaz türü!");
                return;
            }

            Cihaz yeniCihaz;
            switch ((CihazTuru)turNo){

                case CihazTuru.Lamba:
                yeniCihaz = new Lamba(kimlik, ad);
                break;
                case CihazTuru.Klima:
                yeniCihaz = new Klima(kimlik, ad);
                break;
                case CihazTuru.GuvenlikSistemi:
                yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                break;

            }

            cihazlar.Add(yeniCihaz);
            Console:Writeline("Cihaz başarıyla eklendi.");
        }

        static void CihazAc()
        {
           Cihaz cihaz = CihazBul(SayiOku("Açılacak cihazın kimliği: "));
           if (cihaz == null){

            Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
            return;
           }
           cihaz.Ac();

        }

        static void CihazKapat()
        {
            Cihaz cihaz = CihazBul(SayiOku("kapatılacak Cihazın kinliği:"));
            if(cihaz == null){
                Console.WriteLine("Bu kimliğe sahip cihaz bulunamadı.");
                return;
            }
            cihaz.Kapat();
        }

        static void CihazAyarla(){

            Cihaz cihaz = CihazBul(SayiOku("Ayarlanacak Cİhazın Kimliği:"));
            if (cihaz == null){

                Console.WriteLine("Bu kimliğe sahip ciahz bulunamadı");
                return;
            }
            if( cihaz is Lamba lamba){
                lamba.Parlaklik = SayiOku("Yeni parlaklık:");
            

            }
            else if (cihaz is Klima klima){
                Klima.HedefSicaklik = SayiOku("Yeni sicaklik:");

            }
            else{

                Console.WriteLine("Guvenlik sistemi sadece açılıp kapanabilir.")
            }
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
