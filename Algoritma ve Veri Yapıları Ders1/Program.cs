using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Algoritma_ve_Veri_Yapıları_Ders1
{
    internal class Program
    {
        //enum Islemler     //Switch Case için oluşturuldu
        //{
        //    Toplama=2,
        //    Cikarma=3,
        //    Carpma=4,
        //    Bölme=5
        //}

        static void Main(string[] args)
        {
            /*Giriş
            Console.WriteLine("Hello World!");
            Console.WriteLine("isminiz Nedir?");
            var input = Console.ReadLine();
            Console.WriteLine("Merhaba " + input);
            */

            //DEĞİŞKENLER
            //Tip
            //int sayi = 1;
            //double pi = 3.14;
            //char secim = 'e';
            //bool dogruMu = true;

            //Tanımlama-Atama
            //DeğişkenÖrneği();
            //DeğişkenÖrneği2();

            //private static void DeğişkenÖrneği()
            //{
            //    int sayi = 4;
            //    Console.WriteLine(sayi + 8);
            //    Console.WriteLine(sayi - 9);
            //    Console.WriteLine(sayi * sayi);
            //    Console.WriteLine(sayi / 3);
            //    Console.WriteLine(sayi + 3 * 4);
            //}

            //private static void DeğişkenÖrneğ()
            //{
            //    string isim = "Taylan";
            //    Console.WriteLine("Merhaba " + isim);
            //    isim = "Ümit Taylan";
            //    Console.WriteLine("Merhaba Sayın " + isim);
            //}

            //DİZE DEĞİŞMEZLERİ VE SABİT TANIMLAMA
            //string İfade = Console.ReadLine();
            //ÖRTÜLÜ Değşken
            //var ifade = Console.ReadLine();
            //ÖrtülüDeğişkenTanımı
            //{
            //    var ifade = Console.ReadKey();    //ReadKey kendi tipi olduğu için başka bir tipe dönüşmez(var)
            //    Console.WriteLine(ifade.Key);
            //    Console.WriteLine(ifade.KeyChar);
            //}


            //var ifade = "Merhaba Dünya";
            //Console.WriteLine(ifade);
            //Console.WriteLine(ifade.Length);
            //Console.WriteLine(ifade.ToUpper());
            //Console.WriteLine(ifade.ToLower());
            //Console.WriteLine(ifade.TrimStart());
            //Console.WriteLine(ifade.TrimEnd());
            //Console.WriteLine(ifade.Trim(ifade[0]));
            //Console.WriteLine(ifade[1]);
            //Console.WriteLine(ifade.Trim(ifade[ifade.Length-1]));





            //OPERATÖRLER
            //Mantıksal Operatörler,
            //int A=20, B=20;
            //Console.WriteLine(A>B && A>5);   // && ve
            //Console.WriteLine(A>B || B>5);   // || veya
            //Console.ReadKey();



            //İF-ELSE
            //    Console.WriteLine("Bir sayı giriniz");
            //    int sayi =Convert.ToInt32(Console.ReadLine());
            //    if (sayi % 2 == 0)          // ; Kullanılmaz
            //    {
            //        Console.WriteLine($"{sayi}, çift bir sayidir");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{sayi} tek bir sayidir");
            //    }
            //}


            //SWİTCH-CASE
            //int sayi1 = 20, sayi2 = 30;
            //Islemler secim = (Islemler) (new Random().Next(2,5));
            //switch (secim)
            //{
            //    case Islemler.Toplama:
            //        Console.WriteLine($"{sayi1}+{sayi2}={sayi1+sayi2}");
            //        break;
            //    case Islemler.Cikarma:
            //        Console.WriteLine($"{sayi1}-{sayi2}={sayi1 - sayi2}");
            //        break; ;
            //    case Islemler.Carpma:
            //        Console.WriteLine($"{sayi1}*{sayi2}={sayi1 * sayi2}");
            //        break; ;
            //    case Islemler.Bölme:
            //        Console.WriteLine($"{sayi1}/{sayi2}={sayi1 / sayi2}");
            //        break; ;
            //    default:
            //        Console.WriteLine("\aGeçersiz İşlem!");
            //        break; ;
            //}

            //char k = 'e';
            //switch (k)
            //{
            //    case 'a':
            //        break;
            //    case 'b':
            //        break;
            //    default:
            //        break;
            //}
            //Console.ReadKey();


            //DÖNGÜLER
            //While

            //int i = 0;
            //while (i<10)
            //{
            //    Console.WriteLine(i);
            //    i++;
            //}

            //int i = 0;
            //while (i < 1906)
            //{
            //    Console.WriteLine($"şampiyon galatasary");
            //    i++;
            //}
            //Console.WriteLine(1905);

            //int i = 0;
            //while (i <= 10)
            //{
            //    Console.WriteLine("{0,-3}{1,-3}", i, i * i);
            //    i++;
            //}

            //Console.WriteLine("\a");

            //Do-While
            //int a = 8; 
            //do
            //{
            //    Console.WriteLine("{0,10}",a*a*a);
            //    a -= 2;
            //}
            //while (a>0);


            //For
            //for (int i = 0; i < 100; i += 5)
            //{
            //    Console.WriteLine(i);
            //}


            //int a = Convert.ToInt32(Console.ReadLine());
            //for (int i = 0; i <= a; i++)
            //{
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write("({0},{1})", i, j);
            //    }
            //    Console.WriteLine();
            //}




            //DİZİLER
            //Dizi Tanımlama
            //int[] numaralar;

            //Başlatma
            //numaralar = new int[3];
            //numaralar[0] = 2;
            //numaralar[1] = 6;
            //numaralar[2] = 9;


            //for (int i = 0; i <=numaralar.Length; i++)
            //{
            //    Console.WriteLine(numaralar[i]);
            //}

            //Tanımlama, Başlatma, Atama


            //int[] sayılar = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //for (int i = 0; i <= sayılar.Length; i++)
            //{
            //    Console.WriteLine($"Sayılar[{i}] = " +
            //        $"{sayılar[i]}");

            //}
            //Console.ReadKey();

            //ÇOK BOYUTLU DİZİLER
            //Console.WriteLine("Dizi Elemanı Giriniz ");
            //int boyut = Convert.ToInt32(Console.ReadLine());


            //int[] sayilar = new int[boyut];
            //var r = new Random();

            //for (int i = 0; i < sayilar.Length; i++)
            //    sayilar[i] = r.Next(1, 10);
            //Console.WriteLine();
            //foreach (var s in sayilar)
            //{
            //    Console.WriteLine($"{s,5} {s * s}");
            //}




            //double[,] Matris = new double[,]
            //{
            //    {1,2,3,4},
            //    {2,3,4,5},
            //    {3,4,5,6},
            //    {4,5,6,7}
            //};                    // Bir virgül dizinin iki boyutlu old. söyler
            //double Toplam = 0;
            //for (int i = 0; i < Matris.GetLength(0); i++)
            //{
            //    for (int j = 0; j < Matris.GetLength(1); j++)
            //    {
            //        if (i == j)
            //            Matris[i, j] = -1;

            //        if (Matris[i, j] % 2 == 0)
            //            Matris[i, j] = 0;

            //        Toplam += Matris[i, j];

            //        Console.Write($"{Matris[i, j],5}");


            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine($"Toplam: {Toplam}");






            //ARRAYLİST

            //Tanımlama
            //ArrayList arrayList = new ArrayList()
            //{
            //    10,"Btk Akademi", true, 'e'
            //};

            //Console.WriteLine(arrayList[0]);

            //Ekleme
            //arrayList.Add(10);   //boxing   yazdırdığımız zaman int,str vs. değil object türünde gelir
            //arrayList.Add("Btk Akademi");
            //arrayList.Add(true);
            //arrayList.Add('e');

            //int[] sayilar = new int[] { 23, 44, 55 };
            //arrayList.AddRange(sayilar);   // Bir dizi gibi koleksiyon eklenirse AddRange kullanılır


            //Dolaşma
            //foreach (var t in arrayList)
            //{
            //    Console.Write($"{t} ");
            //}
            //Console.WriteLine();

            //Elemana Erişme
            //Console.WriteLine(arrayList[4]);



            //Elemana Erişme- Atama

            //int x = (int)arrayList[0];  // Objeden int'e dönüşemez bu yüzden (int eklenir) unboxing
            //Console.WriteLine(x+10);


            //Eleman Silme
            //arrayList.Remove(10);
            //arrayList.RemoveAt();  // index değeri

            //arrayList.RemoveRange(3, 3);   //3. indexten başlayıp 3 eleman siler
            //foreach (var t in arrayList)
            //{
            //    Console.Write($"{t} ");
            //}
            //Console.WriteLine();




            // List<T>  | T -> Type

            //Tanımlama
            //var sayilar = new List<int>() { 10, 20, 30 }; // List<int> de gelebilir var yerine 


            //Ekleme


            //int x = 55;
            //int[] Seri = new int[] {40,50,60};
            //sayilar.Add(10);
            //sayilar.Add(20);
            //sayilar.Add(30);
            //sayilar.Add(x);
            //sayilar.AddRange(Seri);  // Bunun yerine foreach döngüsüyle de yapılabilirdi ama uzun olurdu
            //sayilar.AddRange(new int[] {1,2,3,4});

            //Araya Ekleme
            //sayilar.Insert(5, 70);
            //sayilar.InsertRange(4, new int[] { 62, 64, 66, 68 });


            //Listeden Atma



            //sayilar.RemoveAt(3);    // index


            //foreach (var /*int*/ s in sayilar)
            //{
            //    Console.Write($"{s,5}");
            //}

            //sayilar.RemoveAt(sayilar.IndexOf(55));  // IndexOf belirtilenin ındexini verir



            //METOTLAR(FONKSİYONLAR)(YORDAM)(ALT YORDAM)


            int buyuk = Karsilastir(3, 5);

            Console.WriteLine(buyuk);


            //double Kare = KareAl(999.999);
            //Console.WriteLine(Kare);
            //double ÜsDört = KareAl(Kare);
            //Console.WriteLine(ÜsDört);


            //double toplam = SeriToplama(15.3,20.8,25.97);

            //Console.WriteLine("{0,5:0.##}",toplam);    //## işareti virgülden sonra sadece iki basamak olacağını söyler



            //Console.WriteLine(SeriToplama(23.7,23.4,12.8));






            //double odenecekMiktar = SatısYap(100);
            //Console.WriteLine(odenecekMiktar);


            //double odenecekMiktar2 = SatısYap(100, .2);
            //Console.WriteLine(odenecekMiktar2);






            //int x = 10;
            //int y = 20;
            //Console.WriteLine("{0},{1}",x,y);
            //Degistir(ref x, ref y);
            //Console.WriteLine("{0},{1}",x,y);





            //Liste Uygulamaları



            var SEHİRLER = new List<string>()
            {
                "Ankara",
                "İstanbul",
                "Ordu",
                "İzmir",
                "Samsun"
            };

            //foreach (string s in SEHİRLER)
            //{
            //    Console.WriteLine(s);
            //}


            //Lambda expression =>
            SEHİRLER.ForEach(s => Console.WriteLine(s));
            Console.WriteLine(new string('-',50));

            var iller = SEHİRLER;     //bu iki referans tipli veri farklı adreslerden aynı değerlere eşlenir ve değerlerdeki değişiklik ikisinide etkiler
            SEHİRLER.Add("Sinop");

            iller.ForEach(i => Console.WriteLine(i));
            Console.WriteLine(new string('-', 50));

            iller.Remove("Ankara");
            SEHİRLER.ForEach(a => Console.WriteLine(a));



            
            Console.ReadKey();






        }

        //private static void Degistir(ref int x, ref int y)
        //{
        //    int gecici = x;
        //    x = y;
        //    y = gecici;
        //    Console.WriteLine("{0},{1}", x, y);

        //}

        //private static double SatısYap(double v, double v2)  // Her şey aynı parametreler farklı old. için aşırı yükleme denir
        //{
        //    return (v*(1.0-v2)) * 1.9;
        //}

        //private static double SatısYap(double v)       // private -> Sadece program classı içinde çalışabilir
        //{
        //    return v * 1.9;
        //}
        
        
        
        //Metot Oluşturma    
        public static int Karsilastir(int A, int B)   // Parametre yok -> Void
            {
                return A>B ? A:B; // if else mantığı a bden büyükse a değilse b
            }


        //static double KareAl(double A)
        //    {
        //        double kare = A = A * A;
        //        return kare;
        //    }



        //private static double SeriToplama(params double[] seri)
        //{
        //    double toplam = 0;
        //    foreach (double s in seri)
        //        toplam += s;
        //    return toplam;
        //}
    }
}