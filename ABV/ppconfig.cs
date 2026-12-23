using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Text.Json;

namespace ABV;

public class Ppconfig
    {
       [JsonPropertyName("globaldata")]
        public Globaldata Globaldata { get; set; }

    [JsonPropertyName("sdidata")]
    public Sdidata Sdidata { get; set; }

    [JsonPropertyName("toolkitconfig")]
    public Toolkitconfig Toolkitconfig { get; set; }
}


public class Globaldata
{

}

public class Sdidata
{
    [JsonPropertyName("filetype")]
    public string Filetype { get; set; }

    [JsonPropertyName("spooltype")]
    public string Spooltype { get; set; } = string.Empty;

    [JsonPropertyName("doctype")]
    public string Doctype { get; set; } = string.Empty;

    [JsonPropertyName("docclass")]
    public string Docclass { get; set; }  = string.Empty;

    [JsonPropertyName("prodtype")] public string Prodtype { get; set; } = "PROD";

    [JsonPropertyName("mandant")]
    public string Mandant { get; set; } = string.Empty;

    [JsonPropertyName("provider")] public string Provider { get; set; } = "DPAG";

    [JsonPropertyName("iscutsheet")]
    public bool Iscutsheet { get; set; }= false;

    [JsonPropertyName("usecostunit")]
    public bool Usecostunit { get; set; } = false;

    [JsonPropertyName("enveloping")]
    public bool Enveloping { get; set; } = true;

    [JsonPropertyName("estamping")]
    public bool Estamping { get; set; }  = true;

    [JsonPropertyName("closeenvelope")] public bool Closeenvelope { get; set; } = true;

    [JsonPropertyName("targetprinter")] public string TargetPrinter { get; set; } = string.Empty;
}

public class Toolkitconfig
{
    [JsonPropertyName("makecontainer")]
    public bool MakeContainer { get; set; } = false;
    [JsonPropertyName("infiletype")]
    public string Infiletype { get; set; } = string.Empty;

    [JsonPropertyName("outfiletype")] public string Outfiletype { get; set; } = "AFP";


}
public static class LoadPpConfig
{


    public static Ppconfig loadconfig(string configfile)
    {
        string jsontext = File.ReadAllText(configfile);
        Ppconfig ppConfig = JsonSerializer.Deserialize<Ppconfig>(jsontext);
        return ppConfig;
    }
}