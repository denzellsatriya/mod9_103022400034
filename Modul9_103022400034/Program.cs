using System;
using System.Numerics;
using Modul9_103022400034; 
class Program
{
    static void Main(string[] args)
    {
        BankTransferConfig bankTransferConfig = new BankTransferConfig();
        double uangTransfer = 0;
        double biayaTransfer = 0;
        if (bankTransferConfig.config.lang == "en")
        {
            Console.Write("Please insert the amount of money to transfer:");
            uangTransfer=Convert.ToDouble(Console.ReadLine());
        }
        else
        {
            Console.Write("“Masukkan jumlah uang yang akan ditransfer:");
            uangTransfer = Convert.ToDouble(Console.ReadLine());
        }
        if (uangTransfer <= bankTransferConfig.config.transfer.threshold)
        {
            biayaTransfer = bankTransferConfig.config.transfer.low_fee;
            Console.WriteLine("Niaya tramsfer : " + biayaTransfer);
        }
        else
        {
            biayaTransfer = bankTransferConfig.config.transfer.high_fee;
            Console.WriteLine("Niaya tramsfer : " + biayaTransfer);
        }
        double tot = uangTransfer + biayaTransfer;
        if(bankTransferConfig.config.lang == "en")
        {
            Console.WriteLine("Total amount = " + tot);
        }
        else
        {
            Console.WriteLine("Total biaya = " + tot);
        }

    }
}