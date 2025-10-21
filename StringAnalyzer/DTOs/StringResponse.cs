using StringAnalyzer.Models;
using System.Text.Json.Serialization;

namespace StringAnalyzer.DTOs
{
    public class StringResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;

        [JsonPropertyName("properties")]
        public object Properties { get; set; } = new { };

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        // Helper to create the response from the model
        public static StringResponse FromModel(StringRecord r)
        {
            return new StringResponse
            {
                Id = r.Id,
                Value = r.Value,
                Properties = new
                {
                    length = r.Length,
                    is_palindrome = r.IsPalindrome,
                    unique_characters = r.UniqueCharacters,
                    word_count = r.WordCount,
                    sha256_hash = r.Sha256Hash,
                    character_frequency_map = r.CharacterFrequencyMap
                },
                CreatedAt = r.CreatedAt
            };
        }
    }
}
