// ============================================================
// IDENTITAS KELOMPOK
// ============================================================
// Kelas    : JS1SI-26-REG-05
// Kelompok : 01
// Anggota  :
//   1. Nama Anggota 1 (NIM)
//   2. Nama Anggota 2 (NIM)
//   3. Nama Anggota 3 (NIM)
//   4. Nama Anggota 4 (NIM)
//
// APLIKASI : POS "TANGAN NAJWA" (terminal)
// Login    : admin / admin123  → CRUD Menu + Laporan
//            kasir / kasir123  → CRUD Pesanan + Cetak Struk
// ============================================================

using System;
using System.Globalization;
using System.IO;
using System.IO.Ports; // Wajib untuk cetak ke printer
using System.Text;     // Wajib untuk encoding PC850

class Program
{
    // ============================================================
    // [KONFIGURASI PRINTER]
    // Ganti "COM3" dengan port yang terdeteksi di Device Manager laptopmu!
    // ============================================================
    static string printerPort_0501 = "COM3"; 

    // ============================================================
    // [DATA] Deklarasi array global
    // ============================================================

    // ---- Data Menu ----
    static string[] menuNama_0501     = new string[100];
    static string[] menuKategori_0501 = new string[100];
    static int[]    menuHarga_0501    = new int[100];
    static int      jumlahMenu_0501   = 0;

    // ---- Data Pesanan (100 pesanan × 20 item) ----
    static int[]    pesananNo_0501         = new int[100];
    static string[] pesananPelanggan_0501  = new string[100];
    static string[] pesananKasir_0501      = new string[100];
    static string[] pesananTanggal_0501    = new string[100];
    static string[] pesananMetode_0501     = new string[100];
    static int[]    pesananJumlahItem_0501 = new int[100];

    static string[,] itemNama_0501  = new string[100, 20];
    static int[,]    itemHarga_0501 = new int[100, 20];
    static int[,]    itemQty_0501   = new int[100, 20];

    static int jumlahPesanan_0501 = 0;
    static int nomorBerikut_0501  = 1;

    static CultureInfo budaya_0501 = new CultureInfo("id-ID");

    // ============================================================
    // [MAIN] Titik masuk program
    // ============================================================
    static void Main()
    {
        // WAJIB: Mendaftarkan Encoding CodePages untuk PC850 (Printer Thermal)
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        IsiDataAwal();
        bool jalan_0501 = true;

        while (jalan_0501)
        {
            Console.WriteLine("\n===== TANGAN NAJWA - SISTEM POS =====");
            Console.Write("Username (0 = keluar): ");
            string username_0501 = Console.ReadLine()!.Trim();

            if (username_0501 == "0")
            {
                jalan_0501 = false;
                continue;
            }

            Console.Write("Password: ");
            string password_0501 = Console.ReadLine()!;

            if (username_0501 == "admin" && password_0501 == "admin123")
            {
                MenuAdmin();
            }
            else if (username_0501 == "kasir" && password_0501 == "kasir123")
            {
                MenuKasir(username_0501);
            }
            else
            {
                Console.WriteLine("Username atau password salah!");
            }
        }
        Console.WriteLine("Terima kasih!");
    }

    static void IsiDataAwal()
    {
        TambahDataMenu("Dubai Chewy Cookie",      "Makanan", 25000);
        TambahDataMenu("Dubai Choco Berry",       "Makanan", 35000);
        TambahDataMenu("Dubai Chewy Berry",       "Makanan", 50000);
        TambahDataMenu("Creame Horn",             "Makanan", 10000);
        TambahDataMenu("Hong Kong Egg Tart",      "Makanan", 15000);
        TambahDataMenu("Mochi Bites",             "Makanan", 15000);
        TambahDataMenu("Dubai Mochi Crepes",      "Makanan", 45000);
        TambahDataMenu("Cheese Stick",            "Makanan", 20000);
        TambahDataMenu("Dubai Layers Cake",       "Makanan", 40000);
        TambahDataMenu("The OG Layers Cake",      "Makanan", 35000);
        TambahDataMenu("Cookies n Cream Layers Cake", "Makanan", 40000);
        TambahDataMenu("IceBerg Cheese Cake",     "Makanan", 35000);
        TambahDataMenu("Japaneese Cheese Cake",   "Makanan", 35000);

        TambahDataMenu("Kopi Susu Tetangga",      "Minuman", 25000);
        TambahDataMenu("Kopi Susu Keluarga",      "Minuman", 16000);
        TambahDataMenu("Kopi Kenangan Mantan",    "Minuman", 18000);
        TambahDataMenu("Kopi Susu Jago",          "Minuman", 8000);
        TambahDataMenu("Air Mineral",             "Minuman", 5000);
        TambahDataMenu("Es Teh Poci",             "Minuman", 5000);
        TambahDataMenu("Lemon Tea",               "Minuman", 8000);
    }

