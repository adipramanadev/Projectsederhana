using System.Text.Json.Serialization;

namespace Projectsederhana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //input nama 
            Console.Write("Masukkan nama anda: ");
            string nama = Console.ReadLine();

            //input umur
            Console.Write("Masukkan umur anda: ");
            int umur = int.Parse(Console.ReadLine());

            //tampilkan data 
            Console.WriteLine("\n=== Data Anda ===");
            Console.WriteLine("Nama: " + nama);
            Console.WriteLine("Umur: " + umur + " tahun");

            //percabangan
            if (umur >=18)
            {
                Console.WriteLine("Status: Dewasa");
            }
            else 
            { 
                Console.WriteLine("Status: Anak-anak");
            }

            Console.WriteLine("\nTekan Enter untuk keluar");
            Console.ReadLine();

        }
    }
}
