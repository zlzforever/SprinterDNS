using System.Security.Cryptography;
using System.Text;

namespace SprinterDNS.API;

public static class Utils
{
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
                return string.Empty;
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