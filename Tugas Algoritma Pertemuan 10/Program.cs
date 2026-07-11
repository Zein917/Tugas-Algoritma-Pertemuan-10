using System;
using System.Collections.Generic;

namespace RancanganPolimorfik
{
    public abstract class Hewan
    {
        public string? Nama { get; set; }
        public string? Jenis { get; set; }

        public Hewan(string nama, string jenis)
        {
            Nama = nama;
            Jenis = jenis;
        }

        public abstract void Beraksi();
    }

    public abstract class HewanMamalia : Hewan { public HewanMamalia(string nama) : base(nama, "Mamalia") {} }
    public abstract class HewanBurung : Hewan { public HewanBurung(string nama) : base(nama, "Burung") {} }
    public abstract class HewanReptil : Hewan { public HewanReptil(string nama) : base(nama, "Reptil") {} }
    public abstract class HewanLainnya : Hewan { public HewanLainnya(string nama, string subJenis) : base(nama, subJenis) {} }

    public class MamaliaSpesifik : HewanMamalia
    {
        public MamaliaSpesifik(string nama) : base(nama) { }
        public override void Beraksi() => Console.WriteLine($"[{Jenis?.ToUpper()}] {Nama} berburu dengan kekuatan dan kecepatan di daratan");
    }

    public class BurungSpesifik : HewanBurung
    {
        public BurungSpesifik(string nama) : base(nama) { }
        public override void Beraksi() => Console.WriteLine($"[{Jenis?.ToUpper()}] {Nama} terbang tinggi mengintai mangsa dari udara");
    }

    public class ReptilSpesifik : HewanReptil
    {
        public ReptilSpesifik(string nama) : base(nama) { }
        public override void Beraksi() => Console.WriteLine($"[{Jenis?.ToUpper()}] {Nama} menerkam mangsa secara diam-diam dan mematikan");
    }

    public class LainnyaSpesifik : HewanLainnya
    {
        public LainnyaSpesifik(string nama, string subJenis) : base(nama, subJenis) { }
        public override void Beraksi() => Console.WriteLine($"[{Jenis?.ToUpper()}] {Nama} beradaptasi dan bertahan hidup di habitatnya");
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Hewan> koleksiHewan = new List<Hewan>();

            Console.WriteLine("    SIAPKAN KOLEKSI HEWANMU    ");

