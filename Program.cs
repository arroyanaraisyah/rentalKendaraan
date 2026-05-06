using System.Data;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Timers;
using Microsoft.VisualBasic;

List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("beat",  125000, "X 1234 M"), 
    new Kendaraan("pcx",  255000, "X 5234 M"),
    new Mobil("xpander",  500000, "X 9234 M"), 
    new Mobil("civic",  500000, "X 7834 M"), 
    new Minibus("Toyota",  1500000, "X 8234 M"), 
    new Minibus("hiace",  1500000, "X 4234 M"), 
    
};

while (true)
{
    System.Console.WriteLine("---Rental Real---");
    System.Console.WriteLine("\nDaftar Kendaraan");

    foreach (var dk in data_kendaraan )
    {
       dk.tampilkanInfo(); 
    }

    System.Console.WriteLine("pilih menu:");
    System.Console.WriteLine("1. sewa \n 2. kembali\n 3. keluar");
    string pilihan = Console.ReadLine();

    if ( pilihan == "2")
    {
        //proses sewa
    }
    
    else if ( pilihan == "3")
    {
        System.Console.WriteLine("\nTekan enter");
    }
    else
    {
        System.Console.WriteLine("\npilihan tdk valid");
    }
    string pilih = Console.ReadLine();

    if(pilihan == "1")
    {
        System.Console.WriteLine("\nInput nama kendaraan: ");
        string namakendaraan = Console.ReadLine();

       var cari_kendaraan = data_kendaraan.FirstOrDefault(ck => string.Equals(ck.Nama_kendaraan, namakendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaraan == null)
    {
        System.Console.WriteLine("\nKendaraan tdk ditemukan");
    }
    else if (cari_kendaraan.IsAvaileble)
    {
        System.Console.WriteLine("\nInput jumlah dan hari");
        int hari = int.Parse(Console.ReadLine());

        double total_sewa = cari_kendaraan.hitungTotal(hari);

        cari_kendaraan.Ubahstatus();

        System.Console.WriteLine($"total pembayaran: Rp {total_sewa}");
    }
    else
    {
        System.Console.WriteLine("kendaraan tdk tersedia");
    }
    }

    else if(pilihan == "2")
    {
        System.Console.WriteLine("\nInput nama kendaraan: ");
        string namakendaraan = Console.ReadLine();

       var cari_kendaraan = data_kendaraan.FirstOrDefault(ck => string.Equals(ck.Nama_kendaraan, namakendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaraan == null)
    {
        System.Console.WriteLine("\nKendaraan tdk ditemukan");
    }
    else if (!cari_kendaraan.IsAvaileble)
        {
            cari_kendaraan.Ubahstatus();
            Console.WriteLine("\nKendaraan berhasil dikembalikan!");
        }

        else
        {
            Console.WriteLine("\n Proses pengembalian tidak bisa dilakukan");
        }

    }
    
    else
 {
     Console.WriteLine("\nTidak valid");
 }
   
}
  class Kendaraan
{
    protected string _namakendaraan;
    protected double _hargaSewaPerHari;
    protected string _nomorPolisi;
    protected bool _IsAvaileble;

    public Kendaraan(string nama_kendaraan, double harga_sewa, string nomor_polisi)
    {
        _namakendaraan = nama_kendaraan;
        _hargaSewaPerHari = harga_sewa;
        _nomorPolisi = nomor_polisi;
        _IsAvaileble = true;

    }

    public string Nama_kendaraan
    {
        get {return _namakendaraan; }
        set {_namakendaraan = value; }
    }

    public double  Harga_sewa
    {
        get {return _hargaSewaPerHari; }
        set
        {
            if (value > 0)
            {
                _hargaSewaPerHari = value;
            }
            else
            {
                System.Console.WriteLine("Harga sewa harus lebih dari nol");
            }
        }
    }

    public string Nomor_polis
    {
        get {return _nomorPolisi; }
        
    }

    public bool  IsAvaileble
    {
        get {return _IsAvaileble; }
        
    }

    public void tampilkanInfo()
    {
        System.Console.WriteLine($"Nama Kendaraan: {_namakendaraan}");
        System.Console.WriteLine($"Harga sewa per hari: {_hargaSewaPerHari}");
        System.Console.WriteLine($"Nomor polisi: {_nomorPolisi}");
        System.Console.WriteLine($"Ketersediaan: {(_IsAvaileble ? "Tersedia" : "Tidak Tersedia")}");
        
    }

    public void Ubahstatus()
        {
        _IsAvaileble = !_IsAvaileble;
    }

    public virtual double hitungTotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari
    }

}

class Mobil : Kendaraan
{
    private double _biyayaAsuransi;
    public Mobil(string nama_kendaraan, double harga_sewa, string nomor_polisi)
    : base(nama_kendaraan, harga_sewa, nomor_polisi)
    {
        _biyayaAsuransi = 50000;
    }
    public override double hitungTotal(int jumlahHari)
    {
        return base.hitungTotal(jumlahHari) + jumlahHari;
        

    }
}

class Minibus : Kendaraan
{
    private double _biyayasopir;
    public Minibus(string nama_kendaraan, double harga_sewa, string nomor_polisi)
    : base(nama_kendaraan, harga_sewa, nomor_polisi)
    {
        _biyayasopir = 50000;
    }
    public override double hitungTotal(int jumlahHari)
    {
        return base.hitungTotal(jumlahHari) + _biyayasopir * jumlahHari;
        

    }
}

