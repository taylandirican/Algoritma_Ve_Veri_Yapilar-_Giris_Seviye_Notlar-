namespace Algoritma_Ve_Veri_Yapıları_Ders2
{
    internal partial class Program
    {
        public struct Ogrenci
        {
            public Ogrenci(string adi, string soyadi, int no, bool cinsiyet)
            {
                this.adi = adi;
                this.soyadi = soyadi;
                this.no = no;
                this.cinsiyet = cinsiyet;
            }

            public string adi { get; set; }
            public string soyadi{ get; set; }
            public int no { get; set; }
            public bool cinsiyet { get; set; }
        }
        
    }
}
