using Aliyun.Acs.Alidns.Model.V20150109;
using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Http;
using Aliyun.Acs.Core.Profile;

namespace SprinterDNS.API.Providers.Aliyun;

public class AliyunDnsProvider : IDnsProvider
{
    public List<SubDomainRecord> GetList(DnsProviderOptions options, string domain, string type)
    {
        var client = CreateClient(options);
        // Create the request
        var request = new DescribeSubDomainRecordsRequest
        {
            SubDomain = domain,
            Type = type
        };
        // Initiate the request and get the response
        var response = client.GetAcsResponse(request);

        if (response.DomainRecords == null)
        {
            return new List<SubDomainRecord>();
        }

        return response.DomainRecords.Select(x => new SubDomainRecord
        {
            Id = x.RecordId,
            Value = x._Value,
        }).ToList();
    }

    public bool AddRecord(DnsProviderOptions options, long priority, long ttl, string type, string value, string rr,
        string domainName)
    {
        var client = CreateClient(options);
        var addDomainRecordRequest = new AddDomainRecordRequest
        {
            AcceptFormat = FormatType.JSON,
            Priority = priority,
            TTL = ttl,
            Type = type,
            _Value = value,
            RR = rr,
            DomainName = domainName
        };
        var response = client.DoAction(addDomainRecordRequest);
        return response.isSuccess();
    }

    public bool UpdateRecord(DnsProviderOptions options, long priority, long ttl, string type, string value, string rr,
        string recordId)
    {
        var client = CreateClient(options);
        var updateDomainRecordRequest = new UpdateDomainRecordRequest
        {
            AcceptFormat = FormatType.JSON,
            Type = type,
            _Value = value,
            Priority = priority,
            TTL = ttl,
            RR = rr,
            RecordId = recordId
        };
        var response = client.DoAction(updateDomainRecordRequest);
        return response.isSuccess();
    }

    private DefaultAcsClient CreateClient(DnsProviderOptions options)
    {
        IClientProfile profile = DefaultProfile.GetProfile(
            options.Region,
            options.AccessKey,
            options.AccessSecret);
        return new DefaultAcsClient(profile);
    }
}