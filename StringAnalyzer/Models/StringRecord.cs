using System.Text.Json.Serialization;

namespace StringAnalyzer.Models
{
    public class StringRecord
    {
        public string Id { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public int Length { get; set; }
        public bool IsPalindrome { get; set; }
        public int UniqueCharacters { get; set; }

        
        public int WordCount { get; set; }

        
        public string Sha256Hash { get; set; } = string.Empty;

        
        [JsonPropertyName("character_frequency_map")]
        public Dictionary<string, int> CharacterFrequencyMap { get; set; } = new();
    }
}

