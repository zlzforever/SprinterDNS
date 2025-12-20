using Serilog;
using SprinterDNS.API.Providers;
using SprinterDNS.API.Providers.Aliyun;

namespace SprinterDNS.API;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateSlimBuilder(args);
        builder.Host.UseSerilog();
        builder.Host.ConfigureServices((context, services) =>
        {
            services.ConfigureLogger(context.Configuration);
            services.Configure<SecurityOptions>(context.Configuration);
            services.Configure<DomainOptions>(context.Configuration);
            services.AddSingleton<AliyunDnsProvider>();
            services.AddSingleton<DnsProviderFactory>();
            services.AddHttpContextAccessor();
            services.AddHttpClient();
        });

        var app = builder.Build();
        app.MapGet("/info", Apis.GetInfo);
        app.MapGet("/ip", Apis.GetIp);
        app.MapGet("/update", Apis.Update);

        app.Run();
        Console.WriteLine("Bye!");
    }
}