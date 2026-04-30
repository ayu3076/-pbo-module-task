using System;
using System.Collections.Generic;

namespace SistemKendaraan
{
    // Kelas Kendaraan (Parent)
    public class Kendaraan
    {
        public string Nama;
        public int Kecepatan;
        public Kendaraan(string nama, int kecepatan)
        {
            Nama = nama;
            Kecepatan = kecepatan;
        }
        public virtual void Bergerak()
        {
            Console.WriteLine($"Kendaraan {Nama} bergerak dengan kecepatan {Kecepatan} km/jam");
        }
        public virtual void InfoKendaraan()
        {
            Console.WriteLine($"Nama: {Nama}");
            Console.WriteLine($"Kecepatan: {Kecepatan} km/jam");
        }
    }
    // Child Class Darat
    public class Darat : Kendaraan
    {
        public int JumlahRoda;
        public Darat(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan)
        {
            JumlahRoda = jumlahRoda;
        }
        public void HitungRoda()
        {
            Console.WriteLine($"{Nama} memiliki jumlah roda sebanyak {JumlahRoda} roda.");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{Nama} bergerak di darat dengan kecepatan {Kecepatan} km/jam menggunakan {JumlahRoda} roda.");
        }
        public override void InfoKendaraan()
        {
            Console.WriteLine($"Nama: {Nama}");
            Console.WriteLine($"Kecepatan: {Kecepatan} km/jam");
            Console.WriteLine($"Jumlah Roda: {JumlahRoda}");
        }
    }
    // Child Class Air
    public class Air : Kendaraan
    {
        public string JenisAir;
        public Air(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan)
        {
            JenisAir = jenisAir;
        }
        public void CekKondisiAir()
        {
            Console.WriteLine($"{Nama} beroprasi di air {JenisAir}");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"{Nama} bergerak dengan kecepatan {Kecepatan} km/jam di air {JenisAir}.");
        }
    }
    // class mobil
    public class Mobil : Darat
    {
        public Mobil(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda)
        {

        }
        public void Klakson()
        {
            Console.WriteLine($"Mobil {Nama} membunyikan klakson (Tinnnnn Tinnnnn Tinnnnn)");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Mobil {Nama} adalah kendaraan yang bergerak di darat seperti jalan raya.");
        }
    }
    // class motor
    public class Motor : Darat
    {
        public Motor(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan, jumlahRoda)
        {

        }
        public void GasPol()
        {
            Console.WriteLine($"Motor {Nama} kebut-kebutann ngenggggggggggg!!!!");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Motor {Nama} melaju kebut-kebutann dijalan");
        }
    }
    // class kapal
    public class Kapal : Air
    {
        public Kapal(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir)
        {

        }
        public void Berlayar()
        {
            Console.WriteLine($"Kapal {Nama} sedang berlayar.");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Kapal {Nama} berlayar di Laut.");
        }
    }
    // class perahu
    public class Perahu : Air
    {
        public Perahu(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan, jenisAir)
        {

        }
        public void Dayung()
        {
            Console.WriteLine($"Perahu {Nama} didayung kencanggg.");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Perahu {Nama} bergerak kencang di sungai.");
        }
    }
    // class garasi
    public class Garasi
    {
        private List<Kendaraan> daftarKendaraan = new List<Kendaraan>();
        public void TambahKendaraan(Kendaraan kendaraan)
        {
            daftarKendaraan.Add(kendaraan);
        }
        public void DaftarKendaraan()
        {
            Console.WriteLine($"\n########## DAFTAR KENDARAAN ##########");
            foreach(var k in daftarKendaraan)
            {
                k.InfoKendaraan();
                k.Bergerak();
                Console.WriteLine();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // objek garasi
            Garasi garasi = new Garasi();

            // objek kendaraan
            Mobil mob1 = new Mobil("Mazda", 160, 4);
            Motor mot1 = new Motor("Scoopy", 80, 2);
            Kapal ship = new Kapal("Evergreen", 40, "Laut");
            Perahu getek = new Perahu("Getek", 20, "Sungai");

            // tambah ke garasi
            garasi.TambahKendaraan(mob1);
            garasi.TambahKendaraan(mot1);
            garasi.TambahKendaraan(ship);
            garasi.TambahKendaraan(getek);

            // tampilkan kendaraan yang ada di daftar
            garasi.DaftarKendaraan();

            //polymorphism
            Console.WriteLine($"\n########## POLYMORPHISM ##########");
            List<Kendaraan> poly = new List<Kendaraan>() { mob1, mot1, ship, getek };
            foreach (var k in poly)
            {
                k.Bergerak();
            }
            // method khusus
            Console.WriteLine("\n########## METHOD KHUSUS ##########");
            mob1.Klakson();
            mot1.GasPol();
            ship.Berlayar();
            getek.Dayung();

            //soal 3
            Console.WriteLine("Soal nomor 3");
            mob1.InfoKendaraan();

            //soal 5
            Console.WriteLine("Soal nomor 5");
            Kendaraan km = new Motor("Vario", 100, 2);
            km.Bergerak();
        }
    }
}