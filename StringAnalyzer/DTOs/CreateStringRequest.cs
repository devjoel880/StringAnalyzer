using System.ComponentModel.DataAnnotations;

namespace StringAnalyzer.DTOs
{
    public class CreateStringRequest
    {
        [Required]
        public string? Value { get; set; }
    }
}

