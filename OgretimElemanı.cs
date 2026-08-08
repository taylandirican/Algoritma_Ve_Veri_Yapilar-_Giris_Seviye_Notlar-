using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritma_Ve_Veri_Yapıları_Ders2
{
    public class OgretimElemanı
    {
        //Property
        public int SicilNo { get; set; }
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public bool Cinsiyet { get; set; }




        //Default Constructor
        public OgretimElemanı()
        {

        }

        
        
        public OgretimElemanı(int sicilNo, string adi, string soyadi, bool cinsiyet)
        {
            SicilNo = sicilNo;
            Adi = adi;
            Soyadi = soyadi;
            Cinsiyet = cinsiyet;
        }
        
        public override string ToString()
        {
            return $"Sicil No: {SicilNo, -5}, " +
                $"Adı: {Adi,-10}, " +
                $"Soyadı: {Soyadi,-10}, " +
                $"Cinsiyet: {(Cinsiyet ? "Erkek" : "Kadın"),-10}";
        }
    }

}
