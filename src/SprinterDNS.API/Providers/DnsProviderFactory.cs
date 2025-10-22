using SprinterDNS.API.Providers.Aliyun;

namespace SprinterDNS.API.Providers;

public class DnsProviderFactory(IServiceProvider serviceProvider)
{
    public IDnsProvider Create(string provider)
    {
        return provider switch
        {
            "aliyun" => serviceProvider.GetRequiredService<AliyunDnsProvider>(),
            _ => null
        };
    }
}