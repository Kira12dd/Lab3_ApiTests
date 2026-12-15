using System.Text.Json.Serialization;

namespace Lab3_ApiTests.Models.Cataas
{
    public class Cat
    {
        [JsonPropertyName("id")]
        public string? PublicId { get; set; }

        [JsonPropertyName("_id")]
        public string? InternalId { get; set; }

        [JsonPropertyName("tags")]
        public List<string>? Tags { get; set; }

        [JsonPropertyName("mimetype")]
        public string? MimeType { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonIgnore]
        public string Id => !string.IsNullOrEmpty(PublicId) ? PublicId : InternalId ?? string.Empty;
    }

}
