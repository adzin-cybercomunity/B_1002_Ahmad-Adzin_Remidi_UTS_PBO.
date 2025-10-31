using System;
using System.Collections.Generic;
using System.IO;

namespace WarehouseManagement
{

    public abstract class Barang
    {
        public string Kode { get; set; }
        public string Nama { get; set; }
        public int Stok { get; protected set; }

        public Barang(string kode, string nama, int stokAwal)
        {
            Kode = kode;
            Nama = nama;
            Stok = stokAwal;
        }

        public abstract void BarangMasuk(int jumlah);
        public abstract void BarangKeluar(int jumlah);

        public virtual void TampilkanInfo()
        {
            Console.WriteLine($"Kode: {Kode} | Nama: {Nama} | Stok: {Stok} | Tipe: {this.GetType().Name}");
        }
    }

    public class BarangUmum : Barang
    {
        public BarangUmum(string kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }

        public override void BarangMasuk(int jumlah)
        {
            if (jumlah > 0)
            {
                Stok += jumlah;
                Console.WriteLine($"[INFO] {jumlah} unit barang umum '{Nama}' masuk.");
            }
            else
            {
                Console.WriteLine("[Gagal] Jumlah barang masuk harus lebih dari 0.");
            }
        }

        public override void BarangKeluar(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("[Gagal] Jumlah barang keluar harus lebih dari 0.");
                return;
            }

            if (jumlah > Stok)
            {
                Console.WriteLine("[Gagal] Stok tidak mencukupi untuk barang umum!");
                return;
            }

