using System;

class Makanan : Produk
{
    public string TglKadaluarsa;

    public Makanan(string nama, double harga, string tgl)
        : base(nama, harga)
    {
        TglKadaluarsa = tgl;
    }

    public void CekKadaluarsa()
    {
        Console.WriteLine($"{Nama} Kadaluarsa pada: {TglKadaluarsa}");
    }

    public override string Kategori()
    {
        return "Makanan";
    }
}