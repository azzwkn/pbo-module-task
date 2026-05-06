using System;

using System;

class Program
{
    static void Main()
    {
        Toko toko = new Toko();

        Laptop laptop = new Laptop("MacBook", 40000000.0, 24);
        HP hp = new HP("iPhone 17 Pro Max", 20000000.0, 12);
        Snack snack = new Snack("Pringles", 15500.0, "31-07-2026");
        Minuman minum = new Minuman("Hydro Coco", 8500.0, "25-06-2026");

        toko.TambahProduk(laptop);
        toko.TambahProduk(hp);
        toko.TambahProduk(snack);
        toko.TambahProduk(minum);

        Console.WriteLine("===== DATA PRODUK =====");
        toko.DaftarProduk();

        Console.WriteLine("===== POLYMORPHISM =====");
        Produk p;

        p = laptop;
        Console.WriteLine($"{p.Nama} | Kategori: {p.Kategori()}");

        p = hp;
        Console.WriteLine($"{p.Nama} | Kategori: {p.Kategori()}");

        p = snack;
        Console.WriteLine($"{p.Nama} | Kategori: {p.Kategori()}");

        p = minum;
        Console.WriteLine($"{p.Nama} | Kategori: {p.Kategori()}");

        Console.WriteLine();
        Console.WriteLine("===== METHOD KHUSUS =====");
        laptop.CekGaransi();
        laptop.InstallSoftware();

        hp.CekGaransi();
        hp.Telepon();

        snack.CekKadaluarsa();
        snack.Makan();

        minum.CekKadaluarsa();
        minum.Dinginkan();
    }
}