namespace Modul2_GudangOOP.Models;

public class Barang
{
    
    private string kodeBarang;
    private string namaBarang;
    private int jumlahStok;
    public string Kategori { get; set; }

    
    public string KodeBarang
    {
        get => kodeBarang;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kode Barang tidak boleh kosong!");
            if (value.Length > 15)
                throw new ArgumentException("Kode Barang maksimal 15 karakter ya!");
            kodeBarang = value;
        }
    }

    public string NamaBarang
    {
        get => namaBarang;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama Barang tidak boleh kosong!");
            if (value.Length > 15)
                throw new ArgumentException("Nama Barang maksimal 15 karakter ya!");
            namaBarang = value;
        }
    }

    
    public int JumlahStok
    {
        get => jumlahStok;
        set
        {
            if (value >= 0)
                jumlahStok = value;
            else
                Console.WriteLine("Jumlah stok tidak boleh negatif! Nilai tidak diubah.");
        }
    }

    
    public string Status => JumlahStok > 50 ? "Aman" : "Perlu Reorder";

    
    public Barang()
    {
        KodeBarang = "UNKNOWN";
        NamaBarang = "Barang Baru";
        JumlahStok = 0;
        Kategori = "Umum";
    }

    public Barang(string kode, string nama, int stok, string kategori)
    {
        KodeBarang = kode;
        NamaBarang = nama;
        JumlahStok = stok;
        Kategori = kategori;
    }

   
    public void TampilkanInfo()
    {
        Console.WriteLine($"[{KodeBarang}] {NamaBarang} - Stok: {JumlahStok}, Kategori: {Kategori}, Status: {Status}");
    }
}