            Stok -= jumlah;
            Console.WriteLine($"[INFO] {jumlah} unit barang umum '{Nama}' keluar.");
        }
    }

    public class BarangMudahPecah : Barang
    {
        public BarangMudahPecah(string kode, string nama, int stokAwal) : base(kode, nama, stokAwal) { }

        public override void BarangMasuk(int jumlah)
        {
            if (jumlah > 0)
            {
                Stok += jumlah;
                Console.WriteLine($"[INFO] {jumlah} unit barang mudah pecah '{Nama}' masuk (Perhatian: Barang pecah belah!).");
            }
            else
            {
                Console.WriteLine("[Gagal] Jumlah barang masuk harus lebih dari 0.");
            }
        }

        public override void BarangKeluar(int jumlah)
        {
            const int BatasMaksimalKeluar = 10;

            if (jumlah > BatasMaksimalKeluar)
            {
                Console.WriteLine($"[Gagal] Barang mudah pecah hanya boleh keluar maksimal {BatasMaksimalKeluar} unit per transaksi!");
                return;
            }

            if (jumlah <= 0)
            {
                Console.WriteLine("[Gagal] Jumlah barang keluar harus lebih dari 0.");
                return;
            }

            if (jumlah > Stok)
            {
                Console.WriteLine("[Gagal] Stok tidak mencukupi untuk barang mudah pecah!");
                return;
            }

            Stok -= jumlah;
            Console.WriteLine($"[INFO] {jumlah} unit barang mudah pecah '{Nama}' keluar.");
        }
    }

    public interface IPetugasGudang
    {
        void TambahBarang(Barang barang);
        void UbahNamaBarang(string kode, string namaBaru);
        void TransaksiBarang(string kode, string jenis, int jumlah);
        void LihatBarang();
        void LihatRiwayat();
        void SimpanData(string filePath);
    }

    public class Petugas : IPetugasGudang
    {
        public string Nama { get; set; }
        private readonly List<Barang> daftarBarang = new List<Barang>();
        private readonly List<string> riwayat = new List<string>();

        public Petugas(string nama)
        {
            Nama = nama;
        }

        public void TambahBarang(Barang barang)
        {
            if (daftarBarang.Exists(b => b.Kode == barang.Kode))
            {
                Console.WriteLine($"[Gagal] Barang dengan kode {barang.Kode} sudah ada.");
                return;
            }

            daftarBarang.Add(barang);
            riwayat.Add($"[Tambah] {barang.Nama} (Kode: {barang.Kode})");
            Console.WriteLine($"{Nama} menambahkan barang '{barang.Nama}'.");
        }

        public void UbahNamaBarang(string kode, string namaBaru)
        {
            Barang barang = daftarBarang.Find(b => b.Kode == kode);
            if (barang != null)
            {
                string lama = barang.Nama;
                barang.Nama = namaBaru;
                riwayat.Add($"[Ubah Nama] {lama} → {namaBaru} (Kode: {kode})");
                Console.WriteLine($"Nama barang dengan kode {kode} diubah menjadi '{namaBaru}'.");
            }
            else
            {
                Console.WriteLine("[Gagal] Barang tidak ditemukan.");
            }
        }

        public void TransaksiBarang(string kode, string jenis, int jumlah)
        {
            Barang barang = daftarBarang.Find(b => b.Kode == kode);
            if (barang == null)
            {
                Console.WriteLine("[Gagal] Barang tidak ditemukan.");
                return;
            }

            int stokAwal = barang.Stok;

            if (jenis.ToUpper() == "IN")
            {
                barang.BarangMasuk(jumlah);
                if (barang.Stok > stokAwal)
                    riwayat.Add($"[IN] {jumlah} unit ke {barang.Nama} (Stok: {stokAwal} -> {barang.Stok})");
            }
            else if (jenis.ToUpper() == "OUT")
            {
                barang.BarangKeluar(jumlah);
                if (barang.Stok < stokAwal)
                    riwayat.Add($"[OUT] {jumlah} unit dari {barang.Nama} (Stok: {stokAwal} -> {barang.Stok})");
            }
            else
            {
                Console.WriteLine("[Gagal] Jenis transaksi tidak valid (gunakan IN atau OUT).");
            }
        }

        public void LihatBarang()
        {
            Console.WriteLine("\n=== DAFTAR BARANG ===");
            if (daftarBarang.Count == 0)
            {
                Console.WriteLine("Tidak ada barang dalam daftar.");
                return;
            }

            foreach (var b in daftarBarang)
            {
                b.TampilkanInfo();
            }
        }

        public void LihatRiwayat()
        {
            Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
            if (riwayat.Count == 0)
            {
                Console.WriteLine("Tidak ada riwayat transaksi.");
                return;
            }

            foreach (string r in riwayat)
            {
                Console.WriteLine(r);
            }
        }

        public void SimpanData(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Kode,Nama,Stok,Tipe");
                    foreach (var b in daftarBarang)
                    {
                        writer.WriteLine($"{b.Kode},{b.Nama},{b.Stok},{b.GetType().Name}");
                    }
                }

                Console.WriteLine($"\nData barang berhasil disimpan ke file '{filePath}'.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"[ERROR] Gagal menyimpan data: {ex.Message}");
            }
        }

        public List<Barang> GetDaftarBarang()
        {
            return daftarBarang;
        }
    }

    public static class RingkasanStok
    {
        public static void TampilkanTotal(List<Barang> daftarBarang)
        {
            int total = 0;
            foreach (var b in daftarBarang)
            {
                total += b.Stok;
            }
            Console.WriteLine($"\nTotal seluruh stok barang di warehouse: {total} unit.");
        }
    }

    class WarehouseApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- APLIKASI MANAJEMEN WAREHOUSE ---");

            Petugas adzin = new Petugas("Adzin");

            Barang b1 = new BarangUmum("BRG001", "Kardus", 50);
            Barang b2 = new BarangMudahPecah("BRG002", "Gelas Kaca", 30);

            adzin.TambahBarang(b1);
            adzin.TambahBarang(b2);

            Console.WriteLine("\n--- Transaksi ---");
            adzin.UbahNamaBarang("BRG001", "Kardus Besar");
            adzin.TransaksiBarang("BRG002", "IN", 5);
            adzin.TransaksiBarang("BRG002", "OUT", 8);
            adzin.TransaksiBarang("BRG002", "OUT", 12);
            adzin.TransaksiBarang("BRG001", "OUT", 15);
            adzin.TransaksiBarang("BRG999", "OUT", 1);

            adzin.LihatBarang();
            adzin.LihatRiwayat();

            adzin.SimpanData("data_barang.csv");

            RingkasanStok.TampilkanTotal(adzin.GetDaftarBarang());

            Console.WriteLine("\nProgram selesai. Tekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}
