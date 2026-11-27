namespace StringCalculator.Models
{
    public class CalculateResponse
    {
        public string Expression { get; set; } = string.Empty;
        public decimal Result { get; set; }
    }
}
