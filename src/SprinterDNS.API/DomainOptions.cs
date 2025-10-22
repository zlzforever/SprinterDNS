using SprinterDNS.API.Providers;

namespace SprinterDNS.API;

public class DomainOptions
{
    public Dictionary<string, DnsProviderOptions> Domains { get; set; } = new();
}