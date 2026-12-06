using System.Text.Json.Serialization;

namespace BuiltWith.Models
{
    public class ListsApiResponse
    {
        [JsonPropertyName("NextOffset")]
        public string? NextOffset { get; set; }

        [JsonPropertyName("Results")]
        public ListResult[]? Results { get; set; }
    }

    public class ListFilterValue
    {
        [JsonPropertyName("Id")]
        public string? Id { get; set; }

        [JsonPropertyName("Name")]
        public string? Name { get; set; }
    }

    public class ListMetadata
    {
        [JsonPropertyName("CompanyName")]
        public string? CompanyName { get; set; }

        [JsonPropertyName("City")]
        public string? City { get; set; }

        [JsonPropertyName("Postcode")]
        public string? Postcode { get; set; }

        [JsonPropertyName("State")]
        public string? State { get; set; }

        [JsonPropertyName("Country")]
        public string? Country { get; set; }

        [JsonPropertyName("Vertical")]
        public string? Vertical { get; set; }

        [JsonPropertyName("PrimaryBusiness")]
        public string? PrimaryBusiness { get; set; }

        [JsonPropertyName("EcommerceCategory")]
        public string? EcommerceCategory { get; set; }

        [JsonPropertyName("BusinessModel")]
        public BusinessProperty[]? BusinessModel { get; set; }

        [JsonPropertyName("TargetCustomer")]
        public BusinessProperty[]? TargetCustomer { get; set; }

        [JsonPropertyName("CustomerSize")]
        public BusinessProperty[]? CustomerSize { get; set; }

        [JsonPropertyName("AIMaturity")]
        public int? AIMaturity { get; set; }

        [JsonPropertyName("AIOpenness")]
        public int? AIOpenness { get; set; }

        [JsonPropertyName("AIReadiness")]
        public int? AIReadiness { get; set; }

        [JsonPropertyName("AIVisibility")]
        public int? AIVisibility { get; set; }

        [JsonPropertyName("BWRank")]
        public int? BWRank { get; set; }

        [JsonPropertyName("Sitemap")]
        public int? Sitemap { get; set; }

        [JsonPropertyName("company_reg")]
        public DomainCompanyRegistration[]? CompanyRegistrations { get; set; }

        [JsonPropertyName("Telephones")]
        public string[]? Telephones { get; set; }

        [JsonPropertyName("Emails")]
        public string[]? Emails { get; set; }

        [JsonPropertyName("Social")]
        public string[]? Social { get; set; }

        [JsonPropertyName("Titles")]
        public string[]? Titles { get; set; }
    }

    public class ListResult
    {
        [JsonPropertyName("META")]
        public ListMetadata? Meta { get; set; }

        [JsonPropertyName("D")]
        public string? Domain { get; set; }

        [JsonPropertyName("FI")]
        public double FirstIndexedSeconds { get; set; }

        [JsonIgnore]
        public long FirstIndexed
        {
            get => (long)FirstIndexedSeconds;
            set => FirstIndexedSeconds = value;
        }

        [JsonPropertyName("LI")]
        public double LastIndexedSeconds { get; set; }

        [JsonIgnore]
        public long LastIndexed
        {
            get => (long)LastIndexedSeconds;
            set => LastIndexedSeconds = value;
        }

        [JsonPropertyName("LOS")]
        public string[]? SubDomains { get; set; }

        [JsonPropertyName("Q")]
        public long QRank { get; set; }

        [JsonPropertyName("A")]
        public long ARank { get; set; }

        [JsonPropertyName("U")]
        public long Umbrella { get; set; }

        [JsonPropertyName("M")]
        public long Majestic { get; set; }

        [JsonPropertyName("SKU")]
        public long? ProductCount { get; set; }

        [JsonIgnore]
        public long SKU
        {
            get => ProductCount ?? 0;
            set => ProductCount = value;
        }

        [JsonPropertyName("F")]
        public long? Followers { get; set; }

        [JsonIgnore]
        public long F
        {
            get => Followers ?? 0;
            set => Followers = value;
        }

        [JsonPropertyName("E")]
        public long? Employees { get; set; }

        [JsonIgnore]
        public long E
        {
            get => Employees ?? 0;
            set => Employees = value;
        }

        [JsonPropertyName("FD")]
        public long FirstDetected { get; set; }

        [JsonPropertyName("LD")]
        public long LastDetected { get; set; }

        [JsonPropertyName("S")]
        public long? MonthlySpend { get; set; }

        [JsonIgnore]
        public long Spend
        {
            get => MonthlySpend ?? 0;
            set => MonthlySpend = value;
        }

        [JsonPropertyName("R")]
        public long Rank { get; set; }

        [JsonPropertyName("Country")]
        public string? Country { get; set; }
    }
}
