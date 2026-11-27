using System.ComponentModel.DataAnnotations;

namespace StringCalculator.Models
{
    public class CalculateRequest
    {
        [Required(ErrorMessage = "Expression is required.")]
        [StringLength(200, ErrorMessage = "Expression cannot exceed 200 characters.")]
        [RegularExpression(@"^[0-9+\-*/\s]+$",ErrorMessage = "Only numbers and +, -, *, / operators are allowed.")]
        public string Expression { get; set; } = string.Empty;
    }
}
