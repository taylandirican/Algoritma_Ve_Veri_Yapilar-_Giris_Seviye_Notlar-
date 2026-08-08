using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Algoritma_Ve_Veri_Yapıları_Ders2
{

    public struct Nokta
    {
        public int X { get; set; }
        public int Y { get; set; }

        public override string ToString()
        {
            return $"{X},{Y}";
        }

        //Default ctor
        public Nokta(int x, int y)
        {
            X = x;
            Y = y;
        }


        // Yapıya yeni üye -> Metot
        public void SetOrigin()               //methodun return komıudu yoksa void atamamız gerekir
        {
            X = 0;
            this.Y = 0;
        }



        public void Degistir()
        {
            var geçici = X;
            X = Y;
            Y = geçici;
        }

    }

    public interface ISehirler
    {
        void Tanıt();
        void NüfusBilgisi();
    }   // method tanımı yapılmaz, gövde konulmaz
    public class Sehirler: ISehirler, IComparable<Sehirler>
    {
        public int PlakaNo { get; set; }
        public string SehirAdi { get; set; }

        public int CompareTo(Sehirler other)
        {
            if (this.PlakaNo<other.PlakaNo)
            {
                return -1;
            }
            else if (this.PlakaNo==other.PlakaNo)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public void NüfusBilgisi()
        {
            throw new NotImplementedException();
        }

        public void Tanıt()
        {
            throw new NotImplementedException();
        }

        override public string ToString()       // override -> base classın metodunu ezmek için kullanılır
        {
            return $"{PlakaNo} - {SehirAdi}";
        }    

        

    }

    internal partial class Program
    {
        static void Main(string[] args)
        {
            // Yerleşik Veri Türleri (Build-in)
            //object-> int, double, char, string, bool...
            // sınırları ve kapsadıkları alan vardır

            // Kullanıcı Taraflı Veri Türleri(User Defained)
            //struct(value)      //class(ref)

            //                                                                                  11111111=> -128
            //Veri Türlerinin Alt Ve Üst Limitleri                                      byte => ________
            ////8-bit İnteger(signed)                                                           01111111=>  127        
            //Console.WriteLine(nameof(SByte));
            //Console.WriteLine($"Alt limit       :{SByte.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{SByte.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(SByte),20}");
            //Console.ReadKey();






            ////Unsigned 8-bit integer
            //Console.WriteLine(nameof(Byte));
            //Console.WriteLine($"Alt limit       :{Byte.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{Byte.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(Byte),20}");
            //Console.ReadKey();





            ////signed 16-bit integer
            //Console.WriteLine(nameof(Int16));
            //Console.WriteLine($"Alt limit       :{Int16.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{Int16.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(Int16),20}");
            //Console.ReadKey();




            ////Unsigned 16-bit integer
            //Console.WriteLine(nameof(UInt16));
            //Console.WriteLine($"Alt limit       :{UInt16.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{UInt16.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(UInt16),20}");
            //Console.ReadKey();






            ////signed 32-bit integer
            //Console.WriteLine(nameof(Int32));
            //Console.WriteLine($"Alt limit       :{Int32.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{Int32.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(Int32),20}");
            //Console.ReadKey();




            ////Double ...(8Byte)
            //Console.WriteLine(nameof(Double));
            //Console.WriteLine($"Alt limit       :{Double.MinValue,20}");
            //Console.WriteLine($"Üst limit       :{Double.MaxValue,20}");
            //Console.WriteLine($"Boyut           :{sizeof(Double),20}");
            //Console.ReadKey();




            //struct - Kullanma




            //var ogrenciListe = new List<Ogrenci>()  //collection generic gerekli
            //{
            //    new Ogrenci("Taylan","Dirican" , 11, true),
            //    new Ogrenci("Doğu","Dirican",12,true),
            //    new Ogrenci("B","A",5,false)
            //};



            //foreach (Ogrenci o in ogrenciListe)
            //{
            //    Console.WriteLine(o);
            //}


            //ogrenciListe.ForEach(o=> Console.WriteLine(o));





            //struct -> değer tipli

            //Nokta n1 = new Nokta(5,5);
            //Console.WriteLine(n1);    // değer atanmazsa int özelliğe 0 atanır

            //var n2 = new Nokta(6, 5);
            //Console.WriteLine(n2);
            //n2.Degistir();
            //Console.WriteLine(n2);

            //var n3 = n2;
            //Console.WriteLine(n3);
            //n3.X = -1 * n3.X;          //Değer tipli olarak çalıştığı için birine yapılan değişim diğerini etkilemez farklı adreslerde bulunrlar
            //Console.WriteLine(n3);






            /*            OgretimElemanı ogrGor = new OgretimElemanı(100, "Taylan","Dirican", true); */   // class -> referans tiplidir
                                                                                                          //{
                                                                                                          //    SicilNo= 0,
                                                                                                          //    Adi= "Taylan",
                                                                                                          //    Soyadi= "Dirican",
                                                                                                          //    Cinsiyet= true
                                                                                                          //};


            //ogrGor.SicilNo = 12345;
            //ogrGor.Adi = "Taylan";
            //ogrGor.Soyadi = "Dirican";
            //ogrGor.Cinsiyet = true;





            //Console.WriteLine(ogrGor);










            //var list1 = 
            //    new List<OgretimElemanı>() 
            //    {
            //        new OgretimElemanı(100, "Taylan", "Dirican", true),
            //        new OgretimElemanı(101, "Doğu", "Dirican", true),
            //        new OgretimElemanı(102, "Satı", "Dirican", false),
            //        new OgretimElemanı(103, "Eray", "Dirican", true),
            //        new OgretimElemanı(104, "B", "Dirican", false),
            //        new OgretimElemanı(105, "Tony", "Stark", true),


            //    };
            //Console.WriteLine("liste1");
            //list1.ForEach(ogr => Console.WriteLine(ogr));  // var->OgretimElemanı


            //Console.WriteLine();

            //var list2 = list1;              //liste 2ye yapılan değişkiklik liste 1de de görülmesi classların referans tipli olmasından kaynaklanır bellekte aynı adreste bulunurlar

            //Console.WriteLine("liste2");
            //list2.ForEach(ogr => Console.WriteLine(ogr));
            //Console.ReadKey();

            //list2.Add(new OgretimElemanı(106, "Ragnar", "Lobthrock", true));
            //Console.WriteLine("liste2 ye ekleme yapıldı");
            //Console.WriteLine("Liste1");
            //list1.ForEach(ogr => Console.WriteLine(ogr));
            //Console.WriteLine();

















            //Veri Yapıları

            /* Collection -> List, Queue, Stack, Dictionary, HashSet, SortedList, SortedDictionary, SortedSet // Yapılandırılmış veri türüdür
             * 
             * Array -> Tek boyutlu, Çok boyutlu, Jagged
             * 
             * LinkedList -> Tek yönlü, Çift yönlü
             * 
             * Tree -> Binary Tree, AVL Tree, B-Tree
             * 
             * Graph -> Directed Graph, Undirected Graph
             * 
             * Hash Table -> HashMap, HashSet
             * 
             * Heap -> Min Heap, Max Heap
             * 
             * Trie -> Prefix Tree
             * 
             * Bloom Filter
             * 
             * Skip List
             * 
             * Disjoint Set (Union-Find)
             * 
             * Segment Tree
             * 
             * Fenwick Tree (Binary Indexed Tree)  
             */





            //Koleksiyonlar -> Doğrusal Koleksiyonlar   /    Doğrusal Olmayan Koleksiyonlar







            //Array = Dizi


            //int[] sayılar = new int[] {5,3,2,4,7,12,35,78,97,34,23,76,87,98,45,37,95,26};   // Dizi

            //var numbers = Array.CreateInstance(typeof(int), 18);   // Array tanımı
            //var numberto = new ArrayList(sayılar);     // ArrayList ile dizi tanımı
            ////for (int i = 0; i < numbers.Length; i++)
            ////{
            ////    numbers.SetValue(sayılar[i], i);
            ////}
            //sayılar.CopyTo(numbers, 0);


            //Array.Sort(sayılar);
            //Array.Sort(numbers);
            //Array.Clear(sayılar, 2, 2);
            //numberto.Sort();         //Sort metodu sıralamak için kullanılır ve sadece arraylistlerde kullanılır
            //Console.WriteLine(Array.IndexOf(sayılar, 2));


            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine("sayılar[{0}] = {1}  -  numbers[{0}] = {2}  -  numberto[{0}] = {3}",
            //        i,
            //        sayılar[i],
            //        numbers.GetValue(i),
            //        numberto[i]);
            //}


















            //Hashtable -> Anahtar-Değer çiftleri ile veri saklamak için kullanılır. Anahtarlar benzersiz olmalıdır ve değerler herhangi bir türde olabilir. Hashtable, verileri hızlı bir şekilde aramak, eklemek ve silmek için kullanılır.
            //Non generic -> object tipinde veri saklar. Anahtar ve değerler object tipinde olduğundan, boxing ve unboxing işlemleri yapılır. Bu nedenle performans açısından dezavantajlıdır.
            //İndexleme yok, key-value pair yapısı var, key unique olmalı, value unique olmak zorunda değil, key null olamaz, value null olabilir, thread safe değil, performans olarak generic koleksiyonlara göre daha yavaş.
            //key-value -> ICollection(İnterface) kullanılır.
            //Contein Key, Contein Value


            //var şehirler = new Hashtable(4);


            //şehirler.Add(34, "İstanbul");

            //şehirler.Add(6, "Ankara");

            //şehirler.Add(55, "Samsun");





            //foreach (DictionaryEntry item in şehirler)//Dictioary Entry
            //{
            //    Console.WriteLine($"Key: {item.Key,-5}, " +
            //        $"Value: {item.Value,-5}");

            //}

            //var anahtarlar = şehirler.Keys;
            //Console.WriteLine("Keys");
            //foreach (var item in anahtarlar)
            //{
            //    Console.WriteLine(item);
            //}



            //Console.WriteLine("Değerler");
            //ICollection değerler = şehirler.Values;

            //foreach (var item in değerler)
            //{
            //    Console.WriteLine(item);

            //}



            //Console.WriteLine("Elemana erişme");
            //Console.WriteLine(şehirler[6]);



            //Console.WriteLine("Eleman Silme");
            //şehirler.Remove(55);










            ////Hashtable uygulaması
            //Console.WriteLine("Başlık giriniz");
            //string başlık = Console.ReadLine();
            //başlık = başlık.ToLower();


            //var karakterdüzelt = new Hashtable()
            //{
            //    {"ç","c" },
            //    {"ğ","g" },
            //    {"ı","i" },
            //    {"ö","o" },
            //    {"ş","s" },
            //    {"ü","u" },
            //    {" ","-" },
            //    {"?","-" },
            //    {"\'","-" }
            //};

            //foreach (DictionaryEntry item in karakterdüzelt)
            //{
            //    başlık = başlık.Replace(item.Key.ToString(), item.Value.ToString());
            //}


            //Console.WriteLine(başlık);











            //SortedList -> Anahtar-Değer çiftleri ile veri saklamak için kullanılır. Anahtarlar benzersiz olmalıdır ve değerler herhangi bir türde olabilir. SortedList, verileri anahtar sırasına göre sıralar ve hızlı bir şekilde aramak, eklemek
            //SortedList -> Non generic(object)
            //Key-value pair
            //Key sıralama yapılır. Ekleme yapıldığında key sıralama yapılır.
            //Sıralı organize edilir
            //Hem Key hem index ile erişim sağlanır
            //İndexofKey, IndexOfValue, GetKey, GetByIndex, ContainsKey, ContainsValue, RemoveAt, Remove gibi metotlar vardır.
            //DictionaryEntry ile foreach ile dolaşılabilir.
            //Icomparer ile key sıralama yapılır. Keyler IComparable implement etmelidir. Keyler null olamaz. Value null olabilir. Thread safe değil. Performans olarak generic koleksiyonlara göre daha yavaş.





            //var list = new SortedList()  // Verileri sıraladığı için hashtabledan ayrılır
            //{
            //    {3,"Üç"},
            //    {1, "Bir" },
            //    {2,"İki" },
            //    {8,"Sekiz" },
            //    {5,"Beş" },
            //    {4,"Dört" }
            //};



            //list.Add(6,"Altı");


            //foreach (DictionaryEntry item in list)
            //{
            //    Console.WriteLine($"{ item.Key} - {item.Value}");
            //}



            //Console.WriteLine("Listedeki eleman sayısı: {0}" , list.Count);
            //Console.WriteLine("Listenin kapasitesi: {0}" , list.Capacity);
            //list.TrimToSize();  // Kapasiteyi eleman sayısına göre ayarlar
            //Console.WriteLine("Listenin kapasitesi: {0}", list.Capacity);







            //Console.WriteLine(list[5]);


            //Console.WriteLine(list.GetByIndex(0)); // GetByIndex metodu ile index numarasına göre değer alınabilir. Keye göre değil.



            //Console.WriteLine(list.GetKey(0)); // GetKey metodu ile index numarasına göre anahtar alınabilir. Value değil.



            //Console.WriteLine(list.GetByIndex(list.Count-1));   // Son elemanın değerini almak için Count-1 indexi kullanılır. Count son elemanın indexini vermez. Count eleman sayısını verir. Son elemanın indexi Count-1 olur.



            //var anahtarlar =list.Keys;

            //Console.WriteLine("\nAnahtarlar:");
            //foreach (var item in anahtarlar)
            //{
            //    Console.WriteLine(item);
            //}


            //var değerler = list.Values;
            //Console.WriteLine("\nDeğerler:");
            //foreach (var item in değerler)
            //{
            //    Console.WriteLine(item);
            //}





            //if (list.ContainsKey(1))
            //{
            //    list[1] = "One";

            //}


            //foreach (DictionaryEntry item in list)
            //{
            //    Console.WriteLine($"{item.Key} - {item.Value}");
            //}




            //list.Remove(6);
            //list.RemoveAt(5);

            //foreach (DictionaryEntry item in list)
            //{
            //    Console.WriteLine($"{item.Key} - {item.Value}");
            //}







            //SortedList uygulaması
            //var kitapİçeriği = new SortedList();

            //kitapİçeriği.Add(1, "Giriş"); 
            //kitapİçeriği.Add(20, "Software");
            //kitapİçeriği.Add(60, "Electronics");
            //kitapİçeriği.Add(100, "Artificial İntelligence");
            //kitapİçeriği.Add(150, "Robotics");
            //kitapİçeriği.Add(200, "NanoTech");
            //kitapİçeriği.Add(400, "QuantumTech");
            //kitapİçeriği.Add(600, "DefenceTech");




            //Console.WriteLine("İçindekiler:");
            //Console.WriteLine(new string('-',40));
            //Console.WriteLine($"{"Konular",-30} {"Sayfalar",10}");


            //foreach (DictionaryEntry item in kitapİçeriği)
            //{
            //    Console.WriteLine($"{item.Value,-30}{item.Key,10}");
            //}






            //List<T> -> Generic Collection
            //Generic Collection -> Tip güvenliği sağlar. Boxing ve unboxing işlemleri yapılmaz. Performans açısından avantajlıdır.
            //Generic Collectionlar, System.Collections.Generic namespace'inde bulunur. List<T>, Dictionary<TKey, TValue>, HashSet<T>, Queue<T>, Stack<T> gibi koleksiyonlar vardır.
            //Add, AddRange, Clear, Contains, CopyTo, Exists, Find, FindAll, ForEach, GetRange, IndexOf, Insert, Remove, RemoveAll, RemoveAt, Reverse, Sort gibi metotlar vardır.
            //İnterface(Ara yüz) -> İçerisinde method veya property imzası olan yapılardır. Interface'ler, class veya struct tarafından implement edilir. Interface'ler, çoklu kalıtım sağlar. Interface'ler, polymorphism sağlar. Interface'ler, dependency injection sağlar.
            //İnterface(Ara yüz) -> Kontratları devralır.(Kalıtım)
            //class inheritance -> classlar birden fazla classdan kalıtım alamaz. Sadece bir classdan kalıtım alabilir.
            //Interface'ler birden fazla interface'den kalıtım alabilir.

            //var list = new List<int>();




            //var sayılar = new List<int> { 53, 40, 25, 10, 5, 89, 56 };

            //sayılar.Sort();
            //sayılar.ForEach(s => Console.WriteLine(s));



            //var Sehirler = new List<Sehirler>
            //{
            //    new Sehirler { PlakaNo = 34, SehirAdi = "İstanbul" },
            //    new Sehirler { PlakaNo = 6, SehirAdi = "Ankara" },
            //    new Sehirler { PlakaNo = 35, SehirAdi = "İzmir" },
            //    new Sehirler { PlakaNo = 16, SehirAdi = "Bursa" },
            //    new Sehirler { PlakaNo = 42, SehirAdi = "Konya" }
            //};

            //Sehirler.Add(new Sehirler { PlakaNo = 1, SehirAdi = "Adana" });

            //Sehirler.Sort();
            //Sehirler.ForEach(s => Console.WriteLine(s));




















            //Stack<T> -> Generic Collection
            //Stack<T> -> LIFO(Last In First Out) yapısına sahiptir. Yani son eklenen eleman ilk çıkar. Stack<T>, System.Collections.Generic namespace'inde bulunur. Push, Pop, Peek, Clear, Contains, ToArray gibi metotlar vardır.
            //Stack kullanım alanları -> Yığın yapısı gerektiren durumlarda kullanılır. Örneğin, fonksiyon çağrıları, undo-redo işlemleri, parantez eşleştirme gibi durumlarda kullanılır. Stack<T>, thread-safe değildir. Thread-safe bir yığın için ConcurrentStack<T> kullanılabilir.


            //Console.WriteLine("Bir sayı giriniz: ");
            //int sayi = Convert.ToInt32(Console.ReadLine());

            //var sayıYığını = new Stack<int>();

            //while (sayi > 0)
            //{
            //  sayıYığını.Push(sayi % 10);
            //    sayi = sayi / 10;
            //}

            //int i = 0;
            //int n = sayıYığını.Count - 1;
            //foreach (var s in sayıYığını)
            //{
            //    Console.WriteLine($"\t{s} * " +
            //        $"\t{Math.Pow(10,n-i)} = " +
            //        $"\t{s*Math.Pow(10,n-i)}");
            //    i++;
            //}

















            //Queue<T> -> Generic Collection
            //Queue<T> -> FIFO(First In First Out) yapısına sahiptir. Yani ilk eklenen eleman ilk çıkar. Queue<T>, System.Collections.Generic namespace'inde bulunur. Enqueue, Dequeue, Peek, Clear, Contains, ToArray gibi metotlar vardır.
            //Queue kullanım alanları -> Kuyruk yapısı gerektiren durumlarda kullanılır. Örneğin, yazıcı kuyruğu, müşteri hizmetleri kuyruğu, işlem sırası gibi durumlarda kullanılır. Queue<T>, thread-safe değildir. Thread-safe bir kuyruk için ConcurrentQueue<T> kullanılabilir.








            //var sesliharfler = new List<char>() 
            //{ 
            //    'a', 'e', 'i', 'o', 'u' 

            //};

            //var kuyruk = new Queue<char>();

            //foreach (var t in sesliharfler)
            //{
            //    Console.WriteLine($"{t,-5} kuyruğa eklensin mi? e/h");
            //    string cevap = Console.ReadLine();
            //    if (cevap.ToLower() == "e")
            //    {
            //        kuyruk.Enqueue(t);
            //        Console.WriteLine($"\n{t,-5} kuyruğa eklendi");
            //        Console.WriteLine($"kuyruktaki eleman sayısı : {kuyruk.Count}");
            //        Console.WriteLine();

            //    }
            //}


            //Console.WriteLine();

            //Console.WriteLine("Kuyruktan elemanların kaldırılması için Esc tuşuna basın");
            //var secim = Console.ReadKey();

            //if (secim.Key == ConsoleKey.Escape)
            //{
            //    while(kuyruk.Count > 0)
            //    {
            //        Console.WriteLine();
            //        Console.WriteLine($"{kuyruk.Peek(),-5} kuyruktan çıkartılıyor");
            //        Console.WriteLine($"{kuyruk.Dequeue(),-5} kuyruktan çıkartıldı");
            //        Console.WriteLine($"Kuyruktaki eleman sayısı : {kuyruk.Count}");
            //    }
            //    Console.WriteLine("\n Kuyruktan çıkarma işlemi tamamlandı");



            //}
            //Console.WriteLine("Program bitti.");









            //LinkedList<T> -> Generic Collection

            //LinkedList<T> -> Çift yönlü bağlı liste yapısına sahiptir. Yani her eleman bir önceki ve bir sonraki elemanı gösterir. LinkedList<T>, System.Collections.Generic namespace'inde bulunur.
            //AddFirst, AddLast, AddBefore, AddAfter, Remove, RemoveFirst, RemoveLast, Find, FindLast gibi metotlar vardır.

            //Doğrusal veri yapısıdır. Bellekte ardışık olarak yer almaz. Eleman ekleme ve çıkarma işlemleri hızlıdır. Elemanlara erişim yavaştır.

            //LinkedList<T>, thread-safe değildir. Thread-safe bir bağlı liste için ConcurrentLinkedList<T> kullanılabilir.

            //Düğüm (Node) yapısı -> LinkedListNode<T> sınıfı ile temsil edilir. Her düğüm bir önceki ve bir sonraki düğümü gösterir. Düğümün değeri Value özelliği ile alınır.
            //Düğümün bir önceki düğümü Previous özelliği ile alınır. Düğümün bir sonraki düğümü Next özelliği ile alınır.


            //var sehirler = new LinkedList<string>();
            //sehirler.AddFirst("Ankara");
            //sehirler.AddFirst("İstanbul");   //İstanbul -> Ankara -> null
            //sehirler.AddLast("İzmir");      //İstanbul -> Ankara -> İzmir -> null
            //sehirler.AddAfter(sehirler.Find("Ankara"), "Bursa"); //İstanbul -> Ankara -> Bursa -> İzmir -> null
            //sehirler.AddBefore(sehirler.First.Next.Next,"Eskişehir"); //İstanbul -> Ankara -> Eskişehir -> Bursa -> İzmir -> null
            //sehirler.AddBefore(sehirler.Last.Previous,"Antalya"); //İstanbul -> Ankara -> Eskişehir -> Antalya -> Bursa -> İzmir -> null





            //foreach (string s in sehirler)
            //{
            //    Console.WriteLine(s);
            //}

            //Console.WriteLine("Gidiş");

            //Console.WriteLine(new string('-', 20));
            //var eleman = sehirler.First;
            //while (eleman!=null)
            //{
            //    Console.WriteLine(eleman.Value);
            //    eleman = eleman.Next;
            //}


            //Console.WriteLine();

            //Console.WriteLine("Dönüş");
            //Console.WriteLine(new string('-', 20));
            //eleman = sehirler.Last;
            //while (eleman != null)
            //{
            //    Console.WriteLine(eleman.Value);
            //    eleman = eleman.Previous;
            //}







            //Dictionary<TKey, TValue> -> Generic Collection
            //Dictionary<TKey, TValue> -> Anahtar-Değer çiftleri ile veri saklamak için kullanılır. Anahtarlar benzersiz olmalıdır ve değerler herhangi bir türde olabilir.
            //Dictionary<TKey, TValue>, System.Collections.Generic namespace'inde bulunur.
            //TKey, anahtarın türünü belirtir. TValue, değerin türünü belirtir.
            //Performans açısından avantajlıdır. Anahtarlar hash tablosu kullanılarak saklanır. Bu nedenle arama, ekleme ve silme işlemleri hızlıdır.

            //var telefonkodları = new Dictionary<int, string>()
            //{
            //    {33, "Fransa"},
            //    {39, "İtalya"},
            //    {49, "Almanya"},
            //    {7, "Rus"},
            //    {81, "Japonya"}
            //};
            //telefonkodları.Add(90, "Türkiye");
            //telefonkodları.Add(1, "ABD");
            //telefonkodları.Add(44, "İngiltere");


            //telefonkodları[7] = "Rusya";



            //if (!telefonkodları.ContainsKey(8))
            //    Console.WriteLine("\aÇinin kod bilgisi tanımlı değil!");     //\a -> uyarı sesi verir
            //    telefonkodları.Add(8, "Çin");




            //if (!telefonkodları.ContainsValue("İsviçre"))
            //{
            //    Console.WriteLine("\aİsviçre'nin kod bilgisi tanımlı değil!");
            //    telefonkodları.Add(41, "İsviçre");
            //}






            //telefonkodları.Remove(1);


            //Console.ReadKey();

            //foreach (var item in telefonkodları)
            //{
            //    Console.WriteLine(
            //        item);
            //}










            //var personelListesi = new Dictionary<int, Personel>()
            //{
            //    { 110, new Personel("Ali", "Can", 5000) },
            //    { 120, new Personel("Ayşe", "Kaya", 6000) },
            //};

            //personelListesi.Add(100, new Personel("Doğu", "Dirican", 1000000));
            //foreach (var p in personelListesi)
            //{
            //    Console.WriteLine(p);
            //}

























            //SortedDictionary<TKey, TValue> -> Generic Collection
            //SortedDictionary<TKey, TValue> -> Anahtar-Değer çiftleri ile veri saklamak için kullanılır. Anahtarlar benzersiz olmalıdır ve değerler herhangi bir türde olabilir.
            //SortedDictionary<TKey, TValue>, System.Collections.Generic namespace'inde bulunur.
            //Performans açısından avantajlıdır. Anahtarlar sıralı olarak saklanır. Bu nedenle arama, ekleme ve silme işlemleri hızlıdır.
            //Sıralama işlemi Tkey türüne göre yapılır. TKey türü IComparable arayüzünü uygulamalıdır. Sıralama işlemi, TKey türünün CompareTo metoduna göre yapılır.






            //var kitapİndex = new SortedDictionary<string, List<int>>()
            //{
            //    {"HTML", new List<int>(){8,10,12} },
            //    {"CSS", new List<int>(){70,80,90} },
            //    {"jQuery", new List<int>(){3,5,15}},
            //    {"SQL", new List<int>(){70,80} }
            //};


            //kitapİndex.Add("FTP", new List<int>() {3,5,7});
            //kitapİndex.Add("ASP.NET", new List<int>() {50,60});
            //foreach (var kavram in kitapİndex)
            //{
            //    Console.WriteLine(kavram.Key);
            //    kavram.Value.ForEach(s => Console.WriteLine("\t > "+s));
            //}





































            //SortedSet<T> -> Generic Collection
            //SortedSet<T> -> Benzersiz elemanlardan oluşan bir küme yapısıdır. Elemanlar sıralı olarak saklanır. SortedSet<T>, System.Collections.Generic namespace'inde bulunur.
            //SortedSet<T>, ISet<T> arayüzünü uygular. ISet<T> arayüzü, küme işlemleri için gerekli metotları sağlar. Union, Intersect, Except, SymmetricExcept gibi metotlar vardır.
            //Thread-safe değildir. Thread-safe bir küme için ConcurrentBag<T> kullanılabilir.
            //RemoveWhere() ->predicate -> koşul ifadesi yazılabilir
            //Dinamiktir
            //Kümelerdeki kesişim, birleşim, ayrışım, Altküme gibi tüm küme işlemlerini gerçekleştirebilir



            //var list = new SortedSet<string>();



            //if (list.Add("Taylan"))    //bool return yapar
            //    Console.WriteLine("Taylan devler listesine eklendi");
            //else
            //{
            //    Console.WriteLine("Tekrar deneyiniz");
            //}

            //Console.WriteLine("{0}", 
            //    list.Add("Doğu") == true ?
            //    "Doğu eklendi" : "Tekrar deneyiniz");

            //if (list.Add("Taylan"))    //bool return yapar
            //    Console.WriteLine("Taylan devler listesine eklendi");
            //else
            //{
            //    Console.WriteLine("Tekrar deneyiniz");
            //}

            //list.Add("Beyza");
            //list.Add("Neslihan");
            //list.Add("Fatih");
            //list.Add("Deniz");
            //Console.WriteLine("\nİsimler Listesi\n");
            //foreach (var i in list)
            //{
            //    Console.WriteLine(i);
            //}


            //list.Remove("Fatih");
            //list.RemoveWhere(item => item.StartsWith("D"));
            //list.RemoveWhere(item => item.Contains("h"));



            //Console.WriteLine("\nİsimler Listesi\n");
            //foreach (var i in list)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("Eleman sayısı      : {0}",list.Count());






            //var sayılar = new List<int>();
            //var r = new Random();

            //Console.WriteLine();

            //for (int i = 0; i < 100; i++)
            //{
            //    sayılar.Add(r.Next(0, 10));
            //    Console.Write($"{sayılar[i],-3}");
            //}

            //Console.WriteLine();


            //var benzersizSayılar = 
            //    new SortedSet<int>(sayılar);

            //Console.WriteLine();

            //Console.WriteLine("\nBenzersiz sayı listesi\n");

            //foreach (int sayı in benzersizSayılar)
            //{
            //    Console.WriteLine($"{sayı,-3}");
            //}



            //Console.WriteLine("Benzersiz {0} sayı var", benzersizSayılar.Count());





            //Sortedset Küme İşlemleri
            //var T = new SortedSet<int>(RastgeleSayıÜret(10));
            //var B = new SortedSet<int>(RastgeleSayıÜret(10));
            //var T = new SortedSet<int>() { 1, 2, 3, 4 };
            //var B = new SortedSet<int>() { 1, 2, 5, 6 };

            //#region yazdırma
            //Console.WriteLine("T kümesi");
            //foreach (int item in T)
            //{
            //    Console.Write($"{item,-5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine("B kümesi");
            //foreach (int item in B)
            //{
            //    Console.Write($"{item,-5}");
            //}
            //#endregion

            Console.WriteLine();
            //Union

            //T.UnionWith(B); // T kümesine B kümesindeki elemanları ekler ve T kümesini günceller. T kümesi artık {1, 2, 3, 4, 5, 6} olur.

            //Console.WriteLine("T kümesi birleşim işlemi sonrası");
            //foreach (var item in T)
            //{
            //    Console.Write($"{item,-5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine("T ve B kümelerinin birleşiminin eleman sayısı:{0}", T.Count());


            //İntersect
            //T.IntersectWith(B);
            //Console.WriteLine(" T kümesi kesişim işlemi sonrası");
            //foreach (var item in T)
            //{
            //    Console.Write($"{item,-5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine($"T ve B kümelerinin kesişim eleman sayısı: {T.Count()}");


            //Except
            //T.ExceptWith(B);
            //Console.WriteLine("Sadece T");
            //foreach (var b in T)
            //{
            //    Console.Write($"{b,-5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine("Sadece T olan eleman sayısı: {0}", T.Count());

            //SymetricExcept
            //T.SymmetricExceptWith(B);
            //foreach (var item in T)
            //{
            //    Console.Write($"{item,-5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine("Kesişim kümesinden olmayan elemanlar: {0}", T.Count);





            //IsSubsetOf
            //T.IsSubsetOf(B);     //bool
















            //HashSet<T>
            //elemanlar benzersiz
            //Sıralama yok
            //Generic ifade
            //Küme işlemlerine izin verir 



            var sesliHarf = new HashSet<char>()
            {
                'e','ı','i','o','ö','u','ü','ğ'
            };


            sesliHarf.Add('a');
            //Console.WriteLine();
            //foreach (var item in sesliHarf)
            //{
            //    Console.Write($"{item,5}");
            //}
            //Console.WriteLine();
            //Console.WriteLine("Eleman sayısı: {0}", sesliHarf.Count());
            //sesliHarf.Remove('ğ');
            //Console.WriteLine("ğ kaldırıldı");
            //Console.WriteLine("Eleman sayısı: {0}", sesliHarf.Count());





            //KoleksiyonYazdır(sesliHarf);

            //sesliHarf.Remove('ğ');
            //KoleksiyonYazdır(sesliHarf);




            //var alfabe = new List<char>();
            //for (int i = 97; i < 123; i++)
            //{
            //    alfabe.Add((char)i);
            //}
            ////alfabe.ForEach(k => Console.Write($"{k,-2}"));
            //KoleksiyonYazdır(alfabe);






            ////Türkçe Sesli Harf
            //sesliHarf.ExceptWith(alfabe);
            //KoleksiyonYazdır(sesliHarf);



            ////Türkçe Alfabe
            //sesliHarf.UnionWith(alfabe);
            //KoleksiyonYazdır(sesliHarf);


            //Console.WriteLine();
            //Console.ReadKey();












             



        }


        static List<int> RastgeleSayıÜret(int n)
        {
            var list = new List<int>();
            var r = new Random();
            for (int i = 0; i < n; i++)
            {
                list.Add(r.Next(0, 1000));
            }
            return list;
        }

        static void KoleksiyonYazdır(IEnumerable koleksiyon)
        {
            int i = 0;
            Console.WriteLine();
            foreach (var k in koleksiyon)
            {
                Console.Write($"{k,5}");
                i++;
            }
            Console.WriteLine();
            Console.WriteLine("Eleman sayısı : {0}", i);
        }

        private static void KuyrukÖrnek()
        {
            var karakterKuyruğu = new Queue<char>();


            karakterKuyruğu.Enqueue('B');
            karakterKuyruğu.Enqueue('T');
            Console.WriteLine($"Eleman sayısı: {karakterKuyruğu.Count}");
            var dizikuyruk = karakterKuyruğu.ToArray();


            Console.WriteLine($"{karakterKuyruğu.Dequeue()} kuyruktan çıkarıldı");
            Console.WriteLine($"Eleman sayısı: {karakterKuyruğu.Count}");
            Console.WriteLine($"Kuyruğun başındaki eleman: {karakterKuyruğu.Peek()}");
        }

        private static void Karakteryığınıörnek()
        {
            var karakterYığını = new Stack<char>();


            for (int i = 65; i <= 90; i++)
            {
                karakterYığını.Push((char)i);
                Console.WriteLine($"{karakterYığını.Peek()} yığına eklendi.");
                Console.WriteLine($"Yığındaki eleman sayısı : {karakterYığını.Count}");

            }

            var dizi = karakterYığını.ToArray();   // ToArray metodu ile yığındaki elemanlar diziye aktarılır. Yığındaki elemanlar dizide ters sırada olur. Yani son eklenen eleman dizinin ilk elemanı olur.
            Console.WriteLine("Yığından çıkartma işlemi için bir tuşa basınız");
            Console.ReadKey();

            while (karakterYığını.Count > 0)
            {
                Console.WriteLine($"{karakterYığını.Pop()}, yığından çıkarıldı.");
                Console.WriteLine($"Yığındaki eleman sayısı : {karakterYığını.Count}");
            }
        }

        private static void YığınÖrneği()
        {
            var karakterYığını = new Stack<char>();

            karakterYığını.Push('T');
            Console.WriteLine(karakterYığını.Peek());
            karakterYığını.Push('B');
            Console.WriteLine(karakterYığını.Peek());
            karakterYığını.Push('D');
            Console.WriteLine(karakterYığını.Peek());


            Console.WriteLine(karakterYığını.Pop() + " yığından çıkartıldı");
            Console.WriteLine(karakterYığını.Pop() + " yığından çıkartıldı");
            Console.WriteLine(karakterYığını.Pop() + " yığından çıkartıldı");
        }
    }
}
