using System.Diagnostics.CodeAnalysis;
using SprinterDNS.API.Providers;

namespace SprinterDNS.API;

[SuppressMessage("ReSharper", "CollectionNeverUpdated.Global")]
public class DomainOptions
{
    public Dictionary<string, DnsProviderOptions> Domains { get; set; } = new();
}