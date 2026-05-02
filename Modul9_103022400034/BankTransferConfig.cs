using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
namespace Modul9_103022400034;

public class BankTransferConfig
{
    public Config config;
    public const string filePath="bank_transfer_config.json";
    public BankTransferConfig()
    {
        try
        {
            ReadConfigFile();
        } 
        catch (Exception)
        {
            setDefault();
            WriteConfigFile();
        }
    }
    public void ReadConfigFile()
    {
        string jsonString=File.ReadAllText(filePath);
        config = JsonSerializer.Deserialize<Config>(jsonString);
    }
    public void WriteConfigFile()
    {
        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(config, options);
        File.WriteAllText(filePath, jsonString );
    }
    public void setDefault()
    {
        config = new Config();

    }
}
