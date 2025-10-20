using Modul2_GudangOOP.Models;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Input Data 5 Barang (maksimal 15 karakter) ===\n");

        Barang[] daftarBarang = new Barang[5];

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\n Barang ke-{i + 1}");

            string kode, nama, kategori;
            int stok;

            
            while (true)
            {
                Console.Write("Masukkan Kode Barang: ");
                kode = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(kode))
                {
                    Console.WriteLine("Kode tidak boleh kosong ya bub!");
                    continue;
                }
                if (kode.Length > 15)
                {
                    Console.WriteLine("Kode barang maksimal 15 karakter ya!");
                    continue;
                }
                break;
            }

           
            while (true)
            {
                Console.Write("Masukkan Nama Barang: ");
                nama = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nama))
                {
                    Console.WriteLine("Nama tidak boleh kosong!");
                    continue;
                }
                if (nama.Length > 15)
                {
                    Console.WriteLine("Nama barang maksimal 15 karakter ya!");
                    continue;
                }
                break;
            }

            
            Console.Write("Masukkan Kategori Barang: ");
            kategori = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(kategori))
                kategori = "Umum";

            
            while (true)
            {
                Console.Write("Masukkan Jumlah Stok: ");
                if (int.TryParse(Console.ReadLine(), out stok) && stok >= 0)
                    break;
                Console.WriteLine("Masukkan angka valid (>= 0)!");
            }

            try
            {
                daftarBarang[i] = new Barang(kode, nama, stok, kategori);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Terjadi kesalahan: {ex.Message}");
                i--; 
            }
        }

        
        Console.WriteLine("\n=== Daftar Barang yang Dimasukkan ===");
        foreach (var barang in daftarBarang)
        {
            barang.TampilkanInfo();
        }

        Console.WriteLine("\n Semua data barang berhasil divalidasi dan ditampilkan, yey.");
    }
}
