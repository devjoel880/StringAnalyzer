using StringAnalyzer.Models;

namespace StringAnalyzer.Repositories
{
    public interface IStringRepository
    {
        void Add(StringRecord record);
        StringRecord? GetByValue(string value);
        IEnumerable<StringRecord> GetAll();
        bool Exists(string shaHash);
        void Delete(string value);
    }
}
