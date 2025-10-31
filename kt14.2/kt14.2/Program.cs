using ExpressionCalculator;

var calculator = new Calculator();

Console.WriteLine("Калькулятор арифметических выражений");
Console.WriteLine("Поддерживаемые операции: +, -, *, /, ^");
Console.WriteLine(new string('=', 50));

while (true)
{
    Console.Write("\nВведите выражение (или 'exit' для выхода): ");
    string expression = Console.ReadLine() ?? "";

    if (expression.ToLower() == "exit")
        break;

    if (string.IsNullOrWhiteSpace(expression))
        continue;

    try
    {
        double result = calculator.Calculate(expression);
        Console.WriteLine($"Результат: {result}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}