using System;

class Snack : Makanan
{
    public Snack(string nama, double harga, string tgl)
        : base(nama, harga, tgl) { }

    public void Makan()
    {
        Console.WriteLine($"Sedang menikmati {Nama}");
    }

    public override string Kategori()
    {
        return "Snack";
    }
}