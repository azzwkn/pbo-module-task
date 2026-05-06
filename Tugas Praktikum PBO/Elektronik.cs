using System;

class Elektronik : Produk
{
    public int Garansi;

    public Elektronik(string nama, double harga, int garansi)
        : base(nama, harga)
    {
        Garansi = garansi;
    }

    public void CekGaransi()
    {
        Console.WriteLine($"Garansi {Nama} berlaku {Garansi} bulan");
    }

    public override string Kategori()
    {
        return "Elektronik";
    }
}