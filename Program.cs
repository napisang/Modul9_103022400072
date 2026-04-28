using Modul9_103022400072;
using System.Collections.Generic;
using System.Numerics;

namespace Modul9_103022400072
{
    class program
    {
        static void Main(string[] args)
        {
            BanktransferConfig BTC = new BanktransferConfig();

            Console.WriteLine("=== sistem perbankan ===");
            if (BTC.config.lang == "en")
            {
                Console.WriteLine("Please insert the amount of money to transfer: ");
            }
            else if (BTC.config.lang == "id")
            {
                Console.WriteLine("Masukkan jumlah uang yang akan ditransfer: ");
            }
            int harga = (int)Convert.ToDouble(Console.ReadLine());
            int totalbiaya = 0;

            if (harga <= BTC.config.transfer.threshold)
            {
                totalbiaya = BTC.config.transfer.low_fee + harga;
                if (BTC.config.lang == "en")
                {
                    Console.WriteLine($"transfer fee {BTC.config.transfer.low_fee} & {totalbiaya}");
                }
            }
            else if (harga > BTC.config.transfer.threshold)
            {
                totalbiaya = BTC.config.transfer.high_fee + harga;
            }
            if (BTC.config.lang == "en") 
            {
                Console.WriteLine($"transfer fee{totalbiaya}");
            }
        }          
    }
}

