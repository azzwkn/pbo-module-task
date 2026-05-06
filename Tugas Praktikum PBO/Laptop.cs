using System;

class Laptop : Elektronik
{
    public Laptop(string nama, double harga, int garansi)
        : base(nama, harga, garansi) { }

    public void InstallSoftware()
    {
        Console.WriteLine($"Sedang menginstall Spotify di {Nama} ");
    }

    public override string Kategori()
    {
        return "Laptop";
    }
}