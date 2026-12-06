using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BuiltWith.Models
{
    public class DomainApiResponse
    {
        [JsonPropertyName("Results")]
        public DomainResult[]? Results { get; set; }

        [JsonPropertyName("Errors")]
        public object[]? Errors { get; set; }
    }

    public class DomainResult
    {
        [JsonPropertyName("Result")]
        public DomainResultDetail? Result { get; set; }

        [JsonPropertyName("Meta")]
        public DomainMeta? Meta { get; set; }

        // Existing callers can read and modify integral attributes through this dictionary.
        [JsonIgnore]
        public Dictionary<string, long>? Attributes { get; set; }

        private Dictionary<string, decimal?>? _otherAttributes;

        [JsonPropertyName("Attributes")]
        public IReadOnlyDictionary<string, decimal?>? AttributeValues
        {
            get
            {
                if (Attributes == null) return null;
                var values = _otherAttributes == null
                    ? new Dictionary<string, decimal?>()
                    : new Dictionary<string, decimal?>(_otherAttributes);
                foreach (var pair in Attributes) values[pair.Key] = pair.Value;
                return values;
            }
            set
            {
                Attributes = value == null ? null : new Dictionary<string, long>();
                _otherAttributes = null;
                if (value == null) return;
                foreach (var pair in value)
                {
                    if (pair.Value is decimal number && number == decimal.Truncate(number)
                        && number >= long.MinValue && number <= long.MaxValue)
                        Attributes![pair.Key] = (long)number;
                    else
                        (_otherAttributes ??= new Dictionary<string, decimal?>())[pair.Key] = pair.Value;
                }
            }
        }

        [JsonPropertyName("FirstIndexed")]
        public long FirstIndexed { get; set; }

        [JsonPropertyName("LastIndexed")]
        public long LastIndexed { get; set; }

        [JsonPropertyName("Lookup")]
        public string? Lookup { get; set; }

        [JsonConverter(typeof(SalesRevenueConverter))]
        [JsonPropertyName("SalesRevenue")]
        public string? SalesRevenue { get; set; }
    }

    internal sealed class SalesRevenueConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.Number
                ? reader.GetInt64().ToString(System.Globalization.CultureInfo.InvariantCulture)
                : reader.GetString();

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value);
    }

    public class DomainResultDetail
    {
        [JsonPropertyName("IsDB")]
        public string? IsDb { get; set; }

        [JsonPropertyName("Spend")]
        public long Spend { get; set; }

        [JsonPropertyName("Paths")]
        public DomainPath[]? Paths { get; set; }
    }

    public class BusinessProperty
    {
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        [JsonPropertyName("Likelihood")]
        public int Likelihood { get; set; }
    }

    public class DomainMeta
    {
        [JsonPropertyName("PrimaryBusiness")]
        public string? PrimaryBusiness { get; set; }

        [JsonPropertyName("BusinessModel")]
        public BusinessProperty[]? BusinessModel { get; set; }

        [JsonPropertyName("TargetCustomer")]
        public BusinessProperty[]? TargetCustomer { get; set; }

        [JsonPropertyName("CustomerSize")]
        public BusinessProperty[]? CustomerSize { get; set; }

        [JsonPropertyName("company_reg")]
        public DomainCompanyRegistration[] CompanyRegistrations { get; set; } = System.Array.Empty<DomainCompanyRegistration>();

        [JsonPropertyName("Majestic")]
        public long Majestic { get; set; }

        [JsonPropertyName("Umbrella")]
        public long Umbrella { get; set; }

        [JsonPropertyName("Vertical")]
        public string? Vertical { get; set; }

        [JsonPropertyName("Social")]
        public string[]? Social { get; set; }

        [JsonPropertyName("CompanyName")]
        public string? CompanyName { get; set; }

        [JsonPropertyName("Telephones")]
        public string[]? Telephones { get; set; }

        [JsonPropertyName("Emails")]
        public string[]? Emails { get; set; }

        [JsonPropertyName("City")]
        public string? City { get; set; }

        [JsonPropertyName("State")]
        public string? State { get; set; }

        [JsonPropertyName("Postcode")]
        public string? Postcode { get; set; }

        [JsonPropertyName("Country")]
        public string? Country { get; set; }

        [JsonPropertyName("Names")]
        public DomainContact[]? Names { get; set; }

        [JsonPropertyName("ARank")]
        public long ARank { get; set; }

        [JsonPropertyName("QRank")]
        public long QRank { get; set; }
    }

    public class DomainCompanyRegistration
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("number")]
        public string? Number { get; set; }
    }

    public class DomainContact
    {
        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        [JsonPropertyName("Type")]
        public long Type { get; set; }

        [JsonPropertyName("Email")]
        public string? Email { get; set; }
    }

    public class DomainPath
    {
        [JsonPropertyName("FirstIndexed")]
        public long FirstIndexed { get; set; }

        [JsonPropertyName("LastIndexed")]
        public long LastIndexed { get; set; }

        [JsonPropertyName("Domain")]
        public string? Domain { get; set; }

        [JsonPropertyName("Url")]
        public string? Url { get; set; }

        [JsonPropertyName("SubDomain")]
        public string? SubDomain { get; set; }

        [JsonPropertyName("Technologies")]
        public DomainTechnology[]? Technologies { get; set; }
    }

    public class DomainTechnology
    {
        /// <summary>API confidence from 0 to 1; null when absent in older responses.</summary>
        [JsonPropertyName("confidence")]
        public double? Confidence { get; set; }

        [JsonPropertyName("Categories")]
        public string[]? Categories { get; set; }

        [JsonPropertyName("IsPremium")]
        public string? IsPremium { get; set; }

        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        [JsonPropertyName("Description")]
        public string? Description { get; set; }

        [JsonPropertyName("Link")]
        public string? Link { get; set; }

        [JsonPropertyName("Parent")]
        public string? Parent { get; set; }

        [JsonPropertyName("Tag")]
        public string? Tag { get; set; }

        [JsonPropertyName("FirstDetected")]
        public long FirstDetected { get; set; }

        [JsonPropertyName("LastDetected")]
        public long LastDetected { get; set; }
    }
}
