using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_elemanli_bir_dizinin_elemanlari_toplami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int[] sayidizisi = new int[3];
                int sonuc = 0;
                string metin = "";

                for(int i =0; i < sayidizisi.Length; i++)
                {
                    Console.Write("Dizinin {0}. elemanını giriniz : ", i + 1);
                    sayidizisi[i] = Convert.ToInt32(Console.ReadLine());
                    sonuc += sayidizisi[i];
                    metin += Convert.ToString(sayidizisi[i]) + "-";
                }

                Console.WriteLine("Girilen {0} sayılarının toplamı {1} eder", metin.Trim('-'), sonuc);
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA : {0}", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
