# sprinter-dns

通过云服务自部署 DDNS

## 部署 

### docker

``` 
docker run --name sprinter-dns -d -v [config path]:/app/appsettings.json zlzforever/sprinter-dns:20251021
```

### docker compose

```
version: "3.3"
services:
  sprinter-dns:
    image: zlzforever/sprinter-dns:20251021
    restart: always
    volumes:
      - ./sprinter_dns_conf/appsettings.json:/app/appsettings.json
    ports:
      - "9031:80"
```

## 配置文件

appsettings.json

```
{
  "AllowedHosts": "*",
  "SecurityKey": "YzhhoT",
  "AdminKey": "D8C930B45510D41EA59010DC595A840F",
  "Domains": {
    "a.com": {
      "Provider": "aliyun",
      "AccessKey": "",
      "AccessSecret": ""
    }
  },
  "Serilog": {
    "Using": [
      "Serilog.Sinks.Async",
      "Serilog.Sinks.Console",
      "Serilog.Expressions",
      "Serilog.Enrichers.Environment",
      "Serilog.Enrichers.Thread"
    ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Information",
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.Hosting.Lifetime": "Information"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss,fff} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithThreadId",
      "WithProcessId"
    ],
    "Properties": {
      "Application": "SprinterDNS.API",
      "MachineName": "%COMPUTERNAME%"
    }
  }
}

```

## 使用

### 查询 Token

用于构造更新 dns 的 url， Authorization 为配置文件中设置的 AdminKey

```shell
curl --location --request GET 'http://ddns.xxx.com/info?domain=a.com&hostname=bbb' \
--header 'Authorization: h4l3w7c0p1x7s8m4m5e7j7g2h3u4z2m4'
```

```json
{
    "domain": "a.com",
    "hostName": "bbb",
    "token": "x472d90c15a71315473e1fbbda44b7e"
}
```

### 设置定时任务

比如在 linux 系统中

```
crontab -e
```
然后输入

```
*/5 * * * * curl https://ddns.xxx.com/update?domain=a.com&hostname=bbb&token=x472d90c15a71315473e1fbbda44b7e

```
