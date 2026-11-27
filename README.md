# String Calculator

A small ASP.NET Core Web API that evaluates arithmetic expressions containing whole numbers and the `+`, `-`, `*`, and `/` operators.

## Requirements

- .NET 10 SDK

## Run the API

From the repository root, run:

```bash
dotnet run --project StringCalculator/StringCalculator.csproj
```

The API listens at the address shown in the console output. In Development, the OpenAPI document is available at `/openapi/v1.json`.

## Calculate an expression

Send a `POST` request to `/Calculator/calculate` with a JSON body containing an `expression`:

```http
POST /Calculator/calculate
Content-Type: application/json

{
  "expression": "2 + 3 * 4"
}
```

Example response:

```json
{
  "expression": "2 + 3 * 4",
  "result": 14
}
```

## Approach and assumptions

The calculation logic is implemented in the service layer, separate from the HTTP controller.
The service parses the expression into numbers and operators, applies multiplication and division first, then evaluates addition and subtraction.
Operators at the same precedence level are processed from left to right. 
The controller delegates calculation to the service and returns the result or a `400 Bad Request` error for invalid input or calculation errors.

The supported input is whole numbers and `+`, `-`, `*`, and `/`; whitespace is ignored. 
The request expression is limited to 200 characters. 
Decimal points, parentheses, and unary operators are not supported. 
Division by zero and values outside the supported numeric range are treated as errors.

## Tools and resources

- C# and ASP.NET Core Web API on the .NET 10 SDK.
- ASP.NET Core OpenAPI support for the API description in Development.
- AI-assisted development tools, for unit-test generation and syntax and calculation-rule verification.

## Use of AI

AI-assisted tools supported development by helping generate unit tests and check syntax and the expression rules. 
The implementation and documented assumptions were reviewed against the project behavior.

## Future scope

A future improvement could be to add ASP.NET Core middleware for centralized exception handling. 
This would keep error-response formatting consistent across endpoints and reduce exception-handling logic in individual controllers.

## Project layout

- `StringCalculator/Controllers/CalculatorController.cs` — HTTP endpoint and request/response handling.
- `StringCalculator/Models/` — request and response models.
- `StringCalculator/Services/` — calculator service and its interface.