            for (int slot = 1; slot <= 4; slot++)
            {
                Console.WriteLine($"\n>>> PILIHAN SLOT {slot} <<<");
                bool inputValid = false;

                if (slot == 1 || slot == 2)
                {
                    Console.WriteLine("1. Tipe Mamalia");
                    Console.WriteLine("2. Tipe Burung");
                    Console.Write("Pilih Tipe hewan (1/2): ");
                    string? jenisHewan = Console.ReadLine();
                    Console.WriteLine();

                    if (jenisHewan == "1")
                    {
                        Console.WriteLine("--- PILIHAN HEWAN MAMALIA ---");
                        Console.WriteLine("1. Singa (predator dengan kekuatan besar dan raungan yang menggetarkan)");
                        Console.WriteLine("2. Serigala (pemburu cerdas yang bergerak dengan kawanan)");
                        Console.WriteLine("3. Beruang (bertubuh besar dengan cakar yang sangat kuat)");
                        Console.Write("Pilih Tipe mamalia (1/2/3): ");
                        string? tipe = Console.ReadLine();

                        if (tipe == "1") { koleksiHewan.Add(new MamaliaSpesifik("Singa")); inputValid = true; }
                        else if (tipe == "2") { koleksiHewan.Add(new MamaliaSpesifik("Serigala")); inputValid = true; }
                        else if (tipe == "3") { koleksiHewan.Add(new MamaliaSpesifik("Beruang")); inputValid = true; }
                    }
                    else if (jenisHewan == "2")
                    {
                        Console.WriteLine("--- PILIHAN HEWAN BURUNG ---");
                        Console.WriteLine("1. Elang (pemburu udara dengan penglihatan tajam)");
                        Console.WriteLine("2. Rajawali (terbang tinggi dan menukik cepat ke arah mangsa)");
                        Console.WriteLine("3. Burung Hantu (berburu diam-diam di malam hari)");
                        Console.Write("Pilih Tipe burung (1/2/3): ");
                        string? tipe = Console.ReadLine();

                        if (tipe == "1") { koleksiHewan.Add(new BurungSpesifik("Elang")); inputValid = true; }
                        else if (tipe == "2") { koleksiHewan.Add(new BurungSpesifik("Rajawali")); inputValid = true; }
                        else if (tipe == "3") { koleksiHewan.Add(new BurungSpesifik("Burung Hantu")); inputValid = true; }
                    }
                }
                else if (slot == 3)
                {
                    Console.WriteLine("1. Hewan Reptil");
                    Console.WriteLine("2. Hewan Amfibi");
                    Console.Write("Pilih Tipe hewan (1/2): ");
                    string? jenisHewan = Console.ReadLine();
                    Console.WriteLine();

                    if (jenisHewan == "1")
                    {
                        Console.WriteLine("--- PILIHAN HEWAN REPTIL ---");
                        Console.WriteLine("1. Ular (menerkam dengan bisa yang mematikan)");
                        Console.WriteLine("2. Buaya (predator air dengan gigitan sangat kuat)");
                        Console.Write("Pilih Tipe reptil (1/2): ");
                        string? tipeReptil = Console.ReadLine();

                        if (tipeReptil == "1") { koleksiHewan.Add(new ReptilSpesifik("Ular")); inputValid = true; }
                        else if (tipeReptil == "2") { koleksiHewan.Add(new ReptilSpesifik("Buaya")); inputValid = true; }
                    }
                    else if (jenisHewan == "2")
                    {
                        Console.WriteLine("--- PILIHAN HEWAN AMFIBI ---");
                        Console.WriteLine("1. Katak (melompat lincah antara air dan daratan)");
                        Console.WriteLine("2. Salamander (mampu beregenerasi dan hidup di dua alam)");
                        Console.Write("Pilih hewan amfibi (1/2): ");
                        string? tipeAmfibi = Console.ReadLine();

                        if (tipeAmfibi == "1") { koleksiHewan.Add(new LainnyaSpesifik("Katak", "Amfibi")); inputValid = true; }
                        else if (tipeAmfibi == "2") { koleksiHewan.Add(new LainnyaSpesifik("Salamander", "Amfibi")); inputValid = true; }
                    }
                }
                else if (slot == 4)
                {
                    Console.WriteLine("1. Serangga");
                    Console.WriteLine("2. Hewan Air");
                    Console.Write("Pilih Tipe hewan (1/2): ");
                    string? jenisHewan = Console.ReadLine();
                    Console.WriteLine();

                    if (jenisHewan == "1")
                    {
                        Console.WriteLine("--- PILIHAN SERANGGA ---");
                        Console.WriteLine("1. Semut (bekerja dalam koloni yang sangat terorganisir)");
                        Console.WriteLine("2. Lebah (menyerbuki bunga dan menyengat saat terancam)");
                        Console.Write("Pilih satu serangga diantara pilihan di atas (1/2): ");
                        string? tipeSerangga = Console.ReadLine();

                        if (tipeSerangga == "1") { koleksiHewan.Add(new LainnyaSpesifik("Semut", "Serangga")); inputValid = true; }
                        else if (tipeSerangga == "2") { koleksiHewan.Add(new LainnyaSpesifik("Lebah", "Serangga")); inputValid = true; }
                    }
                    else if (jenisHewan == "2")
                    {
                        Console.WriteLine("--- PILIHAN HEWAN AIR ---");
                        Console.WriteLine("1. Hiu (predator laut yang ditakuti)");
                        Console.WriteLine("2. Paus (mamalia laut terbesar di dunia)");
                        Console.Write("Pilih Tipe hewan air (1/2): ");
                        string? tipeAir = Console.ReadLine();

                        if (tipeAir == "1") { koleksiHewan.Add(new LainnyaSpesifik("Hiu", "Hewan Air")); inputValid = true; }
                        else if (tipeAir == "2") { koleksiHewan.Add(new LainnyaSpesifik("Paus", "Hewan Air")); inputValid = true; }
                    }
                }

                if (!inputValid)
                {
                    Console.WriteLine("Pilihan salah! Silakan ulangi untuk slot ini.");
                    slot--;
                }
                Console.WriteLine("--------------------------------------------------");
            }

            if (koleksiHewan.Count > 0)
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine("kamu telah memilih hewan-hewan berikut:");
                foreach (var hewan in koleksiHewan)
                {
                    Console.WriteLine($"- {hewan.Nama}");
                }
                Console.WriteLine("==================================================");

                foreach (Hewan hewan in koleksiHewan)
                {
                    hewan.Beraksi();
                }
            }

            Console.ReadLine();
        }
    }
}