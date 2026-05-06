using System;

class Minuman : Makanan
{
    public Minuman(string nama, double harga, string tgl)
        : base(nama, harga, tgl) { }

    public void Dinginkan()
    {
        Console.WriteLine($"{Nama} sedang didinginkan di kulkas.");
    }

    public override string Kategori()
    {
        return "Minuman";
    }
}