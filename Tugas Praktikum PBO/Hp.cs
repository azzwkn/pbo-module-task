using System;

class HP : Elektronik
{
    public HP(string nama, double harga, int garansi)
        : base(nama, harga, garansi) { }

    public void Telepon()
    {
        Console.WriteLine($"{Nama} sedang melakukan panggilan.");
    }

    public override string Kategori()
    {
        return "Smartphone";
    }
}