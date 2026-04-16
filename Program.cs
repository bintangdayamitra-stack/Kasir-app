using System;

class Program
{
    static void Main()
    {
        string kode;
        string nama = "";
        int harga = 0;
        int jumlah;
        int totalItem;
        int totalSemua = 0;
        string lagi = "y"; // ← ini penting (biar gak error)

        do
        {
            Console.WriteLine("=== DAFTAR BARANG ===");
            Console.WriteLine("001 Beras - 10000");
            Console.WriteLine("002 Gula - 12000");
            Console.WriteLine("003 Telur - 15000");
            Console.WriteLine("201 Snack - 5000");
            Console.WriteLine("202 Es Krim - 8000");
            Console.WriteLine("203 Pulpen - 3000");
            Console.WriteLine("204 Pensil - 2000");

            Console.Write("Masukkan kode barang: ");
            kode = Console.ReadLine();

            switch (kode)
            {
                case "001": nama = "Beras"; harga = 10000; break;
                case "002": nama = "Gula"; harga = 12000; break;
                case "003": nama = "Telur"; harga = 15000; break;
                case "201": nama = "Snack"; harga = 5000; break;
                case "202": nama = "Es Krim"; harga = 8000; break;
                case "203": nama = "Pulpen"; harga = 3000; break;
                case "204": nama = "Pensil"; harga = 2000; break;
                default:
                    Console.WriteLine("Kode tidak valid!");
                    continue;
            }

            Console.Write("Jumlah beli: ");
            jumlah = int.Parse(Console.ReadLine());

            totalItem = harga * jumlah;
            totalSemua += totalItem;

            Console.WriteLine("Total " + nama + " = " + totalItem);

            Console.Write("Tambah barang lagi? (y/n): ");
            lagi = Console.ReadLine();

        } while (lagi == "y");

        Console.WriteLine("\nTotal Belanja = " + totalSemua);

        Console.Write("Masukkan pembayaran: ");
        int bayar = int.Parse(Console.ReadLine());

        int kembalian = bayar - totalSemua;

        Console.WriteLine("Kembalian = " + kembalian);
    }
}