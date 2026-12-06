using System;
using System.Collections.Generic;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BuiltWith.Exceptions;
using BuiltWith.Models;

namespace BuiltWith
{
    /// <summary>
    /// Client for the BuiltWith API.
    /// </summary>
    public sealed class BuiltWithClient : IDisposable
    {
        private const string BaseUrl = "https://api.builtwith.com";

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly string? _apiKey;
        private readonly bool _ownsHttpClient;

        /// <summary>Creates a client for public reference lookups.</summary>
        public BuiltWithClient()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("builtwith-csharp/2.0");
            _ownsHttpClient = true;
        }

        /// <summary>
        /// Creates a new BuiltWithClient with the specified API key.
        /// Get your key at https://api.builtwith.com
        /// </summary>
        public BuiltWithClient(string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
                throw new BuiltWithException("API key cannot be null or empty.");

            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("builtwith-csharp/2.0");
            _ownsHttpClient = true;
        }

        /// <summary>
        /// Creates a new BuiltWithClient with the specified API key and a custom HttpClient.
        /// </summary>
        public BuiltWithClient(string apiKey, HttpClient httpClient)
        {
            if (string.IsNullOrEmpty(apiKey))
                throw new BuiltWithException("API key cannot be null or empty.");

            _apiKey = apiKey;
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _ownsHttpClient = false;
        }

        #region Domain API

