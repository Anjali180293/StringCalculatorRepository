using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StringCalculator.Controllers;
using StringCalculator.Models;
using StringCalculator.Services;
using Xunit;

namespace StringCalculator.Tests
{
    public class CalculatorControllerTests
    {
        private readonly Mock<ICalculatorService> _calculatorServiceMock;
        private readonly CalculatorController _controller;

        public CalculatorControllerTests()
        {
            _calculatorServiceMock = new Mock<ICalculatorService>();
            _controller = new CalculatorController(_calculatorServiceMock.Object);
        }

        //1.Susccessful Calculation test
        [Fact]
        public void Calculate_ValidExpression_ReturnsOkResult()
        {
            // Arrange
            var request = new CalculateRequest
            {
                Expression = "10+20"
            };

            _calculatorServiceMock
                .Setup(x => x.Calculate("10+20"))
                .Returns(30m);

            // Act
            var result = _controller.Calculate(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var response = Assert.IsType<CalculateResponse>(
                okResult.Value);

            Assert.Equal("10+20", response.Expression);
            Assert.Equal(30m, response.Result);
        }

        // 2. Invalid expression
        [Fact]
        public void Calculate_InvalidExpression_ReturnsBadRequest()
        {
            // Arrange
            var request = new CalculateRequest
            {
                Expression = "10+abc"
            };

            _calculatorServiceMock
                .Setup(x => x.Calculate("10+abc"))
                .Throws(new ArgumentException("Invalid expression"));

            // Act
            var result = _controller.Calculate(request);

            // Assert
            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(400, badRequest.StatusCode);
        }

        // 3. Division by zero
        [Fact]
        public void Calculate_DivideByZero_ReturnsBadRequest()
        {
            // Arrange
            var request = new CalculateRequest
            {
                Expression = "10/0"
            };

            _calculatorServiceMock
                .Setup(x => x.Calculate("10/0"))
                .Throws(new DivideByZeroException());

            // Act
            var result = _controller.Calculate(request);

            // Assert
            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(400, badRequest.StatusCode);
        }

        // 4. Overflow exception
        [Fact]
        public void Calculate_Overflow_ReturnsBadRequest()
        {
            // Arrange
            var request = new CalculateRequest
            {
                Expression = "999999999999999999"
            };

            _calculatorServiceMock
                .Setup(x => x.Calculate(request.Expression))
                .Throws(new OverflowException());

            // Act
            var result = _controller.Calculate(request);

            // Assert
            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(400, badRequest.StatusCode);
        }

    }
}
