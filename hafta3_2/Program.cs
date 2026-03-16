using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        List<string> urunler = new List<string>()
        {
            "Mouse",
            "Klavye",
            "Monitör",
            "Kulaklık",
            "Webcam"
        };

        
        Console.Write("Aramak istediğiniz ürün adını girin: ");
        string arananUrun = Console.ReadLine();

        
        if (urunler.Contains(arananUrun))
        {
            int indeks = urunler.IndexOf(arananUrun);
            Console.WriteLine("Ürün listede var. İndeksi: " + indeks);
        }
        else
        {
            Console.WriteLine("Ürün listede bulunamadı.");
        }

        
        Console.WriteLine("\nSilmek istediğiniz ürünün indeksini girin.");
        Console.WriteLine("Geçerli indeks aralığı: 0 - " + (urunler.Count - 1));

        int silinecekIndeks = Convert.ToInt32(Console.ReadLine());

        
        urunler.RemoveAt(silinecekIndeks);

        
        Console.WriteLine("\nListenin son hali:");
        foreach (string urun in urunler)
        {
            Console.WriteLine(urun);
        }
    }
}