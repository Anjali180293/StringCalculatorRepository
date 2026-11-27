using System;
using System.Collections.Generic;
using System.Text;
using StringCalculator.Services;
using Xunit;

namespace StringCalculator.Tests
{
    public class CalculatorServiceTests
    {
        private readonly CalculatorService _calculatorService;

        public CalculatorServiceTests()
        {
            _calculatorService = new CalculatorService();
        }

        // 1. Addition
        [Fact]
        public void Calculate_Addition_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "10+20";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(30m, result);
        }

        // 2. Subtraction
        [Fact]
        public void Calculate_Subtraction_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "20-5";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(15m, result);
        }

        // 3. Multiplication
        [Fact]
        public void Calculate_Multiplication_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "10*5";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(50m, result);
        }

        // 4. Division
        [Fact]
        public void Calculate_Division_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "20/5";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(4m, result);
        }

        // 5. Operator precedence: Multiplication first
        [Fact]
        public void Calculate_MultiplicationPrecedence_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "10+5*2";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(20m, result);
        }

        // 6. Operator precedence: Division first
        [Fact]
        public void Calculate_DivisionPrecedence_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "20-10/2";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(15m, result);
        }

        // 7. Left-to-right evaluation for addition and subtraction
        [Fact]
        public void Calculate_AdditionSubtraction_EvaluatesLeftToRight()
        {
            // Arrange
            string expression = "10-5+2";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(7m, result);
        }

        // 8. Ignore whitespace
        [Fact]
        public void Calculate_ExpressionWithWhitespace_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "10 + 20";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(30m, result);
        }

        // 9. Decimal division
        [Fact]
        public void Calculate_DecimalDivision_ReturnsCorrectResult()
        {
            // Arrange
            string expression = "1/2";

            // Act
            decimal result = _calculatorService.Calculate(expression);

            // Assert
            Assert.Equal(0.5m, result);
        }

        // 10. Empty expression
        [Fact]
        public void Calculate_EmptyExpression_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calculatorService.Calculate("")
            );
        }

        // 11. Expression ending with operator
        [Fact]
        public void Calculate_ExpressionEndingWithOperator_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calculatorService.Calculate("10+")
            );
        }

        // 12. Expression starting with operator
        [Fact]
        public void Calculate_ExpressionStartingWithOperator_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calculatorService.Calculate("*10")
            );
        }

        // 13. Consecutive operators
        [Fact]
        public void Calculate_ConsecutiveOperators_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calculatorService.Calculate("10++20")
            );
        }

        // 14. Division by zero
        [Fact]
        public void Calculate_DivisionByZero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(
                () => _calculatorService.Calculate("10/0")
            );
        }

        // 15. Number parsing overflow
        [Fact]
        public void Calculate_NumberExceedsDecimalRange_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(
                () => _calculatorService.Calculate(
                    "79228162514264337593543950336")
            );
        }

        // 16. Arithmetic overflow
        [Fact]
        public void Calculate_MultiplicationOverflow_ThrowsOverflowException()
        {
            Assert.Throws<OverflowException>(
                () => _calculatorService.Calculate(
                    "79228162514264337593543950335*2")
            );
        }

        // 17. Unsupported characters
        [Fact]
        public void Calculate_UnsupportedCharacter_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calculatorService.Calculate("10+a")
            );
        }
    }
}
