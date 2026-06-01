using System.Text.Json.Serialization;

namespace CatApplication.Models
{
    public class CatBreedDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("origin")]
        public string? Origin { get; set; }
        [JsonPropertyName("temperament")]
        public string? Temperament { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
}
