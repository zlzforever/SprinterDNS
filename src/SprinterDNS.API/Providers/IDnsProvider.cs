namespace SprinterDNS.API.Providers;

public interface IDnsProvider
{
    List<SubDomainRecord> GetList(DnsProviderOptions options, string domain, string type);

    bool AddRecord(DnsProviderOptions options, long priority, long ttl, string type, string value,
        string rr,
        string domainName);

    bool UpdateRecord(DnsProviderOptions options, long priority, long ttl, string type, string value, string rr,
        string recordId);
}