    // ============================================================
    // [UTIL] Fungsi bantu
    // ============================================================
    static string Rp(int harga_0501)
    {
        return "Rp " + harga_0501.ToString("N0", budaya_0501);
    }

    static int BacaAngka(string teks_0501, int min_0501, int maks_0501)
    {
        while (true)
        {
            try
            {
                Console.Write(teks_0501);
                int angka_0501 = int.Parse(Console.ReadLine()!);
                if (angka_0501 < min_0501 || angka_0501 > maks_0501)
                    throw new Exception("Angka harus antara " + min_0501 + " sampai " + maks_0501);
                return angka_0501;
            }
            catch (FormatException) { Console.WriteLine("Error: input harus berupa angka!"); }
            catch (OverflowException) { Console.WriteLine("Error: angka terlalu besar!"); }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }

    static string BacaTeks(string teks_0501)
    {
        string hasil_0501 = "";
        while (hasil_0501 == "")
        {
            Console.Write(teks_0501);
            hasil_0501 = Console.ReadLine()!.Trim();
            if (hasil_0501 == "") Console.WriteLine("Error: tidak boleh kosong!");
        }
        return hasil_0501;
    }

    static string PilihMetodeBayar()
    {
        Console.WriteLine("\nMetode pembayaran:");
        Console.WriteLine("1. QRIS");
        Console.WriteLine("2. Cash");
        Console.WriteLine("3. Debit");
        int pilih_0501 = BacaAngka("Pilih metode (1-3): ", 1, 3);

        if (pilih_0501 == 1) return "QRIS";
        if (pilih_0501 == 2) return "Cash";
        return "Debit";
    }

    static bool Konfirmasi(string pertanyaan_0501)
    {
        Console.Write(pertanyaan_0501 + " (y/n): ");
        return Console.ReadLine()!.Trim().ToLower() == "y";
    }

    // ============================================================
    // [FUNGSI MENU]
    // ============================================================
    static void TambahDataMenu(string nama_0501, string kategori_0501, int harga_0501)
    {
        if (jumlahMenu_0501 >= 100) throw new Exception("Data menu sudah penuh!");
        menuNama_0501[jumlahMenu_0501]     = nama_0501;
        menuKategori_0501[jumlahMenu_0501] = kategori_0501;
        menuHarga_0501[jumlahMenu_0501]    = harga_0501;
        jumlahMenu_0501++;
    }

    static void CetakBarisMenu(int i_0501)
    {
        Console.WriteLine((i_0501 + 1) + ". " + menuNama_0501[i_0501].PadRight(28)
            + menuKategori_0501[i_0501].PadRight(10) + Rp(menuHarga_0501[i_0501]));
    }

    static void TampilMenu()
    {
        Console.WriteLine("\n--- DAFTAR MENU ---");
        if (jumlahMenu_0501 == 0) { Console.WriteLine("Menu masih kosong."); return; }
        for (int i_0501 = 0; i_0501 < jumlahMenu_0501; i_0501++) CetakBarisMenu(i_0501);
    }

    static void CariMenu()
    {
        string kata_0501 = BacaTeks("Cari nama menu: ").ToLower();
        int ketemu_0501 = 0;
        for (int i_0501 = 0; i_0501 < jumlahMenu_0501; i_0501++)
        {
            if (menuNama_0501[i_0501].ToLower().Contains(kata_0501))
            {
                CetakBarisMenu(i_0501);
                ketemu_0501++;
            }
        }
        if (ketemu_0501 == 0) Console.WriteLine("Menu tidak ditemukan.");
    }

    static void FilterMenu()
    {
        Console.WriteLine("1. Filter kategori");
        Console.WriteLine("2. Filter harga maksimum");
        int pilih_0501 = BacaAngka("Pilih: ", 1, 2);
        int ketemu_0501 = 0;

        if (pilih_0501 == 1)
        {
            string kategori_0501 = BacaTeks("Kategori: ").ToLower();
            for (int i_0501 = 0; i_0501 < jumlahMenu_0501; i_0501++)
            {
                if (menuKategori_0501[i_0501].ToLower() == kategori_0501)
                {
                    CetakBarisMenu(i_0501);
                    ketemu_0501++;
                }
            }
        }
        else
        {
            int maks_0501 = BacaAngka("Harga maksimum: ", 1, 10_000_000);
            for (int i_0501 = 0; i_0501 < jumlahMenu_0501; i_0501++)
            {
                if (menuHarga_0501[i_0501] <= maks_0501)
                {
                    CetakBarisMenu(i_0501);
                    ketemu_0501++;
                }
            }
        }
        if (ketemu_0501 == 0) Console.WriteLine("Menu tidak ditemukan.");
    }

    static void LihatMenuLengkap()
    {
        Console.WriteLine("\n1. Semua menu");
        Console.WriteLine("2. Cari menu");
        Console.WriteLine("3. Filter menu");
        int pilih_0501 = BacaAngka("Pilih (0 = kembali): ", 0, 3);

        if (pilih_0501 == 1)      TampilMenu();
        else if (pilih_0501 == 2) CariMenu();
        else if (pilih_0501 == 3) FilterMenu();
    }

    // ============================================================
    // [PANEL ADMIN] — CRUD Menu & Laporan
    // ============================================================
    static void MenuAdmin()
    {
        int pilih_0501 = -1;
        while (pilih_0501 != 0)
        {
            Console.WriteLine("\n===== PANEL ADMIN =====");
            Console.WriteLine("1. Lihat / Cari / Filter menu");
            Console.WriteLine("2. Tambah menu");
            Console.WriteLine("3. Ubah menu");
            Console.WriteLine("4. Hapus menu");
            Console.WriteLine("5. Laporan Penjualan & Riwayat");
            Console.WriteLine("0. Logout");
            pilih_0501 = BacaAngka("Pilih: ", 0, 5);

            try
            {
                if (pilih_0501 == 1)      LihatMenuLengkap();
                else if (pilih_0501 == 2) TambahMenu();
                else if (pilih_0501 == 3) UbahMenu();
                else if (pilih_0501 == 4) HapusMenu();
                else if (pilih_0501 == 5) LaporanPenjualan();
            }
            catch (Exception ex) { Console.WriteLine("Terjadi kesalahan: " + ex.Message); }
        }
    }

    static void TambahMenu()
    {
        string nama_0501     = BacaTeks("Nama menu: ");
        string kategori_0501 = BacaTeks("Kategori: ");
        int    harga_0501    = BacaAngka("Harga: ", 1, 10_000_000);
        TambahDataMenu(nama_0501, kategori_0501, harga_0501);
        Console.WriteLine("Menu berhasil ditambahkan.");
    }

    static void UbahMenu()
    {
        TampilMenu();
        if (jumlahMenu_0501 == 0) return;
        int nomor_0501 = BacaAngka("Nomor menu yang diubah (0 = batal): ", 0, jumlahMenu_0501);
        if (nomor_0501 == 0) return;
        int i_0501 = nomor_0501 - 1;

        menuNama_0501[i_0501]     = BacaTeks("Nama baru: ");
        menuKategori_0501[i_0501] = BacaTeks("Kategori baru: ");
        menuHarga_0501[i_0501]    = BacaAngka("Harga baru: ", 1, 10_000_000);
        Console.WriteLine("Menu berhasil diubah.");
    }

    static void HapusMenu()
    {
        TampilMenu();
        if (jumlahMenu_0501 == 0) return;
        int nomor_0501 = BacaAngka("Nomor menu yang dihapus (0 = batal): ", 0, jumlahMenu_0501);
        if (nomor_0501 == 0) return;
        int hapus_0501 = nomor_0501 - 1;

        if (Konfirmasi("Yakin hapus " + menuNama_0501[hapus_0501] + "?"))
        {
            for (int i_0501 = hapus_0501; i_0501 < jumlahMenu_0501 - 1; i_0501++)
            {
                menuNama_0501[i_0501]     = menuNama_0501[i_0501 + 1];
                menuKategori_0501[i_0501] = menuKategori_0501[i_0501 + 1];
                menuHarga_0501[i_0501]    = menuHarga_0501[i_0501 + 1];
            }
            jumlahMenu_0501--;
            Console.WriteLine("Menu berhasil dihapus.");
        }
    }

    // ============================================================
    // [LAPORAN] Rekap Penjualan, Total Item, & Pendapatan per Metode
    // ============================================================
    static void LaporanPenjualan()
    {
        Console.WriteLine("\n===== LAPORAN PENJUALAN & RIWAYAT =====");
        
        if (jumlahPesanan_0501 == 0)
        {
            Console.WriteLine("Belum ada data transaksi.");
            return;
        }

        int totalPendapatan_0501 = 0;
        int totalItemTerjual_0501 = 0;
        
        // --- Variabel Baru untuk Pendapatan per Metode ---
        int pendapatanQRIS_0501 = 0;
        int pendapatanCash_0501 = 0;
        int pendapatanDebit_0501 = 0;

        // Array sementara untuk merekap item yang terjual
        string[] rekapNama_0501 = new string[100];
        int[] rekapQty_0501 = new int[100];
        int[] rekapPendapatan_0501 = new int[100];
        int jumlahRekap_0501 = 0;

        // 1. Loop seluruh pesanan untuk menghitung total
        for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++)
        {
            int totalPesananIni_0501 = HitungTotal(i_0501);
            totalPendapatan_0501 += totalPesananIni_0501;

            // --- LOGIKA PEMISAHAN PENDAPATAN BERDASARKAN METODE BAYAR ---
            string metode_0501 = pesananMetode_0501[i_0501];
            if (metode_0501 == "QRIS")       pendapatanQRIS_0501 += totalPesananIni_0501;
            else if (metode_0501 == "Cash")  pendapatanCash_0501 += totalPesananIni_0501;
            else if (metode_0501 == "Debit") pendapatanDebit_0501 += totalPesananIni_0501;
            // -------------------------------------------------------------

            // Loop seluruh item di dalam pesanan
            for (int j_0501 = 0; j_0501 < pesananJumlahItem_0501[i_0501]; j_0501++)
            {
                string namaItem_0501 = itemNama_0501[i_0501, j_0501];
                int qty_0501 = itemQty_0501[i_0501, j_0501];
                int subtotal_0501 = itemHarga_0501[i_0501, j_0501] * qty_0501;

                totalItemTerjual_0501 += qty_0501;

                // Cek apakah item sudah ada di dalam array rekap
                bool ketemu_0501 = false;
                for (int k_0501 = 0; k_0501 < jumlahRekap_0501; k_0501++)
                {
                    if (rekapNama_0501[k_0501] == namaItem_0501)
                    {
                        rekapQty_0501[k_0501] += qty_0501;
                        rekapPendapatan_0501[k_0501] += subtotal_0501;
                        ketemu_0501 = true;
                        break;
                    }
                }

                // Jika belum ada, tambahkan sebagai data rekap baru
                if (!ketemu_0501)
                {
                    rekapNama_0501[jumlahRekap_0501] = namaItem_0501;
                    rekapQty_0501[jumlahRekap_0501] = qty_0501;
                    rekapPendapatan_0501[jumlahRekap_0501] = subtotal_0501;
                    jumlahRekap_0501++;
                }
            }
        }

        // 2. Tampilkan Ringkasan Total
        Console.WriteLine("\n--- RINGKASAN PENDAPATAN ---");
        Console.WriteLine("Total Transaksi    : " + jumlahPesanan_0501 + " pesanan");
        Console.WriteLine("Total Item Terjual : " + totalItemTerjual_0501 + " pcs");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("TOTAL PENDAPATAN   : " + Rp(totalPendapatan_0501));
        Console.WriteLine("  - QRIS           : " + Rp(pendapatanQRIS_0501));
        Console.WriteLine("  - Cash           : " + Rp(pendapatanCash_0501));
        Console.WriteLine("  - Debit          : " + Rp(pendapatanDebit_0501));

        // 3. Tampilkan Rincian Item yang Terjual
        Console.WriteLine("\n--- RINCIAN ITEM TERJUAL ---");
        Console.WriteLine("Nama Item".PadRight(30) + "Terjual".PadRight(12) + "Pendapatan");
        Console.WriteLine(new string('-', 55));

        for (int k_0501 = 0; k_0501 < jumlahRekap_0501; k_0501++)
        {
            Console.WriteLine(rekapNama_0501[k_0501].PadRight(30) + 
                              (rekapQty_0501[k_0501] + " pcs").PadRight(12) + 
                              Rp(rekapPendapatan_0501[k_0501]));
        }
        Console.WriteLine(new string('-', 55));
    }

