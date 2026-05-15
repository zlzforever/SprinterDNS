using SprinterDNS.API.Providers.Aliyun;

namespace SprinterDNS.API.Providers;

public class DnsProviderFactory(IServiceProvider serviceProvider)
{
    public IDnsProvider Create(string provider)
    {
        return provider switch
        {
            "aliyun" => serviceProvider.GetRequiredService<AliyunDnsProvider>(),
            _ => throw new NotSupportedException($"DNS provider '{provider}' is not supported")
        };
    }
}