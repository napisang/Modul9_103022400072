using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Modul9_103022400072
{
   
    internal class BankConfig
    {
       public string lang {  get; set; }
       public int transfer { get; set; }     
       public int methods { get; set; }
       

    }
    public class transfer
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }

        public transfer (int threshold, int low_fee, int high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }

    public class Confirmation
    {
        
        public string en { get; set; }
        public string id { get; set; }
        public Confirmation(string en, string id)
        {
            this.en = en;
            this.id = id;
        }
    }

    internal class BanktransferConfig
    {
        public BankConfig config;
        public const string filePath = "bank_transfer_config.com";
        public BanktransferConfig()
        {
            ReadConfigFile();
        }
        private void ReadConfigFile() 
        {
            string jsonstring = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<BankConfig>(jsonstring);

        }
        private void WriteNewConfigFile()
          
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true,
            };
            string jsonstring = JsonSerializer.Serialize(config, options);
            File.WriteAllText(filePath, jsonstring);
        }
        public void setDefault()
        {
            config = new BankConfig();
            config.lang = "en";
            transfer transfer = new transfer(25000000, 6500, 15000);
            Confirmation confirmation = new Confirmation("yes", "ya");
        }
    }
}
