using System.Security.Cryptography;
using System.Text;

namespace SprinterDNS.API;

public static class Utils
{
    // public static SubDomainRecord ParseDomain(string hostname)
    // {
    //     var pieces = hostname.Split(".");
    //     if (pieces.Length < 3)
    //     {
    //         return null;
    //     }
    //
    //     var count = pieces.Length - 2;
    //     var rr = string.Join('.', pieces[..count]);
    //     var domain = string.Join('.', pieces[count..]);
    //     return new SubDomainRecord(domain, rr);
    // }

    // public static DomainOptions GetDomainConfig(IMemoryCache memoryCache,
    //     IConfiguration configuration, string domain)
    // {
    //     return memoryCache.GetOrCreate($"DOMAIN_{domain}", (entry =>
    //     {
    //         var domainConfig = configuration.GetSection($"Domains:{domain}").Get<DomainOptions>();
    //         entry.SetValue(domainConfig);
    //         entry.SetSlidingExpiration(TimeSpan.FromMinutes(1));
    //         return domainConfig;
    //     }));
    // }

    public static string GetIp(HttpContext httpContext)
    {
        var ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ip))
        {
            var remoteIpAddress = httpContext.Connection.RemoteIpAddress;
            if (remoteIpAddress != null)
            {
                if (remoteIpAddress.IsIPv6LinkLocal)
                {
                    return "127.0.0.1";
                }

                ip = remoteIpAddress.ToString();
            }
            else
            {
                return null;
            }
        }

        return ip == "::1" ? "127.0.0.1" : ip;
    }

    public static string ComputeSecurityToken(string salt, string domain, string hostname)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes($"{hostname}.{domain}-{salt}"));
        return Convert.ToHexStringLower(bytes);
    }
}