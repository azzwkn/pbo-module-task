using System;
using System.Collections.Generic;

class Toko
{
    private List<Produk> listProduk = new List<Produk>();

    public void TambahProduk(Produk p)
    {
        listProduk.Add(p);
    }

    public void DaftarProduk()
    {
        foreach (var p in listProduk)
        {
            p.InfoProduk();
        }
    }
}