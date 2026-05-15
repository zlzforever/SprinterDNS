using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SprinterDNS.API.Providers;

namespace SprinterDNS.API;

public class DnsApiHandlers
{
    public static async Task GetIp([FromServices] IHttpContextAccessor httpContextAccessor,
        [FromServices] ILogger<DnsApiHandlers> logger)
    {
        var context = httpContextAccessor.HttpContext;
        if (context == null)
        {
            logger.LogError("HttpContext is null");
            return;
        }

        var ip = Utils.GetIp(context);
        if (string.IsNullOrEmpty(ip))
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("unable to determine IP");
            logger.LogError("{Url}, IP is null or empty", context.Request.GetDisplayUrl());
            return;
        }

        logger.LogInformation("{Url}, query ip info", context.Request.GetDisplayUrl());
        context.Response.StatusCode = 200;
        await context.Response.WriteAsync(ip, Encoding.UTF8);
    }

    public static async Task GetInfo([FromQuery, StringLength(200), Required] string hostname,
        [FromQuery, StringLength(200), Required]
        string domain,
        [FromHeader(Name = "Authorization"), StringLength(32)]
        string token,
        [FromServices] IOptionsMonitor<SecurityOptions> securityOptionsMonitor,
        [FromServices] IHttpContextAccessor httpContextAccessor,
        [FromServices] ILogger<DnsApiHandlers> logger)
    {
        var context = httpContextAccessor.HttpContext;
        if (context == null)
        {
            logger.LogError("HttpContext is null");
            return;
        }

        if (string.IsNullOrWhiteSpace(hostname) || string.IsNullOrWhiteSpace(domain))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("hostname and domain are required");
            return;
        }

        var securityOptions = securityOptionsMonitor.CurrentValue;
        if (securityOptions.AdminKey != token)
        {
            context.Response.StatusCode = 403;
            logger.LogError("{Url}, admin key is invalid", context.Request.GetDisplayUrl());
            return;
        }

        var salt = securityOptions.SecurityKey;
        if (string.IsNullOrEmpty(salt))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, SecurityKey is null or empty", context.Request.GetDisplayUrl());
            return;
        }

        var expectedToken = Utils.ComputeSecurityToken(salt, domain, hostname);
        await context.Response.WriteAsJsonAsync(new SubDomainInfo(domain, hostname, expectedToken));
    }

    public static async Task Update(
        [FromQuery, StringLength(200)] string hostname,
        [FromQuery, StringLength(200)] string domain,
        [FromQuery, StringLength(32)] string token,
        [FromServices] IOptionsMonitor<SecurityOptions> securityOptionsMonitor,
        [FromServices] IOptionsMonitor<DomainOptions> domainOptionsMonitor,
        [FromServices] IHttpContextAccessor httpContextAccessor, [FromServices] ILogger<DnsApiHandlers> logger,
        [FromServices] DnsProviderFactory providerFactory)
    {
        var context = httpContextAccessor.HttpContext;
        if (context == null)
        {
            logger.LogError("HttpContext is null");
            return;
        }

        if (string.IsNullOrEmpty(token))
        {
            context.Response.StatusCode = 403;
            logger.LogError("{Url}, access token is required", context.Request.GetDisplayUrl());
            return;
        }

        if (string.IsNullOrEmpty(domain))
        {
            context.Response.StatusCode = 400;
            logger.LogError("{Url}, domain is required", context.Request.GetDisplayUrl());
            return;
        }

        if (string.IsNullOrEmpty(hostname))
        {
            context.Response.StatusCode = 400;
            logger.LogError("{Url}, hostname is required", context.Request.GetDisplayUrl());
            return;
        }

        var salt = securityOptionsMonitor.CurrentValue.SecurityKey;
        if (string.IsNullOrEmpty(salt))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, SecuritySalt is null or empty", context.Request.GetDisplayUrl());
            return;
        }

        var expectedToken = Utils.ComputeSecurityToken(salt, domain, hostname);
        if (expectedToken != token)
        {
            context.Response.StatusCode = 403;
            logger.LogError("{Url}, access token is invalid", context.Request.GetDisplayUrl());
            return;
        }

        var ip = Utils.GetIp(context);
        if (string.IsNullOrEmpty(ip))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, IP is null or empty", context.Request.GetDisplayUrl());
            return;
        }

        var domainOptions = domainOptionsMonitor.CurrentValue;
        if (!domainOptions.Domains.TryGetValue(domain, out var config))
        {
            context.Response.StatusCode = 403;
            logger.LogError("{Url}, domain is not configured", context.Request.GetDisplayUrl());
            return;
        }

        if (string.IsNullOrEmpty(config.Provider))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, dns provider not found", context.Request.GetDisplayUrl());
            return;
        }

        if (string.IsNullOrEmpty(config.AccessKey))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, dns provider access key not found", context.Request.GetDisplayUrl());
            return;
        }

        if (string.IsNullOrEmpty(config.AccessSecret))
        {
            context.Response.StatusCode = 500;
            logger.LogError("{Url}, dns provider access secret key not found", context.Request.GetDisplayUrl());
            return;
        }


        var provider = providerFactory.Create(config.Provider);
        List<SubDomainRecord> records;
        try
        {
            records = provider.GetList(config, $"{hostname}.{domain}", "A");
        }
        catch (Exception e)
        {
            context.Response.StatusCode = 500;
            logger.LogError(e, "{Url}, list records failed", context.Request.GetDisplayUrl());
            return;
        }

        if (records.Count == 0)
        {
            if (!provider.AddRecord(config, 5, 600, "A", ip, hostname, domain))
            {
                context.Response.StatusCode = 500;
                logger.LogError("{Url}, add record failed", context.Request.GetDisplayUrl());
            }
            else
            {
                logger.LogInformation("{Url}, add record success", context.Request.GetDisplayUrl());
            }
        }
        else
        {
            var record = records[0];
            if (ip != record.Value)
            {
                if (!provider.UpdateRecord(config, 5, 600, "A", ip,
                        hostname, record.Id))
                {
                    context.Response.StatusCode = 500;
                    logger.LogError("{Url}, update record failed", context.Request.GetDisplayUrl());
                }
                else
                {
                    logger.LogInformation("{Url}, update record success", context.Request.GetDisplayUrl());
                }
            }
        }

        await context.Response.WriteAsync("ok");
    }

    [SuppressMessage("ReSharper", "NotAccessedPositionalProperty.Local")]
    private record SubDomainInfo(string Domain, string HostName, string Token);
}