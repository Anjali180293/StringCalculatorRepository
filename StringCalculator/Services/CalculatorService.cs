using System.Globalization;
using System.Text;

namespace StringCalculator.Services
{
    public class CalculatorService : ICalculatorService
    {
        public decimal Calculate(string expression)
        {
            var numbers = new List<decimal>();
            var characters = new List<char>();
            var current = new StringBuilder();

            //Rule 1: Validate the expression
            foreach (char ch in expression)
            {
                if (char.IsWhiteSpace(ch))
                {
                    continue; // Ignore whitespace
                }
                if (char.IsAsciiDigit(ch))
                {
                    current.Append(ch);
                }
                else if ("+-*/".Contains(ch))
                {
                    if (current.Length == 0)
                    {
                        throw new ArgumentException($"Invalid character '{ch}' in expression.");
                    }
                    if (!decimal.TryParse(current.ToString(),
                        NumberStyles.None, CultureInfo.InvariantCulture, out decimal lastnumber))
                    {
                        throw new OverflowException($"Number '{current}' is too large or too small.");
                    }

                    numbers.Add(lastnumber);
                    characters.Add(ch);
                    current.Clear();
                }
            }
                //add final number
                if (current.Length == 0)
                {
                    throw new ArgumentException("Invalid expression.");
                }
                    
                if (current.Length > 0)
                {
                    if (!decimal.TryParse(current.ToString(),
                        NumberStyles.None, CultureInfo.InvariantCulture, out decimal lastnumber))
                    {
                        throw new OverflowException($"Number '{current}' is too large or too small.");
                    }
                    numbers.Add(lastnumber);
                }
            

            //Rule 2: Evaluate using operator precedence: Multiplication and Division first
            for(int i = 0; i < characters.Count; i++)
            {
                if (characters[i] == '*' || characters[i] == '/')
                {
                    decimal left = numbers[i];
                    decimal right = numbers[i + 1];
                    decimal precedenceResult;
                    if (characters[i] == '*')
                    {
                        precedenceResult = left * right;
                    }
                    else
                    {
                        if (right == 0)
                        {
                            throw new DivideByZeroException("Division by zero is not allowed.");
                        }
                        precedenceResult = left / right;
                    }
                    numbers[i] = precedenceResult;
                    numbers.RemoveAt(i + 1);
                    characters.RemoveAt(i);
                    i--; // Stay at the same index for the next iteration           
                }
            }

            //Rule 3: Evaluate addition and subtraction
            decimal result = numbers[0];
            for (int i = 0; i < characters.Count; i++)
            {

               result = characters[i]=='+'
                    ? result + numbers[i + 1]: result - numbers[i + 1];
            }
            
            return result;
        }
    }
}
