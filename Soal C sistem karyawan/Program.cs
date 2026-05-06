
using System;
using System.Collections.Generic;

namespace SistemKaryawan
{
    // a. Kelas Karyawan
    public class Karyawan
    {
        public string nama { get; set; }
        public double gaji { get; set; }

        public Karyawan(string nama, double gaji)
        {
            this.nama = nama;
            this.gaji = gaji;
        }

        // 3a. Kerja()
        public virtual void Kerja()
        {
            Console.WriteLine($"{nama} sedang bekerja.");
        }

        // 3b. InfoKaryawan()
        public virtual void InfoKaryawan()
        {
            Console.WriteLine($"Nama: {nama}, Gaji Utama: {gaji}");
        }
    }

    // b. Kelas Tetap
    public class Tetap : Karyawan
    {
        public double tunjangan { get; set; }

        public Tetap(string nama, double gaji, double tunjangan) : base(nama, gaji)
        {
            this.tunjangan = tunjangan;
        }

        public double HitungGajiTotal()
        {
            return gaji + tunjangan;
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} bekerja sebagai Karyawan Tetap.");
        }

        public override void InfoKaryawan()
        {
            base.InfoKaryawan();
            Console.WriteLine($"Tunjangan: {tunjangan}, Gaji Total: {HitungGajiTotal()}");
        }
    }

    // c. Kelas Kontrak
    public class Kontrak : Karyawan
    {
        public int durasi { get; set; }

        public Kontrak(string nama, double gaji, int durasi) : base(nama, gaji)
        {
            this.durasi = durasi;
        }

        public void CekKontrak()
        {
            Console.WriteLine($"{nama} memiliki durasi kontrak tersisa: {durasi} bulan.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} bekerja berdasarkan kontrak.");
        }

        public override void InfoKaryawan()
        {
            base.InfoKaryawan();
            Console.WriteLine($"Durasi Kontrak: {durasi} bulan");
        }
    }

    // d. Kelas Manager
    public class Manager : Tetap
    {
        public Manager(string nama, double gaji, double tunjangan) : base(nama, gaji, tunjangan) { }

        public void Memimpin()
        {
            Console.WriteLine($"{nama} sedang memimpin tim.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} merencanakan strategi dan mengawasi pekerjaan.");
        }
    }

    public class Staff : Tetap
    {
        public Staff(string nama, double gaji, double tunjangan) : base(nama, gaji, tunjangan) { }

        public void KerjakanTugas()
        {
            Console.WriteLine($"{nama} sedang mengerjakan tugas operasional.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} melaksanakan tugas yang diberikan oleh manajer.");
        }
    }

    // e. Kelas Magang
    public class Magang : Kontrak
    {
        public Magang(string nama, double gaji, int durasi) : base(nama, gaji, durasi) { }

        public void Belajar()
        {
            Console.WriteLine($"{nama} sedang mempelajari proses kerja di perusahaan.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} membantu mengerjakan tugas sekaligus belajar.");
        }
    }

    public class Freelancer : Kontrak
    {
        public Freelancer(string nama, double gaji, int durasi) : base(nama, gaji, durasi) { }

        public void AmbilProyek()
        {
            Console.WriteLine($"{nama} mengambil proyek baru.");
        }

        public override void Kerja()
        {
            Console.WriteLine($"{nama} bekerja mengerjakan proyek yang diambil dengan sistem remote.");
        }
    }

    // f. Kelas Perusahaan
    public class Perusahaan
    {
        public List<Karyawan> daftarKaryawan { get; set; } = new List<Karyawan>();

        public void TambahKaryawan(Karyawan karyawan)
        {
            daftarKaryawan.Add(karyawan);
            Console.WriteLine($"{karyawan.nama} berhasil ditambahkan ke dalam perusahaan.");
        }

        public void DaftarKaryawan()
        {
            Console.WriteLine("\n--- Daftar Karyawan Perusahaan ---");
            foreach (var k in daftarKaryawan)
            {
                k.InfoKaryawan();
                Console.WriteLine("----------------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 6a. Buat objek perusahaan
            Perusahaan perusahaan = new Perusahaan();

            // 6b. Buat beberapa objek karyawan
            Manager mgrObj = new Manager("Revaldo", 15000000, 5000000);
            Staff staffObj = new Staff("Kaloka", 7000000, 1500000);
            Magang mgngObj = new Magang("Setyra", 2000000, 3);
            Freelancer freelncObj = new Freelancer("Prabowo", 5000000, 6);

            Console.WriteLine("--- Proses Penambahan Karyawan ---");
            // 6c. Tambahkan ke perusahaan
            perusahaan.TambahKaryawan(mgrObj);
            perusahaan.TambahKaryawan(staffObj);
            perusahaan.TambahKaryawan(mgngObj);
            perusahaan.TambahKaryawan(freelncObj);

            // 6d. Tampilkan semua data
            perusahaan.DaftarKaryawan();

            // 6e & 6f. Demonstrasikan polymorphism & method khusus
            Console.WriteLine("\n--- Demonstrasi Polymorphism & Panggilan Method Khusus ---");
            foreach (var k in perusahaan.daftarKaryawan)
            {
                // Polymorphism: memanggil method override
                k.Kerja(); 

                // Pemanggilan method khusus di setiap kelas
                if (k is Manager m)
                {
                    m.Memimpin();
                }
                else if (k is Staff s)
                {
                    s.KerjakanTugas();
                }
                else if (k is Magang mg)
                {
                    mg.Belajar();
                }
                else if (k is Freelancer f)
                {
                    f.AmbilProyek();
                }

                if (k is Kontrak kontrak)
                {
                    kontrak.CekKontrak();
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