        /// <summary>
        /// Look up technology information for a single domain.
        /// https://api.builtwith.com/domain-api
        /// </summary>
        public async Task<DomainApiResponse> GetDomainAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/v27/api.json", ("LOOKUP", domain));
            return await GetAsync<DomainApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Look up technology information for multiple domains (max 16).
        /// </summary>
        public async Task<DomainApiResponse> GetDomainAsync(string[] domains, CancellationToken cancellationToken = default)
        {
            if (domains == null || domains.Length == 0)
                throw new BuiltWithException("At least one domain is required.");
            if (domains.Length > 16)
                throw new BuiltWithException("Maximum 16 domains at a time.");

            var url = BuildUrl("/v27/api.json", ("LOOKUP", string.Join(",", domains)));
            return await GetAsync<DomainApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Synchronous wrapper for GetDomainAsync.
        /// </summary>
        public DomainApiResponse GetDomain(string domain) =>
            GetDomainAsync(domain).GetAwaiter().GetResult();

        /// <summary>
        /// Synchronous wrapper for GetDomainAsync (multi-domain).
        /// </summary>
        public DomainApiResponse GetDomain(params string[] domains) =>
            GetDomainAsync(domains).GetAwaiter().GetResult();

        #endregion

        #region Change API

        /// <summary>
        /// Get technology additions and removals for a domain.
        /// https://api.builtwith.com/change-api
        /// </summary>
        public async Task<ChangeApiResponse> GetChangeAsync(string domain, string? since = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/change1/api.json", ("LOOKUP", domain));
            if (!string.IsNullOrEmpty(since))
                url += "&SINCE=" + WebUtility.UrlEncode(since);
            return await GetAsync<ChangeApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get technology additions and removals for multiple domains.
        /// </summary>
        public async Task<ChangeApiResponse> GetChangeAsync(string[] domains, string? since = null, CancellationToken cancellationToken = default)
        {
            if (domains == null || domains.Length == 0)
                throw new BuiltWithException("At least one domain is required.");

            var url = BuildUrl("/change1/api.json", ("LOOKUP", string.Join(",", domains)));
            if (!string.IsNullOrEmpty(since))
                url += "&SINCE=" + WebUtility.UrlEncode(since);
            return await GetAsync<ChangeApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public ChangeApiResponse GetChange(string domain, string? since = null) =>
            GetChangeAsync(domain, since).GetAwaiter().GetResult();

        public ChangeApiResponse GetChange(string[] domains, string? since = null) =>
            GetChangeAsync(domains, since).GetAwaiter().GetResult();

        #endregion

        #region Free API

        /// <summary>
        /// Get a free summary of technology groups for a domain.
        /// https://api.builtwith.com/free-api
        /// </summary>
        public async Task<FreeApiResponse> GetFreeAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/free1/api.json", ("LOOKUP", domain));
            return await GetAsync<FreeApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public FreeApiResponse GetFree(string domain) =>
            GetFreeAsync(domain).GetAwaiter().GetResult();

        #endregion

        #region Lists API

        /// <summary>
        /// Get a list of domains using a specific technology.
        /// https://api.builtwith.com/lists-api
        /// </summary>
        public Task<ListsApiResponse> GetListsAsync(string tech, string? offset, CancellationToken cancellationToken, string? otherTechs, IDictionary<string, string>? filters) =>
            GetListsAsync(tech, offset, cancellationToken, otherTechs, filters, meta: false);

        public async Task<ListsApiResponse> GetListsAsync(string tech, string? offset = null, CancellationToken cancellationToken = default, string? otherTechs = null, IDictionary<string, string>? filters = null,
            string? ecommerceCategory = null, string? primaryBusiness = null,
            string? businessModel = null, string? targetCustomer = null, string? customerSize = null, bool meta = false)
        {
            var url = BuildUrl("/lists14/api.json", ("TECH", tech), ("OTHERTECHS", otherTechs ?? ""), ("OFFSET", offset ?? ""),
                ("ECOMMERCE_CATEGORY", ecommerceCategory ?? ""),
                ("PRIMARY_BUSINESS", primaryBusiness ?? ""),
                ("BUSINESS_MODEL", businessModel ?? ""),
                ("TARGET_CUSTOMER", targetCustomer ?? ""),
                ("CUSTOMER_SIZE", customerSize ?? ""), ("META", meta ? "yes" : ""));
            url = AddQueryParams(url, filters);
            return await GetAsync<ListsApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public ListsApiResponse GetLists(string tech, string? offset, string? otherTechs, IDictionary<string, string>? filters) =>
            GetLists(tech, offset, otherTechs, filters, meta: false);

        public ListsApiResponse GetLists(string tech, string? offset = null, string? otherTechs = null, IDictionary<string, string>? filters = null,
            string? ecommerceCategory = null, string? primaryBusiness = null,
            string? businessModel = null, string? targetCustomer = null, string? customerSize = null, bool meta = false) =>
            GetListsAsync(tech, offset, default, otherTechs, filters, ecommerceCategory, primaryBusiness,
                businessModel, targetCustomer, customerSize, meta).GetAwaiter().GetResult();

        public Task<ListFilterValue[]> GetEcommerceCategoriesAsync(CancellationToken cancellationToken = default) =>
            GetAsync<ListFilterValue[]>(BaseUrl + "/lists14/api.json?ECOMMERCE_CATEGORIES=yes", cancellationToken);

        public ListFilterValue[] GetEcommerceCategories() =>
            GetEcommerceCategoriesAsync().GetAwaiter().GetResult();

        public Task<ListFilterValue[]> GetPrimaryBusinessesAsync(CancellationToken cancellationToken = default) =>
            GetAsync<ListFilterValue[]>(BaseUrl + "/lists14/api.json?PRIMARY_BUSINESSES=yes", cancellationToken);

        public ListFilterValue[] GetPrimaryBusinesses() =>
            GetPrimaryBusinessesAsync().GetAwaiter().GetResult();

        #endregion

        #region Relationships API

        /// <summary>
        /// Discover relationships between domains via shared identifiers.
        /// https://api.builtwith.com/relationships-api
        /// </summary>
        public Task<RelationshipsApiResponse> GetRelationshipsAsync(string domain, CancellationToken cancellationToken = default) =>
            GetRelationshipsAsync(domain, 1, false, cancellationToken);

        public async Task<RelationshipsApiResponse> GetRelationshipsAsync(string domain, int page, bool ip = false, CancellationToken cancellationToken = default)
        {
            if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
            var url = BuildUrl("/rv5/api.json", ("LOOKUP", domain), ("PAGE", page.ToString()), ("IP", ip ? "yes" : ""));
            return await GetAsync<RelationshipsApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public RelationshipsApiResponse GetRelationships(string domain) =>
            GetRelationshipsAsync(domain).GetAwaiter().GetResult();

        public RelationshipsApiResponse GetRelationships(string domain, int page, bool ip = false) =>
            GetRelationshipsAsync(domain, page, ip).GetAwaiter().GetResult();

        #endregion

        #region Keywords API

        /// <summary>
        /// Get keywords associated with a domain.
        /// https://api.builtwith.com/keywords-api
        /// </summary>
        public async Task<KeywordsApiResponse> GetKeywordsAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/kw2/api.json", ("LOOKUP", domain));
            return await GetAsync<KeywordsApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public KeywordsApiResponse GetKeywords(string domain) =>
            GetKeywordsAsync(domain).GetAwaiter().GetResult();

        #endregion

        #region Trends API

        /// <summary>
        /// Get technology adoption trend data.
        /// https://api.builtwith.com/trends-api
        /// </summary>
        public async Task<TrendsApiResponse> GetTrendsAsync(string tech, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/trends/v6/api.json", ("TECH", tech));
            return await GetAsync<TrendsApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public TrendsApiResponse GetTrends(string tech) =>
            GetTrendsAsync(tech).GetAwaiter().GetResult();

        #endregion

        #region Company to URL API

        /// <summary>
        /// Find domains associated with a company name.
        /// https://api.builtwith.com/company-to-url
        /// </summary>
        public async Task<CompanyToUrlResult[]> GetCompanyToUrlAsync(string company, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/ctu3/api.json", ("COMPANY", company));
            return await GetAsync<CompanyToUrlResult[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public CompanyToUrlResult[] GetCompanyToUrl(string company) =>
            GetCompanyToUrlAsync(company).GetAwaiter().GetResult();

        #endregion

        #region Tags API

        /// <summary>
        /// Find domains associated with an IP address or attribute.
        /// Use format "IP-1.2.3.4" for IP lookups.
        /// https://api.builtwith.com/tag-api
        /// </summary>
        public async Task<TagResult[]> GetTagsAsync(string lookup, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/tag1/api.json", ("LOOKUP", lookup));
            return await GetAsync<TagResult[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public TagResult[] GetTags(string lookup) =>
            GetTagsAsync(lookup).GetAwaiter().GetResult();

        #endregion

        #region Redirects API

        /// <summary>
        /// Get inbound and outbound redirect information for a domain.
        /// https://api.builtwith.com/redirect-api
        /// </summary>
        public async Task<RedirectsApiResponse> GetRedirectsAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/redirect1/api.json", ("LOOKUP", domain));
            return await GetAsync<RedirectsApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public RedirectsApiResponse GetRedirects(string domain) =>
            GetRedirectsAsync(domain).GetAwaiter().GetResult();

        #endregion

        #region Trust API

        /// <summary>
        /// Get trust and fraud signals for a domain.
        /// https://api.builtwith.com/trust-api
        /// </summary>
        public async Task<TrustApiResponse> GetTrustAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/trustv2/api.json", ("LOOKUP", domain));
            return await GetAsync<TrustApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public TrustApiResponse GetTrust(string domain) =>
            GetTrustAsync(domain).GetAwaiter().GetResult();

        #endregion

        #region VAT API

        /// <summary>
        /// Get VAT, GST, and other publicly displayed company registration numbers for 1 to 16 comma-separated domains.
        /// https://api.builtwith.com/vat-api
        /// </summary>
        public async Task<VatApiResult[]> GetVatAsync(string lookup, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/vat1/api.json", ("LOOKUP", lookup));
            return await GetAsync<VatApiResult[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public VatApiResult[] GetVat(string lookup) =>
            GetVatAsync(lookup).GetAwaiter().GetResult();

        /// <summary>
        /// List every company registration type the VAT API may return. No API key or credits required.
        /// https://api.builtwith.com/vat-api
        /// </summary>
        public async Task<VatTypeResult[]> GetVatTypesAsync(CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/vat1/types.json");
            return await GetAsync<VatTypeResult[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public VatTypeResult[] GetVatTypes() =>
            GetVatTypesAsync().GetAwaiter().GetResult();

        #endregion

        #region MCP Registry API

        /// <summary>
        /// Search and browse the BuiltWith MCP registry of other remote MCP servers BuiltWith has discovered.
        /// Free; no API credits used; rate limited to 1 request per second per API key.
        /// https://api.builtwith.com/mcp-api
        /// </summary>
        public async Task<McpRegistryResponse> GetMcpRegistryAsync(string? search = null, string? category = null, int? offset = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/mcp2/api.json", ("SEARCH", search ?? ""), ("CATEGORY", category ?? ""));
            if (offset.HasValue)
                url += "&OFFSET=" + offset.Value;
            var records = await GetAsync<McpRegistryV2Result[]>(url, cancellationToken).ConfigureAwait(false);
            return new McpRegistryResponse
            {
                Search = search,
                Servers = records,
                Results = records.Select(record => new McpRegistryResult
                {
                    Domain = record.Domain, Category = record.Category, Description = record.Description,
                    Endpoints = record.Endpoints?.Select(endpoint => endpoint.Endpoint ?? "").ToArray(),
                    Tools = record.Endpoints?.SelectMany(endpoint => endpoint.Tools ?? Array.Empty<McpRegistryV2Tool>())
                        .Select(tool => new McpRegistryTool { Name = tool.Name, Description = tool.Description }).ToArray()
                }).ToArray()
            };
        }

        public McpRegistryResponse GetMcpRegistry(string? search = null, string? category = null, int? offset = null) =>
            GetMcpRegistryAsync(search, category, offset).GetAwaiter().GetResult();

        /// <summary>
        /// Search and browse the BuiltWith MCP registry (v2) of other remote MCP servers BuiltWith has discovered.
        /// Adds per-endpoint AuthRequired flags and first_detected/last_detected dates over v1.
        /// Free; no API credits used; rate limited to 1 request per second per API key.
        /// https://api.builtwith.com/mcp-api
        /// </summary>
        public async Task<McpRegistryV2Result[]> GetMcpRegistryV2Async(string? search = null, string? category = null, int? offset = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/mcp2/api.json", ("SEARCH", search ?? ""), ("CATEGORY", category ?? ""));
            if (offset.HasValue)
                url += "&OFFSET=" + offset.Value;
            return await GetAsync<McpRegistryV2Result[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public McpRegistryV2Result[] GetMcpRegistryV2(string? search = null, string? category = null, int? offset = null) =>
            GetMcpRegistryV2Async(search, category, offset).GetAwaiter().GetResult();

        #endregion

        #region Recommendations API

        /// <summary>
        /// Get technology recommendations for a domain.
        /// https://api.builtwith.com/recommendations-api
        /// </summary>
        public async Task<RecommendationResult[]> GetRecommendationsAsync(string domain, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/rec1/api.json", ("LOOKUP", domain));
            return await GetAsync<RecommendationResult[]>(url, cancellationToken).ConfigureAwait(false);
        }

        public RecommendationResult[] GetRecommendations(string domain) =>
            GetRecommendationsAsync(domain).GetAwaiter().GetResult();

        #endregion

        #region Product API

        /// <summary>
        /// Search for e-commerce sites selling specific products.
        /// https://api.builtwith.com/product-api
        /// </summary>
        public async Task<ProductApiResponse> GetProductAsync(string query, int page = 0, int? limit = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/productv1/api.json", ("QUERY", query));
            if (page > 0)
                url += "&PAGE=" + page;
            if (limit.HasValue)
                url += "&LIMIT=" + limit.Value;
            return await GetAsync<ProductApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public ProductApiResponse GetProduct(string query, int page = 0, int? limit = null) =>
            GetProductAsync(query, page, limit).GetAwaiter().GetResult();

        #endregion

        #region Vector Search API

        /// <summary>
        /// Search for technologies and categories using semantic similarity.
        /// https://api.builtwith.com/vector-api
        /// </summary>
        public async Task<VectorSearchResponse> GetVectorSearchAsync(string query, int? limit = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/vector/v1/api.json", ("QUERY", query));
            if (limit.HasValue)
                url += "&LIMIT=" + limit.Value;
            return await GetAsync<VectorSearchResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public VectorSearchResponse GetVectorSearch(string query, int? limit = null) =>
            GetVectorSearchAsync(query, limit).GetAwaiter().GetResult();

        #endregion

        #region Ask API

        /// <summary>
        /// Natural language website list lookup.
        /// Without COMMIT, returns a sample result (1 API credit).
        /// With commit=true, runs a full report returning up to 1000 results ordered by sequence.
        /// Paginate using nextOffset from the previous response's NextOffset; "END" means no more pages.
        /// https://api.builtwith.com/ask-api
        /// </summary>
        public async Task<AskApiResponse> GetAskAsync(string query, bool commit = false, string? nextOffset = null, bool meta = false, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/ask1/api.json", ("QUERY", query));
            if (commit) url += "&COMMIT=true";
            if (!string.IsNullOrEmpty(nextOffset)) url += "&NEXTOFFSET=" + WebUtility.UrlEncode(nextOffset);
            if (meta) url += "&META=yes";
            return await GetAsync<AskApiResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public AskApiResponse GetAsk(string query, bool commit = false, string? nextOffset = null, bool meta = false) =>
            GetAskAsync(query, commit, nextOffset, meta).GetAwaiter().GetResult();

        #endregion

        #region Keyword Search API

        /// <summary>
        /// Find websites containing a specific keyword.
        /// https://api.builtwith.com/keyword-search-api
        /// </summary>
        public async Task<KeywordSearchResponse> GetKeywordSearchAsync(string keyword, int? limit = null, string? offset = null, CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/kws1/api.json", ("KEYWORD", keyword));
            if (limit.HasValue)
                url += "&LIMIT=" + limit.Value;
            if (!string.IsNullOrEmpty(offset))
                url += "&OFFSET=" + WebUtility.UrlEncode(offset);
            return await GetAsync<KeywordSearchResponse>(url, cancellationToken).ConfigureAwait(false);
        }

        public KeywordSearchResponse GetKeywordSearch(string keyword, int? limit = null, string? offset = null) =>
            GetKeywordSearchAsync(keyword, limit, offset).GetAwaiter().GetResult();

        #endregion

        #region Utility Endpoints

        /// <summary>
        /// Verify your API key and get account information.
        /// </summary>
        public async Task<JsonElement> GetWhoAmIAsync(CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/whoamiv1/api.json");
            return await GetAsync<JsonElement>(url, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Get API usage and credit information.
        /// </summary>
        public async Task<JsonElement> GetUsageAsync(CancellationToken cancellationToken = default)
        {
            var url = BuildUrl("/usagev2/api.json");
            return await GetAsync<JsonElement>(url, cancellationToken).ConfigureAwait(false);
        }

        #endregion

        #region Agent Device-Code Authorization

        /// <summary>
        /// Start the Agent Device-Code Authorization flow. No API key required.
        /// Returns a device_code and verification_uri. Direct the user to open the URI in their browser.
        /// </summary>
        public static async Task<AgentAuthStartResponse> AgentAuthStartAsync(HttpClient httpClient = null, CancellationToken cancellationToken = default)
        {
            bool ownsClient = httpClient == null;
            httpClient ??= new HttpClient();
            try
            {
                using var content = new System.Net.Http.StringContent("{}", System.Text.Encoding.UTF8, "application/json");
                using var response = await httpClient.PostAsync(BaseUrl + "/agent-auth/start", content, cancellationToken).ConfigureAwait(false);
                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<AgentAuthStartResponse>(json, JsonOptions)!;
            }
            finally
            {
                if (ownsClient) httpClient.Dispose();
            }
        }

        /// <summary>Synchronous wrapper for <see cref="AgentAuthStartAsync"/>.</summary>
        public static AgentAuthStartResponse AgentAuthStart(HttpClient httpClient = null) =>
            AgentAuthStartAsync(httpClient).GetAwaiter().GetResult();

        /// <summary>
        /// Poll for the result of an Agent Device-Code Authorization flow. No API key required.
        /// Call every 5 seconds after AgentAuthStart. Returns status and, on approval, an access_token.
        /// </summary>
        public static async Task<AgentAuthTokenResponse> AgentAuthTokenAsync(string deviceCode, HttpClient httpClient = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(deviceCode))
                throw new ArgumentException("deviceCode is required", nameof(deviceCode));

            bool ownsClient = httpClient == null;
            httpClient ??= new HttpClient();
            try
            {
                var body = System.Text.Json.JsonSerializer.Serialize(new { device_code = deviceCode });
                using var content = new System.Net.Http.StringContent(body, System.Text.Encoding.UTF8, "application/json");
                using var response = await httpClient.PostAsync(BaseUrl + "/agent-auth/token", content, cancellationToken).ConfigureAwait(false);
                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<AgentAuthTokenResponse>(json, JsonOptions)!;
            }
            finally
            {
                if (ownsClient) httpClient.Dispose();
            }
        }

        /// <summary>Synchronous wrapper for <see cref="AgentAuthTokenAsync"/>.</summary>
        public static AgentAuthTokenResponse AgentAuthToken(string deviceCode, HttpClient httpClient = null) =>
            AgentAuthTokenAsync(deviceCode, httpClient).GetAwaiter().GetResult();

        #endregion

        #region Internals

        private string BuildUrl(string path, params (string key, string value)[] queryParams)
        {
            if (string.IsNullOrEmpty(_apiKey))
                throw new BuiltWithException("This endpoint requires an API key.");
            var url = BaseUrl + path + "?KEY=" + WebUtility.UrlEncode(_apiKey);
            foreach (var (key, value) in queryParams)
            {
                if (!string.IsNullOrEmpty(value))
                    url += "&" + WebUtility.UrlEncode(key) + "=" + WebUtility.UrlEncode(value);
            }
            return url;
        }

        private static string AddQueryParams(string url, IDictionary<string, string>? queryParams)
        {
            if (queryParams == null)
                return url;

            foreach (var pair in queryParams)
            {
                if (!string.IsNullOrEmpty(pair.Key) && !string.IsNullOrEmpty(pair.Value))
                    url += "&" + WebUtility.UrlEncode(pair.Key.ToUpperInvariant()) + "=" + WebUtility.UrlEncode(pair.Value);
            }
            return url;
        }

        private async Task<T> GetAsync<T>(string url, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApiException("Connection error: " + ex.Message, ex);
            }

#if NET8_0_OR_GREATER
            var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif

            if (!response.IsSuccessStatusCode)
                throw new ApiException("API returned HTTP " + (int)response.StatusCode + ": " + json, (int)response.StatusCode);

            try
            {
                var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
                if (result == null)
                    throw new ApiException("API returned null response.");
                return result;
            }
            catch (JsonException ex)
            {
                throw new ApiException("Failed to deserialize API response: " + ex.Message, ex);
            }
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
                _httpClient.Dispose();
        }

        #endregion
    }
}
