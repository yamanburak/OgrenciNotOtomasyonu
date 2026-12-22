using System;
using System.Globalization;

namespace OgrenciNotOtomasyonu
{
    internal class Program
    {
        // =========================================================================
        // 1. DEĞİŞKEN KAPSAMI (CLASS / GLOBAL SCOPE) VE SABİTLER
        // =========================================================================
        const int MAX_OGRENCI = 50;
        const double VIZE_KATSAYI = 0.40;
        const double FINAL_KATSAYI = 0.60;

        // Çok boyutlu dizi: [öğrenci_indeksi, 0] -> Vize Notu, [öğrenci_indeksi, 1] -> Final Notu
        static double[,] vizeFinalNotlari = new double[MAX_OGRENCI, 2];

        // Paralel tek boyutlu diziler
        static string[] ogrenciAdlari = new string[MAX_OGRENCI];
        static string[] ogrenciNumaralari = new string[MAX_OGRENCI];
        static double[] agirlikliOrtalamalar = new double[MAX_OGRENCI];
        static string[] harfNotlari = new string[MAX_OGRENCI];

        static int kayitliOgrenciSayisi = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            VarsayilanVerileriYukle();

            // Yerel (Local) değişken kapsamı
            int secim = 0;

            // Döngü 1: do-while ile ana menü kontrolü
            do
            {
                Console.Clear();
                Console.WriteLine("=================================================================");
                Console.WriteLine("       ÖĞRENCİ DERS NOTU VE BAŞARI ANALİZ OTOMASYONU             ");
                Console.WriteLine("=================================================================");
                Console.WriteLine("1. Yeni Öğrenci ve Vize/Final Notu Ekle");
                Console.WriteLine("2. Tüm Öğrenci Notlarını ve Harf Notlarını Listele");
                Console.WriteLine("3. Başarı Sıralaması (Dizi Metotları ile Yüksekten Düşüğe)");
                Console.WriteLine("4. İsim veya Harf Notuna Göre Arama / Filtreleme (String İşlemleri)");
                Console.WriteLine("5. Özyinelemeli (Recursive) Sınıf Ortalaması ve Başarı Analizi");
                Console.WriteLine("0. Çıkış");
                Console.WriteLine("-----------------------------------------------------------------");
                Console.Write("Lütfen işleminizi seçiniz (0-5): ");

                string giris = Console.ReadLine() ?? "";
                if (!int.TryParse(giris, out secim))
                {
                    secim = -1;
                }

                Console.WriteLine();

                // Karar Yapısı 1: switch-case ile menü yönlendirmesi
                switch (secim)
                {
                    case 1:
                        YeniOgrenciEkle();
                        break;
                    case 2:
                        TumOgrencileriListele();
                        break;
                    case 3:
                        NotlaraGoreSirala();
                        break;
                    case 4:
                        OgrenciAraVeFiltrele();
                        break;
                    case 5:
                        OzyinelemeliSinifAnalizi();
                        break;
                    case 0:
                        Console.WriteLine("Sistemden çıkılıyor. İyi çalışmalar dileriz!");
                        break;
                    default:
                        Console.WriteLine("HATA: Geçersiz seçim yaptınız! Lütfen 0 ile 5 arasında bir değer girin.");
                        break;
                }

                if (secim != 0)
                {
                    Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
                    Console.ReadKey();
                }

            } while (secim != 0);
        }