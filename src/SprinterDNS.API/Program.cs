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
        app.MapGet("/info", DnsApiHandlers.GetInfo);
        app.MapGet("/ip", DnsApiHandlers.GetIp);
        app.MapGet("/update", DnsApiHandlers.Update);

        app.UseExceptionHandler(exceptionHandlerApp =>
        {
            exceptionHandlerApp.Run(async context =>
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Internal server error" });
            });
        });

        app.Run();
        Console.WriteLine("Bye!");
    }
}