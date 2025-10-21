using StringAnalyzer.Models;
using StringAnalyzer.Repositories;

namespace StringAnalyzerAPI.Repositories
{
    public class InMemoryStringRepository : IStringRepository
    {
        // The in-memory "database"
        private readonly Dictionary<string, StringRecord> _store = new();

        public void Add(StringRecord record)
        {
            _store[record.Sha256Hash] = record;
        }

        public StringRecord? GetByValue(string value)
        {
            // Look for the string by value (case-insensitive)
            return _store.Values.FirstOrDefault(r =>
                r.Value.Equals(value, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<StringRecord> GetAll()
        {
            return _store.Values;
        }

        public bool Exists(string shaHash)
        {
            return _store.ContainsKey(shaHash);
        }

        public void Delete(string value)
        {
            var record = GetByValue(value);
            if (record != null)
            {
                _store.Remove(record.Sha256Hash);
            }
        }
    }
}
