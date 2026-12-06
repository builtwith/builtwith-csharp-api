using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BuiltWithTest
{
    [TestClass]
    public class CurrentEndpointsTest
    {
        private sealed class Handler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                var uri = request.RequestUri!;
                string json;
                if (uri.AbsolutePath == "/v27/api.json")
                {
                    json = """{"Results":[{"SalesRevenue":100,"Attributes":{"Employees":12,"InnovationIndexMA":49.5},"Meta":{"BusinessModel":[{"Name":"B2B","Likelihood":92}],"CustomerSize":[]}}]}""";
                }
                else if (uri.AbsolutePath == "/lists14/api.json")
                {
                    StringAssert.Contains(uri.Query, "TECH=Shopify");
                    StringAssert.Contains(uri.Query, "BUSINESS_MODEL=B2B");
                    StringAssert.Contains(uri.Query, "META=yes");
                    json = """{"NextOffset":"END","Results":[{"FI":1.5,"SKU":null,"META":{"TargetCustomer":[{"Name":"Retailers","Likelihood":80}],"company_reg":[{"type":"VAT","number":"00123"}]}}]}""";
                }
                else if (uri.AbsolutePath == "/rv5/api.json")
                {
                    StringAssert.Contains(uri.Query, "PAGE=2");
                    StringAssert.Contains(uri.Query, "IP=yes");
                    json = "{\"Relationships\":[],\"page\":2,\"next_page\":3,\"more_results\":true}";
                }
                else
                {
                    Assert.AreEqual("/mcp2/api.json", uri.AbsolutePath);
                    json = "[{\"Domain\":\"example.com\",\"Endpoints\":[{\"Endpoint\":\"https://example.com/mcp\",\"Tools\":[{\"Name\":\"search\"}],\"Overview\":{\"instructions\":\"Search here\"}}]}]";
                }
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
            }
        }

        [TestMethod]
        public async Task ReadsClassificationsAndSparseListMetadata()
        {
            using var http = new HttpClient(new Handler());
            using var client = new BuiltWith.BuiltWithClient("test-key", http);
            var domain = (await client.GetDomainAsync("example.com")).Results![0];
            Assert.AreEqual("100", domain.SalesRevenue);
            Assert.AreEqual(12L, domain.Attributes!["Employees"]);
            Assert.AreEqual(49.5m, domain.AttributeValues!["InnovationIndexMA"]);
            Assert.AreEqual(92, domain.Meta!.BusinessModel![0].Likelihood);
            Assert.AreEqual(0, domain.Meta.CustomerSize!.Length);

            var site = (await client.GetListsAsync("Shopify", businessModel: "B2B", meta: true)).Results![0];
            Assert.AreEqual(1.5, site.FirstIndexedSeconds);
            Assert.IsNull(site.ProductCount);
            Assert.AreEqual("Retailers", site.Meta!.TargetCustomer![0].Name);
            Assert.AreEqual("00123", site.Meta.CompanyRegistrations![0].Number);
            Assert.IsNull(site.Meta.AIMaturity);
        }

        [TestMethod]
        public async Task ReadsPagingAndAdaptsRegistryV2()
        {
            using var http = new HttpClient(new Handler());
            using var client = new BuiltWith.BuiltWithClient("test-key", http);
            var page = await client.GetRelationshipsAsync("example.com", 2, true);
            Assert.AreEqual(2, page.Page);
            Assert.AreEqual(3, page.NextPage);
            Assert.IsTrue(page.MoreResults);
            var registry = await client.GetMcpRegistryAsync("search");
            Assert.AreEqual("https://example.com/mcp", registry.Results![0].Endpoints![0]);
            Assert.AreEqual("search", registry.Results[0].Tools![0].Name);
            Assert.AreEqual("Search here", registry.Servers![0].Endpoints![0].Overview!.Value.GetProperty("instructions").GetString());
            var v2 = await client.GetMcpRegistryV2Async("search");
            Assert.AreEqual("Search here", v2[0].Endpoints![0].Overview!.Value.GetProperty("instructions").GetString());
        }
    }
}
