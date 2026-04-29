List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("beat",  125000, "X 1234 M"), 
    new Kendaraan("pcx",  255000, "X 5234 M"),
    new Mobil("xpander",  500000, "X 9234 M"), 
    new Mobil("civic",  500000, "X 7834 M"), 
    new Minibus("xpander",  500000, "X 9234 M"), 
    new Minibus("xpander",  500000, "X 9234 M"), 
    
};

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