    // ============================================================
    // [PANEL KASIR] — CRUD Pesanan
    // ============================================================
    static void MenuKasir(string kasir_0501)
    {
        int pilih_0501 = -1;
        while (pilih_0501 != 0)
        {
            Console.WriteLine("\n===== PANEL KASIR =====");
            Console.WriteLine("1. Buat pesanan baru");
            Console.WriteLine("2. Daftar pesanan");
            Console.WriteLine("3. Cari pesanan");
            Console.WriteLine("4. Filter pesanan");
            Console.WriteLine("5. Ubah pesanan");
            Console.WriteLine("6. Hapus pesanan");
            Console.WriteLine("7. Cetak struk");
            Console.WriteLine("0. Logout");
            pilih_0501 = BacaAngka("Pilih: ", 0, 7);

            try
            {
                if      (pilih_0501 == 1) BuatPesanan(kasir_0501);
                else if (pilih_0501 == 2) DaftarPesanan();
                else if (pilih_0501 == 3) CariPesanan();
                else if (pilih_0501 == 4) FilterPesanan();
                else if (pilih_0501 == 5) UbahPesanan();
                else if (pilih_0501 == 6) HapusPesanan();
                else if (pilih_0501 == 7) CetakStrukPilihan();
            }
            catch (Exception ex) { Console.WriteLine("Terjadi kesalahan: " + ex.Message); }
        }
    }

