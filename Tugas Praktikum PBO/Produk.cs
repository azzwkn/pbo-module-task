using System;

class Produk
{
    public string Nama;
    public double Harga;

    public Produk(string nama, double harga)
    {
        Nama = nama;
        Harga = harga;
    }

    public virtual string Kategori()
    {
        return "Umum";
    }

    public virtual void InfoProduk()
    {
        Console.WriteLine("Nama     : " + Nama);
        Console.WriteLine("Harga    : Rp " + Harga.ToString("N0"));
        Console.WriteLine("Kategori : " + Kategori());
        Console.WriteLine();
    }
}