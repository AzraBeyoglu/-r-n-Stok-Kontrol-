using System;
using System.Collections.Generic;

namespace UrunStokKontrol
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ürün-stok sözlüğü oluştur
            Dictionary<string, int> urunler = new Dictionary<string, int>()
            {
                { "Kalem", 20 },
                { "Defter", 0 },
                { "Silgi", 50 },
                { "Kitap", 8 }
            };

            // Kullanıcıdan ürün adı al
            Console.Write("Ürün adı girin: ");
            string urunAdi = Console.ReadLine();

            // Ürün var mı kontrol et
            if (urunler.ContainsKey(urunAdi))
            {
                Console.WriteLine($"Stok miktarı: {urunler[urunAdi]}");
            }
            else
            {
                Console.WriteLine("Ürün yok.");
            }

            // Stokta 0 olan ürün var mı kontrol et
            if (urunler.ContainsValue(0))
            {
                Console.WriteLine("Stokta tükenmiş ürün var.");
            }
            else
            {
                Console.WriteLine("Tüm ürünler stokta mevcut.");
            }

            // Toplam ürün sayısı
            Console.WriteLine("Toplam ürün sayısı: " + urunler.Count);

            Console.ReadLine();
        }
    }
}