    static int HitungTotal(int p_0501)
    {
        int total_0501 = 0;
        for (int j_0501 = 0; j_0501 < pesananJumlahItem_0501[p_0501]; j_0501++)
            total_0501 += itemHarga_0501[p_0501, j_0501] * itemQty_0501[p_0501, j_0501];
        return total_0501;
    }

    static int CariIndexPesanan(int nomor_0501)
    {
        for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++)
            if (pesananNo_0501[i_0501] == nomor_0501) return i_0501;
        return -1;
    }

    static void CetakBarisPesanan(int i_0501)
    {
        Console.WriteLine("#" + pesananNo_0501[i_0501]
            + " | " + pesananTanggal_0501[i_0501]
            + " | " + pesananPelanggan_0501[i_0501].PadRight(12)
            + " | " + pesananKasir_0501[i_0501].PadRight(6)
            + " | " + pesananMetode_0501[i_0501].PadRight(5)
            + " | " + Rp(HitungTotal(i_0501)));
    }

    static void TampilItem(int p_0501)
    {
        Console.WriteLine("\nPesanan #" + pesananNo_0501[p_0501] + " - Pelanggan: " + pesananPelanggan_0501[p_0501]);
        if (pesananJumlahItem_0501[p_0501] == 0) Console.WriteLine("(belum ada item)");
        for (int j_0501 = 0; j_0501 < pesananJumlahItem_0501[p_0501]; j_0501++)
            Console.WriteLine((j_0501 + 1) + ". " + itemNama_0501[p_0501, j_0501].PadRight(24)
                + itemQty_0501[p_0501, j_0501] + " x " + Rp(itemHarga_0501[p_0501, j_0501]));

        Console.WriteLine("TOTAL: " + Rp(HitungTotal(p_0501)));
        Console.WriteLine("Pembayaran: " + pesananMetode_0501[p_0501]);
    }

    static void BuatPesanan(string kasir_0501)
    {
        if (jumlahPesanan_0501 >= 100) throw new Exception("Data pesanan sudah penuh!");
        if (jumlahMenu_0501 == 0)      throw new Exception("Menu masih kosong, hubungi admin.");

        int p_0501 = jumlahPesanan_0501;
        pesananNo_0501[p_0501]         = nomorBerikut_0501;
        pesananKasir_0501[p_0501]      = kasir_0501;
        pesananTanggal_0501[p_0501]    = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        pesananJumlahItem_0501[p_0501] = 0;
        pesananMetode_0501[p_0501]     = "-";
        pesananPelanggan_0501[p_0501]  = BacaTeks("Nama pelanggan: ");

        jumlahPesanan_0501++;
        nomorBerikut_0501++;

        EditorPesanan(p_0501);

        if (pesananJumlahItem_0501[p_0501] == 0)
        {
            HapusDataPesanan(p_0501);
            Console.WriteLine("Pesanan kosong, dibatalkan.");
            return;
        }

        pesananMetode_0501[p_0501] = PilihMetodeBayar();
        Console.WriteLine("Pesanan tersimpan.");
        if (Konfirmasi("Cetak struk sekarang?")) CetakStruk(p_0501);
    }

    static void EditorPesanan(int p_0501)
    {
        int pilih_0501 = -1;
        while (pilih_0501 != 0)
        {
            TampilItem(p_0501);
            Console.WriteLine("\n1. Tambah item");
            Console.WriteLine("2. Ubah jumlah item");
            Console.WriteLine("3. Hapus item");
            Console.WriteLine("4. Ubah nama pelanggan");
            Console.WriteLine("5. Lihat / cari / filter menu");
            Console.WriteLine("6. Ubah metode pembayaran");
            Console.WriteLine("0. Selesai");
            pilih_0501 = BacaAngka("Pilih: ", 0, 6);

            try
            {
                if      (pilih_0501 == 1) TambahItem(p_0501);
                else if (pilih_0501 == 2) UbahQtyItem(p_0501);
                else if (pilih_0501 == 3) HapusItem(p_0501);
                else if (pilih_0501 == 4) pesananPelanggan_0501[p_0501] = BacaTeks("Nama pelanggan baru: ");
                else if (pilih_0501 == 5) LihatMenuLengkap();
                else if (pilih_0501 == 6) pesananMetode_0501[p_0501] = PilihMetodeBayar();
            }
            catch (Exception ex) { Console.WriteLine("Terjadi kesalahan: " + ex.Message); }
        }
    }

    static void TambahItem(int p_0501)
    {
        TampilMenu();
        int nomor_0501 = BacaAngka("Nomor menu (0 = batal): ", 0, jumlahMenu_0501);
        if (nomor_0501 == 0) return;
        int m_0501   = nomor_0501 - 1;
        int qty_0501 = BacaAngka("Jumlah: ", 1, 99);

        for (int j_0501 = 0; j_0501 < pesananJumlahItem_0501[p_0501]; j_0501++)
        {
            if (itemNama_0501[p_0501, j_0501] == menuNama_0501[m_0501])
            {
                itemQty_0501[p_0501, j_0501] += qty_0501;
                return;
            }
        }

        int baru_0501 = pesananJumlahItem_0501[p_0501];
        if (baru_0501 >= 20) throw new Exception("Item dalam satu pesanan maksimal 20.");

        itemNama_0501 [p_0501, baru_0501] = menuNama_0501[m_0501];
        itemHarga_0501[p_0501, baru_0501] = menuHarga_0501[m_0501];
        itemQty_0501  [p_0501, baru_0501] = qty_0501;
        pesananJumlahItem_0501[p_0501]++;
    }

    static void UbahQtyItem(int p_0501)
    {
        if (pesananJumlahItem_0501[p_0501] == 0) throw new Exception("Belum ada item.");
        int nomor_0501 = BacaAngka("Nomor item (0 = batal): ", 0, pesananJumlahItem_0501[p_0501]);
        if (nomor_0501 == 0) return;
        itemQty_0501[p_0501, nomor_0501 - 1] = BacaAngka("Jumlah baru: ", 1, 99);
    }

    static void HapusItem(int p_0501)
    {
        if (pesananJumlahItem_0501[p_0501] == 0) throw new Exception("Belum ada item.");
        int nomor_0501 = BacaAngka("Nomor item (0 = batal): ", 0, pesananJumlahItem_0501[p_0501]);
        if (nomor_0501 == 0) return;

        for (int j_0501 = nomor_0501 - 1; j_0501 < pesananJumlahItem_0501[p_0501] - 1; j_0501++)
        {
            itemNama_0501 [p_0501, j_0501] = itemNama_0501 [p_0501, j_0501 + 1];
            itemHarga_0501[p_0501, j_0501] = itemHarga_0501[p_0501, j_0501 + 1];
            itemQty_0501  [p_0501, j_0501] = itemQty_0501  [p_0501, j_0501 + 1];
        }
        pesananJumlahItem_0501[p_0501]--;
    }

    static void DaftarPesanan()
    {
        Console.WriteLine("\n--- DAFTAR PESANAN ---");
        if (jumlahPesanan_0501 == 0) { Console.WriteLine("Belum ada pesanan."); return; }
        for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++) CetakBarisPesanan(i_0501);
    }

    static void CariPesanan()
    {
        Console.WriteLine("1. Cari berdasarkan nomor");
        Console.WriteLine("2. Cari berdasarkan nama pelanggan");
        int pilih_0501 = BacaAngka("Pilih (0 = kembali): ", 0, 2);
        int ketemu_0501 = 0;

        if (pilih_0501 == 1)
        {
            int nomor_0501 = BacaAngka("Nomor pesanan: ", 1, 1_000_000);
            int i_0501 = CariIndexPesanan(nomor_0501);
            if (i_0501 >= 0) { CetakBarisPesanan(i_0501); ketemu_0501++; }
        }
        else if (pilih_0501 == 2)
        {
            string kata_0501 = BacaTeks("Nama pelanggan: ").ToLower();
            for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++)
            {
                if (pesananPelanggan_0501[i_0501].ToLower().Contains(kata_0501))
                {
                    CetakBarisPesanan(i_0501);
                    ketemu_0501++;
                }
            }
        }
        else return;
        if (ketemu_0501 == 0) Console.WriteLine("Pesanan tidak ditemukan.");
    }

    static void FilterPesanan()
    {
        Console.WriteLine("1. Filter berdasarkan tanggal");
        Console.WriteLine("2. Filter berdasarkan total minimal");
        int pilih_0501 = BacaAngka("Pilih (0 = kembali): ", 0, 2);
        int ketemu_0501 = 0;

        if (pilih_0501 == 1)
        {
            Console.Write("Tanggal (yyyy-MM-dd): ");
            string tanggal_0501 = Console.ReadLine()!.Trim();
            try { DateTime.ParseExact(tanggal_0501, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
            catch (FormatException) { Console.WriteLine("Error: format tanggal salah! Contoh: 2026-12-01"); return; }

            for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++)
            {
                if (pesananTanggal_0501[i_0501].StartsWith(tanggal_0501))
                {
                    CetakBarisPesanan(i_0501);
                    ketemu_0501++;
                }
            }
        }
        else if (pilih_0501 == 2)
        {
            int minimal_0501 = BacaAngka("Total minimal: ", 1, 100_000_000);
            for (int i_0501 = 0; i_0501 < jumlahPesanan_0501; i_0501++)
            {
                if (HitungTotal(i_0501) >= minimal_0501)
                {
                    CetakBarisPesanan(i_0501);
                    ketemu_0501++;
                }
            }
        }
        else return;
        if (ketemu_0501 == 0) Console.WriteLine("Pesanan tidak ditemukan.");
    }

    static void UbahPesanan()
    {
        DaftarPesanan();
        if (jumlahPesanan_0501 == 0) return;
        int nomor_0501 = BacaAngka("Nomor pesanan yang diubah (0 = batal): ", 0, 1_000_000);
        if (nomor_0501 == 0) return;

        int i_0501 = CariIndexPesanan(nomor_0501);
        if (i_0501 < 0) throw new Exception("Nomor pesanan tidak ditemukan.");

        EditorPesanan(i_0501);
        Console.WriteLine("Pesanan berhasil diperbarui.");
    }

    static void HapusDataPesanan(int hapus_0501)
    {
        for (int i_0501 = hapus_0501; i_0501 < jumlahPesanan_0501 - 1; i_0501++)
        {
            pesananNo_0501[i_0501]         = pesananNo_0501[i_0501 + 1];
            pesananPelanggan_0501[i_0501]  = pesananPelanggan_0501[i_0501 + 1];
            pesananKasir_0501[i_0501]      = pesananKasir_0501[i_0501 + 1];
            pesananTanggal_0501[i_0501]    = pesananTanggal_0501[i_0501 + 1];
            pesananMetode_0501[i_0501]     = pesananMetode_0501[i_0501 + 1];
            pesananJumlahItem_0501[i_0501] = pesananJumlahItem_0501[i_0501 + 1];

            for (int j_0501 = 0; j_0501 < 20; j_0501++)
            {
                itemNama_0501 [i_0501, j_0501] = itemNama_0501 [i_0501 + 1, j_0501];
                itemHarga_0501[i_0501, j_0501] = itemHarga_0501[i_0501 + 1, j_0501];
                itemQty_0501  [i_0501, j_0501] = itemQty_0501  [i_0501 + 1, j_0501];
            }
        }
        jumlahPesanan_0501--;
    }

    static void HapusPesanan()
    {
        DaftarPesanan();
        if (jumlahPesanan_0501 == 0) return;
        int nomor_0501 = BacaAngka("Nomor pesanan yang dihapus (0 = batal): ", 0, 1_000_000);
        if (nomor_0501 == 0) return;

        int i_0501 = CariIndexPesanan(nomor_0501);
        if (i_0501 < 0) throw new Exception("Nomor pesanan tidak ditemukan.");

        if (Konfirmasi("Yakin hapus pesanan #" + nomor_0501 + "?"))
        {
            HapusDataPesanan(i_0501);
            Console.WriteLine("Pesanan berhasil dihapus.");
        }
    }

    // ============================================================
    // [CETAK STRUK & PRINTER]
    // ============================================================
    static void CetakStrukPilihan()
    {
        DaftarPesanan();
        if (jumlahPesanan_0501 == 0) return;
        int nomor_0501 = BacaAngka("Nomor pesanan (0 = batal): ", 0, 1_000_000);
        if (nomor_0501 == 0) return;

        int i_0501 = CariIndexPesanan(nomor_0501);
        if (i_0501 < 0) throw new Exception("Nomor pesanan tidak ditemukan.");
        CetakStruk(i_0501);
    }

    static void CetakStruk(int p_0501)
    {
        string garis_0501 = new string('=', 32);
        string struk_0501 = "      TANGAN NAJWA\n";
        struk_0501 += "    Struk Pembelian\n";
        struk_0501 += garis_0501 + "\n";
        struk_0501 += "No       : #" + pesananNo_0501[p_0501] + "\n";
        struk_0501 += "Tanggal  : " + pesananTanggal_0501[p_0501] + "\n";
        struk_0501 += "Kasir    : " + pesananKasir_0501[p_0501] + "\n";
        struk_0501 += "Pelanggan: " + pesananPelanggan_0501[p_0501] + "\n";
        struk_0501 += garis_0501 + "\n";

        for (int j_0501 = 0; j_0501 < pesananJumlahItem_0501[p_0501]; j_0501++)
        {
            int subtotal_0501 = itemHarga_0501[p_0501, j_0501] * itemQty_0501[p_0501, j_0501];
            struk_0501 += itemNama_0501[p_0501, j_0501] + "\n";
            struk_0501 += "  " + itemQty_0501[p_0501, j_0501]
                       + " x " + Rp(itemHarga_0501[p_0501, j_0501])
                       + "  = " + Rp(subtotal_0501) + "\n";
        }

        struk_0501 += garis_0501 + "\n";
        struk_0501 += "TOTAL : " + Rp(HitungTotal(p_0501)) + "\n";
        struk_0501 += "Bayar : " + pesananMetode_0501[p_0501] + "\n";
        struk_0501 += garis_0501 + "\n";
        struk_0501 += "    Terima kasih!\n\n\n";

        Console.WriteLine("\n" + struk_0501);

        try
        {
            string namaFile_0501 = "struk_" + pesananNo_0501[p_0501] + ".txt";
            File.WriteAllText(namaFile_0501, struk_0501);
            Console.WriteLine("Struk disimpan ke file: " + namaFile_0501);
        }
        catch (IOException) { Console.WriteLine("Struk gagal disimpan ke file."); }
        catch (UnauthorizedAccessException) { Console.WriteLine("Tidak punya izin menulis file struk."); }

        // Panggil Fungsi Cetak ke Hardware
        CetakKePrinter(printerPort_0501, struk_0501);
    }

    static void CetakKePrinter(string namaPort_0501, string teksStruk_0501)
    {
        Console.WriteLine("Mencoba mencetak ke printer di port " + namaPort_0501 + "...");
        using (SerialPort serialPort_0501 = new SerialPort(namaPort_0501, 115200, Parity.None, 8, StopBits.One))
        {
            try
            {
                serialPort_0501.Open();
                // Inisialisasi Printer
                serialPort_0501.Write(new byte[] { 0x1B, 0x40 }, 0, 2);

                // Gunakan encoding PC850
                Encoding printerEncoding_0501 = Encoding.GetEncoding(850);
                byte[] dataTeks_0501 = printerEncoding_0501.GetBytes(teksStruk_0501);
                serialPort_0501.Write(dataTeks_0501, 0, dataTeks_0501.Length);

                // Feed kertas
                serialPort_0501.Write(new byte[] { 0x0A, 0x0A, 0x0A }, 0, 3); 

                Console.WriteLine(">>> STRUK BERHASIL DICETAK KE PRINTER! <<<");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine(">>> GAGAL: Port " + namaPort_0501 + " sedang dipakai aplikasi lain. <<<");
            }
            catch (IOException ex)
            {
                Console.WriteLine(">>> GAGAL: Pastikan printer menyala dan kabel terhubung. (" + ex.Message + ") <<<");
            }
            catch (Exception ex)
            {
                Console.WriteLine(">>> GAGAL MENCETAK: " + ex.Message + " <<<");
            }
        }
    }
}