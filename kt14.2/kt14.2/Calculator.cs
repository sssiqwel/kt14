namespace ExpressionCalculator
{
    public class Calculator
    {
        private readonly Dictionary<char, int> _operatorsPriority = new Dictionary<char, int>
        {
            {'+', 1}, {'-', 1}, {'*', 2}, {'/', 2}, {'^', 3}
        };

        public double Calculate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Выражение не может быть пустым.");

            string postfix = ConvertToPostfix(expression);
            return EvaluatePostfix(postfix);
        }

        private string ConvertToPostfix(string infix)
        {
            Stack<char> stack = new Stack<char>();
            List<string> output = new List<string>();
            string number = "";

            for (int i = 0; i < infix.Length; i++)
            {
                char c = infix[i];

                if (char.IsDigit(c) || c == '.')
                {
                    number += c;
                }
                else
                {
                    if (!string.IsNullOrEmpty(number))
                    {
                        output.Add(number);
                        number = "";
                    }

                    if (_operatorsPriority.ContainsKey(c))
                    {
                        while (stack.Count > 0 && stack.Peek() != '(' &&
                               _operatorsPriority[stack.Peek()] >= _operatorsPriority[c])
                        {
                            output.Add(stack.Pop().ToString());
                        }
                        stack.Push(c);
                    }
                    else if (c == '(')
                    {
                        stack.Push(c);
                    }
                    else if (c == ')')
                    {
                        while (stack.Count > 0 && stack.Peek() != '(')
                        {
                            output.Add(stack.Pop().ToString());
                        }
                        if (stack.Count == 0) throw new ArgumentException("Несогласованные скобки");
                        stack.Pop();
                    }
                    else if (!char.IsWhiteSpace(c))
                    {
                        throw new ArgumentException($"Недопустимый символ: {c}");
                    }
                }
            }

            if (!string.IsNullOrEmpty(number))
                output.Add(number);

            while (stack.Count > 0)
            {
                char op = stack.Pop();
                if (op == '(') throw new ArgumentException("Несогласованные скобки");
                output.Add(op.ToString());
            }

            return string.Join(" ", output);
        }

        private double EvaluatePostfix(string postfix)
        {
            Stack<double> stack = new Stack<double>();
            string[] tokens = postfix.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else if (_operatorsPriority.ContainsKey(token[0]))
                {
                    if (stack.Count < 2) throw new ArgumentException("Недостаточно операндов");

                    double b = stack.Pop();
                    double a = stack.Pop();
                    double result = token[0] switch
                    {
                        '+' => a + b,
                        '-' => a - b,
                        '*' => a * b,
                        '/' => b != 0 ? a / b : throw new DivideByZeroException("Деление на ноль"),
                        '^' => Math.Pow(a, b),
                        _ => throw new ArgumentException($"Неизвестный оператор: {token[0]}")
                    };
                    stack.Push(result);
                }
            }

            if (stack.Count != 1) throw new ArgumentException("Некорректное выражение");
            return stack.Pop();
        }
    }
}