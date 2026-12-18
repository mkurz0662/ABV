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
    public string Spooltype { get; set; }

    [JsonPropertyName("doctype")]
    public string Doctype { get; set; }

    [JsonPropertyName("docclass")]
    public string Docclass { get; set; }

    [JsonPropertyName("prodtype")]
    public string Prodtype { get; set; }

    [JsonPropertyName("mandant")]
    public string Mandant { get; set; }

    [JsonPropertyName("provider")]
    public string Provider { get; set; }

    [JsonPropertyName("iscutsheet")]
    public bool Iscutsheet { get; set; }

    [JsonPropertyName("usecostunit")]
    public bool Usecostunit { get; set; }

    [JsonPropertyName("enveloping")]
    public bool Enveloping { get; set; }

    [JsonPropertyName("estamping")]
    public bool Estamping { get; set; }

    [JsonPropertyName("closeenvelope")]
    public bool Closeenvelope { get; set; }

    [JsonPropertyName("targetprinter")]
    public string TargetPrinter { get; set; }
}

public class Toolkitconfig
{
    [JsonPropertyName("makecontainer")]
    public bool MakeContainer { get; set; }
    [JsonPropertyName("infiletype")]
    public string Infiletype { get; set; }

    [JsonPropertyName("outfiletype")]
    public string Outfiletype { get; set; }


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