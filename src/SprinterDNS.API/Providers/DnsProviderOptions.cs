namespace SprinterDNS.API.Providers;

public class DnsProviderOptions
{
    public string Region { get; set; } = "cn-hangzhou";
    public required string Provider { get; set; }
    public required string AccessKey { get; set; }
    public required string AccessSecret { get; set; }
}