namespace SprinterDNS.API.Providers;

public class DnsProviderOptions
{
    public string Region { get; set; } = "cn-hangzhou";
    public string Provider { get; set; }
    public string AccessKey { get; set; }
    public string AccessSecret { get; set; }
}