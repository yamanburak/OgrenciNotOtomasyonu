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
        static void VarsayilanVerileriYukle()
        {
            // Program açılışında anında test edilebilmesi için örnek kayıtlar
            KayitEkleYardimci("2026101", "Ahmet Yılmaz", 75, 85);
            KayitEkleYardimci("2026102", "Zeynep Kaya", 90, 95);
            KayitEkleYardimci("2026103", "Mehmet Demir", 45, 50);
            KayitEkleYardimci("2026104", "Elif Çelik", 60, 72);
            KayitEkleYardimci("2026105", "Caner Öztürk", 30, 40);
        }

        static void KayitEkleYardimci(string numara, string adSoyad, double vize, double finalNotu)
        {
            if (kayitliOgrenciSayisi >= MAX_OGRENCI) return;

            int idx = kayitliOgrenciSayisi;
            ogrenciNumaralari[idx] = numara.Trim();
            ogrenciAdlari[idx] = adSoyad.Trim();

            // Çok boyutlu diziye vize ve final notlarının atanması
            vizeFinalNotlari[idx, 0] = vize;
            vizeFinalNotlari[idx, 1] = finalNotu;

            // Değer döndüren metotlarla ortalama ve harf notu hesaplama
            agirlikliOrtalamalar[idx] = OrtalamaHesapla(vize, finalNotu);
            harfNotlari[idx] = HarfNotuBelirle(agirlikliOrtalamalar[idx]);

            kayitliOgrenciSayisi++;
        }

        static void YeniOgrenciEkle()
        {
            if (kayitliOgrenciSayisi >= MAX_OGRENCI)
            {
                Console.WriteLine("UYARI: Maksimum öğrenci kapasitesine (" + MAX_OGRENCI + ") ulaşıldı!");
                return;
            }

            Console.WriteLine("--- YENİ ÖĞRENCİ NOT GİRİŞİ ---");
            Console.Write("Öğrenci Numarası: ");
            string numara = (Console.ReadLine() ?? "").Trim();

            Console.Write("Öğrenci Adı Soyadı: ");
            string adSoyad = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrEmpty(numara) || string.IsNullOrEmpty(adSoyad))
            {
                Console.WriteLine("HATA: Numara veya Ad Soyad boş bırakılamaz!");
                return;
            }

            double vize = GecerliNotAl("Vize Notu (0-100): ");
            double finalNotu = GecerliNotAl("Final Notu (0-100): ");

            KayitEkleYardimci(numara, adSoyad, vize, finalNotu);
            Console.WriteLine($"\nBAŞARILI: {adSoyad} sisteme eklendi. Ortalama: {agirlikliOrtalamalar[kayitliOgrenciSayisi - 1]:F2} ({harfNotlari[kayitliOgrenciSayisi - 1]})");
        }

        static double GecerliNotAl(string mesaj)
        {
            double notDegeri = -1;
            bool gecerliMi = false;

            // Döngü 2: while ile hatalı giriş kontrolü (Mantıksal && ve ilişkisel operatörler)
            while (!gecerliMi)
            {
                Console.Write(mesaj);
                string girdi = (Console.ReadLine() ?? "").Replace(',', '.');

                if (double.TryParse(girdi, NumberStyles.Any, CultureInfo.InvariantCulture, out notDegeri)
                    && notDegeri >= 0 && notDegeri <= 100)
                {
                    gecerliMi = true;
                }
                else
                {
                    Console.WriteLine("HATA: Lütfen 0 ile 100 arasında geçerli bir sayısal değer giriniz!");
                }
            }

            return notDegeri;
        }
        // =========================================================================
        // 2. DEĞER DÖNDÜREN METOTLAR, KARAR YAPILARI (IF-ELSE IF), DİZİ & STRING İŞLEMLERİ
        // =========================================================================

        // Değer Döndüren Metot 1: Aritmetik operatörlerle ağırlıklı ortalama hesaplama
        static double OrtalamaHesapla(double vize, double finalNotu)
        {
            return (vize * VIZE_KATSAYI) + (finalNotu * FINAL_KATSAYI);
        }

        // Değer Döndüren Metot 2 & Karar Yapısı 2: if-else if merdiveni ile harf notu belirleme
        static string HarfNotuBelirle(double ortalama)
        {
            if (ortalama >= 90)
                return "AA";
            else if (ortalama >= 85)
                return "BA";
            else if (ortalama >= 80)
                return "BB";
            else if (ortalama >= 75)
                return "CB";
            else if (ortalama >= 70)
                return "CC";
            else if (ortalama >= 65)
                return "DC";
            else if (ortalama >= 60)
                return "DD";
            else if (ortalama >= 50)
                return "FD";
            else
                return "FF";
        }

        // Değer Döndüren Metot 3: switch-case ile harf notu akademik durum açıklaması
        static string DurumAciklamasiGetir(string harfNotu)
        {
            switch (harfNotu)
            {
                case "AA":
                case "BA":
                    return "Üstün Başarı (Geçti)";
                case "BB":
                case "CB":
                case "CC":
                    return "Başarılı (Geçti)";
                case "DC":
                case "DD":
                    return "Koşullu Geçti";
                case "FD":
                    return "Sorumlu / Başarısız (Kaldı)";
                default:
                    return "Başarısız (Kaldı)";
            }
        }
        static void TumOgrencileriListele()
        {
            if (kayitliOgrenciSayisi == 0)
            {
                Console.WriteLine("Kayıtlı öğrenci bulunmamaktadır.");
                return;
            }

            Console.WriteLine("NO".PadRight(10) + "AD SOYAD".PadRight(22) + "VİZE".PadRight(8) + "FİNAL".PadRight(8) + "ORT.".PadRight(8) + "HARF".PadRight(6) + "DURUM");
            Console.WriteLine(new string('-', 85));

            // Döngü 3: for döngüsü ve blok kapsamı (int i)
            for (int i = 0; i < kayitliOgrenciSayisi; i++)
            {
                string durum = DurumAciklamasiGetir(harfNotlari[i]);
                Console.WriteLine(
                    ogrenciNumaralari[i].PadRight(10) +
                    ogrenciAdlari[i].PadRight(22) +
                    vizeFinalNotlari[i, 0].ToString("F1").PadRight(8) +
                    vizeFinalNotlari[i, 1].ToString("F1").PadRight(8) +
                    agirlikliOrtalamalar[i].ToString("F2").PadRight(8) +
                    harfNotlari[i].PadRight(6) +
                    durum
                );
            }
        }
        static void NotlaraGoreSirala()
        {
            if (kayitliOgrenciSayisi == 0)
            {
                Console.WriteLine("Sıralanacak kayıt bulunamadı.");
                return;
            }

            // Orijinal dizilerin sırasını korumak için aktif kayıt kadar kopya diziler oluşturulur
            double[] siraliOrtalamalar = new double[kayitliOgrenciSayisi];
            string[] siraliAdlar = new string[kayitliOgrenciSayisi];

            // Dizi Metodu 1: Array.Copy
            Array.Copy(agirlikliOrtalamalar, siraliOrtalamalar, kayitliOgrenciSayisi);
            Array.Copy(ogrenciAdlari, siraliAdlar, kayitliOgrenciSayisi);

            // Dizi Metodu 2: Array.Sort (Paralel dizileri küçükten büyüğe sıralar)
            Array.Sort(siraliOrtalamalar, siraliAdlar);

            // Dizi Metodu 3: Array.Reverse (Sıralamayı yüksekten düşüğe çevirir)
            Array.Reverse(siraliOrtalamalar);
            Array.Reverse(siraliAdlar);

            Console.WriteLine("--- BAŞARI SIRALAMASI (YÜKSEKTEN DÜŞÜĞE) ---");
            for (int i = 0; i < kayitliOgrenciSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. {siraliAdlar[i].PadRight(22)} -> Ortalama: {siraliOrtalamalar[i]:F2}");
            }

            // Dizi Metodu 4: Array.IndexOf ile dönem birincisinin orijinal kayıt indeksini bulma
            double enYuksekNot = siraliOrtalamalar[0];
            int orijinalIndeks = Array.IndexOf(agirlikliOrtalamalar, enYuksekNot);
            if (orijinalIndeks != -1)
            {
                Console.WriteLine($"\nDönem Birincisi: {ogrenciAdlari[orijinalIndeks]} (Kayıt Sırası: #{orijinalIndeks + 1})");
            }
        }

        static void OgrenciAraVeFiltrele()
        {
            Console.WriteLine("--- STRING İŞLEMLERİ İLE ARAMA VE FİLTRELEME ---");
            Console.WriteLine("1. İsim / Soyisim İçeriğine Göre Ara (Contains / ToLower)");
            Console.WriteLine("2. Harf Notuna Göre Filtrele (Equals / ToUpper)");
            Console.Write("Seçiminiz (1-2): ");
            string altSecim = (Console.ReadLine() ?? "").Trim();

            if (altSecim == "1")
            {
                Console.Write("Aranacak kelime veya baş harf: ");
                string aranan = (Console.ReadLine() ?? "").Trim().ToLower();

                string[] aktifIsimler = new string[kayitliOgrenciSayisi];
                Array.Copy(ogrenciAdlari, aktifIsimler, kayitliOgrenciSayisi);

                int bulunanSayisi = 0;
                Console.WriteLine("\nEşleşen Kayıtlar:");

                // Döngü 4: foreach döngüsü ile string koleksiyon tarama
                foreach (string tamAd in aktifIsimler)
                {
                    // String metotları: ToLower, Contains, StartsWith, Split
                    if (tamAd.ToLower().Contains(aranan))
                    {
                        int indeks = Array.IndexOf(ogrenciAdlari, tamAd);
                        string[] adParcalari = tamAd.Split(' ');
                        string ilkAd = adParcalari[0];
                        bool basHarfEslesmesi = tamAd.ToLower().StartsWith(aranan);

                        Console.WriteLine($"- {tamAd} (İlk Ad: {ilkAd}) | Ort: {agirlikliOrtalamalar[indeks]:F2} | Harf: {harfNotlari[indeks]} | Başlangıç Eşleşmesi: {(basHarfEslesmesi ? "Evet" : "Hayır")}");
                        bulunanSayisi++;
                    }
                }

                if (bulunanSayisi == 0)
                    Console.WriteLine("Aramanızla eşleşen öğrenci bulunamadı.");
            }
            else if (altSecim == "2")
            {
                Console.Write("Filtrelenecek Harf Notu (örn: AA, BB, CC, FF): ");
                string hedefHarf = (Console.ReadLine() ?? "").Trim().ToUpper();

                bool kayitVarMi = false;
                for (int i = 0; i < kayitliOgrenciSayisi; i++)
                {
                    if (harfNotlari[i].Equals(hedefHarf, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"- {ogrenciNumaralari[i]} | {ogrenciAdlari[i]} -> {agirlikliOrtalamalar[i]:F2} ({harfNotlari[i]})");
                        kayitVarMi = true;
                    }
                }

                if (!kayitVarMi)
                    Console.WriteLine($"{hedefHarf} harf notuna sahip öğrenci bulunamadı.");
            }
            else
            {
                Console.WriteLine("Geçersiz alt menü seçimi!");
            }
        }

        // =========================================================================
        // 3. ÖZYİNELEMELİ (RECURSIVE) METOTLAR VE GENEL BAŞARI ANALİZİ
        // =========================================================================

        // Özyinelemeli Metot 1: Tüm öğrencilerin ağırlıklı ortalama toplamını özyinelemeli hesaplar
        static double OzyinelemeliNotToplami(double[] notDizisi, int indeks)
        {
            // Temel Durum (Base Case)
            if (indeks >= kayitliOgrenciSayisi)
            {
                return 0;
            }

            // Özyinelemeli Çağrı (Recursive Step)
            return notDizisi[indeks] + OzyinelemeliNotToplami(notDizisi, indeks + 1);
        }

        // Özyinelemeli Metot 2: Dersten başarılı olan (FF ve FD dışındaki) öğrenci sayısını özyinelemeli sayar
        static int OzyinelemeliBasariSayaci(string[] harfDizisi, int indeks)
        {
            // Temel Durum (Base Case)
            if (indeks >= kayitliOgrenciSayisi)
            {
                return 0;
            }

            // Mantıksal operatör (&&) ve koşul operatörü (?:) ile başarı kontrolü
            int gectiMi = (harfDizisi[indeks] != "FF" && harfDizisi[indeks] != "FD") ? 1 : 0;

            return gectiMi + OzyinelemeliBasariSayaci(harfDizisi, indeks + 1);
        }

        // Özyinelemeli Metot 3: Sınıf içindeki en düşük ortalamayı özyinelemeli bulur
        static double OzyinelemeliEnDusukNot(double[] notDizisi, int indeks)
        {
            if (indeks == kayitliOgrenciSayisi - 1)
            {
                return notDizisi[indeks];
            }

            double kalanEnDusuk = OzyinelemeliEnDusukNot(notDizisi, indeks + 1);
            return (notDizisi[indeks] < kalanEnDusuk) ? notDizisi[indeks] : kalanEnDusuk;
        }

        static void OzyinelemeliSinifAnalizi()
        {
            if (kayitliOgrenciSayisi == 0)
            {
                Console.WriteLine("Analiz yapılacak öğrenci kaydı bulunmamaktadır.");
                return;
            }

            // Özyinelemeli metotların çağrılması
            double toplamNot = OzyinelemeliNotToplami(agirlikliOrtalamalar, 0);
            double sinifOrtalamasi = toplamNot / kayitliOgrenciSayisi;

            int gecenOgrenciSayisi = OzyinelemeliBasariSayaci(harfNotlari, 0);
            int kalanOgrenciSayisi = kayitliOgrenciSayisi - gecenOgrenciSayisi;
            double basariYuzdesi = ((double)gecenOgrenciSayisi / kayitliOgrenciSayisi) * 100.0;
            double enDusukOrtalama = OzyinelemeliEnDusukNot(agirlikliOrtalamalar, 0);

            Console.WriteLine("=================================================================");
            Console.WriteLine("          ÖZYİNELEMELİ (RECURSIVE) SINIF BAŞARI ANALİZİ          ");
            Console.WriteLine("=================================================================");
            Console.WriteLine($"Toplam Kayıtlı Öğrenci Sayısı : {kayitliOgrenciSayisi}");
            Console.WriteLine($"Sınıf Genel Not Ortalaması    : {sinifOrtalamasi:F2}");
            Console.WriteLine($"Dersi Geçen Öğrenci Sayısı    : {gecenOgrenciSayisi}");
            Console.WriteLine($"Dersten Kalan Öğrenci Sayısı  : {kalanOgrenciSayisi}");
            Console.WriteLine($"Genel Sınıf Başarı Yüzdesi    : %{basariYuzdesi:F1}");
            Console.WriteLine($"Sınıf İçi En Düşük Ortalama   : {enDusukOrtalama:F2}");
            Console.WriteLine("-----------------------------------------------------------------");

            // Koşul (ternary) operatörü ile genel değerlendirme
            string genelDurum = (sinifOrtalamasi >= 65.0 && basariYuzdesi >= 70.0)
                ? "Sınıf genel başarı düzeyi YÜKSEK."
                : "Sınıf genel başarı düzeyi GELİŞTİRİLMELİ.";

            Console.WriteLine($"Akademik Değerlendirme        : {genelDurum}");
        }
    }
}