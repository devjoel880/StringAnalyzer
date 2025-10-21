using StringAnalyzer.Models;
using System.Security.Cryptography;
using System.Text;

namespace StringAnalyzerAPI.Services
{
    public class StringAnalysisService
    {
        public StringRecord Analyze(string value)
        {
            //if (string.IsNullOrWhiteSpace(value))
            //    throw new ArgumentException("Input string cannot be null or empty.");

            var cleaned = value.Trim();
            var shaHash = ComputeSha256Hash(cleaned);
            var charFrequency = GetCharacterFrequency(cleaned);

            var record = new StringRecord
            {
                Id = shaHash,
                Value = cleaned,
                CreatedAt = DateTime.UtcNow,
                Length = cleaned.Length,
                IsPalindrome = IsPalindrome(cleaned),
                UniqueCharacters = charFrequency.Count,
                WordCount = CountWords(cleaned),
                Sha256Hash = shaHash,
                CharacterFrequencyMap = charFrequency
            };

            return record;
        }

        private bool IsPalindrome(string input)
        {
            var normalized = new string(input
                .Where(char.IsLetterOrDigit)
                .Select(char.ToLower)
                .ToArray());

            var reversed = new string(normalized.Reverse().ToArray());
            return normalized == reversed;
        }

        private int CountWords(string input)
        {
            return string.IsNullOrWhiteSpace(input)
                ? 0
                : input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        private Dictionary<string, int> GetCharacterFrequency(string input)
        {
            var freq = new Dictionary<string, int>();

            foreach (var ch in input)
            {
                string key = ch.ToString();
                if (freq.ContainsKey(key))
                    freq[key]++;
                else
                    freq[key] = 1;
            }

            return freq;
        }

        private string ComputeSha256Hash(string raw)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
            var sb = new StringBuilder();
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
