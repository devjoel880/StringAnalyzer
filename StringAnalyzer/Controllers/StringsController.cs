using Microsoft.AspNetCore.Mvc;
using StringAnalyzer.DTOs;
using StringAnalyzer.Repositories;
using StringAnalyzerAPI.Services;
using System.Text.Json;

namespace StringAnalyzer.Controllers
{
    [ApiController]
    [Route("strings")]
    public class StringsController : Controller
    {
        private readonly StringAnalysisService _stringService;
        private readonly IStringRepository _repository;

        public StringsController(StringAnalysisService stringService, IStringRepository repository)
        {
            _stringService = stringService;
            _repository = repository;
        }

        [HttpPost]
        public IActionResult CreateString([FromBody] CreateStringRequest request)
        {

            // Validation....
            if (request.Value is not string)
                return UnprocessableEntity(new { error = "value must be a string" });

            if (request.Value == null)
                return BadRequest(new { error = "Invalid request body or missing 'value' field." });

            // Analyze string
            var record = _stringService.Analyze(request.Value);

            // Check if already exists
            if (_repository.Exists(record.Sha256Hash))
                return Conflict(new { error = "String already exists in the system" });

            // Save to repository
            _repository.Add(record);

            // Prepare response
            var response = StringResponse.FromModel(record);


            return CreatedAtAction(nameof(GetString), new { value = record.Value }, response);
        }


        [HttpGet("{value}")]
        public IActionResult GetString(string value)
        {
            var record = _repository.GetByValue(value);
            if (record == null)
                return NotFound(new { error = "String not found" });

            var response = StringResponse.FromModel(record);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllStrings(
                    [FromQuery(Name = "is_palindrome")] bool? isPalindrome,
                    [FromQuery(Name = "min_length")] int? minLength,
                    [FromQuery(Name = "max_length")] int? maxLength,
                    [FromQuery(Name = "word_count")] int? wordCount,
                    [FromQuery(Name = "contains_character")] string? containsCharacter)
        {
            
            try
            {
                // Get all strings
                var allStrings = _repository.GetAll();

                // Apply filters dynamically
                var filtered = allStrings.AsQueryable();

                if (isPalindrome.HasValue)
                    filtered = filtered.Where(s => s.IsPalindrome == isPalindrome.Value);

                if (minLength.HasValue)
                    filtered = filtered.Where(s => s.Length >= minLength.Value);

                if (maxLength.HasValue)
                    filtered = filtered.Where(s => s.Length <= maxLength.Value);

                if (wordCount.HasValue)
                    filtered = filtered.Where(s => s.WordCount == wordCount.Value);

                if (!string.IsNullOrEmpty(containsCharacter))
                {
                    if (containsCharacter.Length != 1)
                        return BadRequest(new { error = "'contains_character' must be a single character" });

                    var ch = containsCharacter[0];
                    filtered = filtered.Where(s => s.Value.Contains(ch, StringComparison.OrdinalIgnoreCase));
                }

                // Build response list
                var responseData = filtered
                    .Select(StringResponse.FromModel)
                    .ToList();

                // Build final response object
                var response = new
                {
                    data = responseData,
                    count = responseData.Count,
                    filters_applied = new
                    {
                        is_palindrome = isPalindrome,
                        min_length = minLength,
                        max_length = maxLength,
                        word_count = wordCount,
                        contains_character = containsCharacter
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Handle bad query parameters
                return BadRequest(new { error = "Invalid query parameter values or types", details = ex.Message });
            }
        }


        [HttpGet("filter-by-natural-language")]
        public IActionResult FilterByNaturalLanguage([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { error = "Missing or empty 'query' parameter" });

            // Try to interpret the natural language query
            var parsedFilters = ParseNaturalLanguageQuery(query);

            if (parsedFilters == null)
                return BadRequest(new { error = "Unable to parse natural language query" });

            if (parsedFilters.Conflicting)
                return UnprocessableEntity(new { error = "Query parsed but resulted in conflicting filters" });

            // Get all strings
            var allStrings = _repository.GetAll().AsQueryable();

            // Apply filters based on parsed filters
            if (parsedFilters.IsPalindrome.HasValue)
                allStrings = allStrings.Where(s => s.IsPalindrome == parsedFilters.IsPalindrome.Value);

            if (parsedFilters.MinLength.HasValue)
                allStrings = allStrings.Where(s => s.Length >= parsedFilters.MinLength.Value);

            if (parsedFilters.MaxLength.HasValue)
                allStrings = allStrings.Where(s => s.Length <= parsedFilters.MaxLength.Value);

            if (parsedFilters.WordCount.HasValue)
                allStrings = allStrings.Where(s => s.WordCount == parsedFilters.WordCount.Value);

            if (!string.IsNullOrEmpty(parsedFilters.ContainsCharacter))
                allStrings = allStrings.Where(s =>
                    s.Value.Contains(parsedFilters.ContainsCharacter, StringComparison.OrdinalIgnoreCase));

            var responseData = allStrings.Select(StringResponse.FromModel).ToList();

            var response = new
            {
                data = responseData,
                count = responseData.Count,
                interpreted_query = new
                {
                    original = query,
                    parsed_filters = new
                    {
                        word_count = parsedFilters.WordCount,
                        is_palindrome = parsedFilters.IsPalindrome,
                        min_length = parsedFilters.MinLength,
                        max_length = parsedFilters.MaxLength,
                        contains_character = parsedFilters.ContainsCharacter
                    }
                }
            };

            return Ok(response);
        }
        private NaturalLanguageFilters? ParseNaturalLanguageQuery(string query)
        {
            var text = query.ToLower().Trim();
            var filters = new NaturalLanguageFilters();

            try
            {
                // Match basic phrases
                if (text.Contains("palindromic") || text.Contains("palindrome"))
                    filters.IsPalindrome = true;

                if (text.Contains("single word") || text.Contains("one word"))
                    filters.WordCount = 1;

                if (text.Contains("longer than"))
                {
                    // extract number
                    var match = System.Text.RegularExpressions.Regex.Match(text, @"longer than (\d+)");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int minLen))
                        filters.MinLength = minLen + 1;
                }

                if (text.Contains("shorter than"))
                {
                    var match = System.Text.RegularExpressions.Regex.Match(text, @"shorter than (\d+)");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int maxLen))
                        filters.MaxLength = maxLen - 1;
                }

                if (text.Contains("containing the letter"))
                {
                    var match = System.Text.RegularExpressions.Regex.Match(text, @"containing the letter (\w)");
                    if (match.Success)
                        filters.ContainsCharacter = match.Groups[1].Value;
                }

                if (text.Contains("contain the first vowel"))
                    filters.ContainsCharacter = "a"; // simple heuristic

                // If no recognizable pattern found
                if (filters.IsPalindrome == null &&
                    filters.MinLength == null &&
                    filters.MaxLength == null &&
                    filters.WordCount == null &&
                    filters.ContainsCharacter == null)
                    return null;

                // (optional) check for conflicts, e.g., "longer than 10" and "shorter than 5"
                if (filters.MinLength.HasValue && filters.MaxLength.HasValue && filters.MinLength > filters.MaxLength)
                    filters.Conflicting = true;

                return filters;
            }
            catch
            {
                return null;
            }
        }

        [HttpDelete("{string_value}")]
        public IActionResult DeleteString(string string_value)
        {
            var record = _repository.GetByValue(string_value);
            if (record == null)
                return NotFound(new { error = "String not found" });
            _repository.Delete(string_value);
            return NoContent();
        }



    }
}
