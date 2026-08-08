namespace Algoritma_Ve_Veri_Yapıları_Ders2
{
    public class Personel
    {
        public Personel(string adi, string soyadi, decimal maas)
        {
            Adi = adi;
            Soyadi = soyadi;
            Maas = maas;
        }

        public int SicilNo { get; set; }
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public decimal Maas { get; set; }

        public override string ToString()
        {
            return $"{Adi} {Soyadi} - {Maas}";
        }

    }
}
