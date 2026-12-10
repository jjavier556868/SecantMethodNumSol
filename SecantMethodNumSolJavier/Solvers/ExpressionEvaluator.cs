using System.Globalization;
using System.Text;

namespace SecantMethodNumSolJavier.Solvers;

public sealed class ExpressionEvaluator
{
    private readonly string _expression;
    private int _pos;

    public ExpressionEvaluator(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new ArgumentException("Function f(x) cannot be empty.");

        _expression = expression.Trim();
    }

    public double Evaluate(double xValue)
    {
        _pos = 0;
        double result = ParseExpression(xValue);
        SkipWhitespace();

        if (_pos < _expression.Length)
            throw new FormatException($"Unexpected character '{_expression[_pos]}' at position {_pos + 1} in f(x).");

        if (double.IsNaN(result) || double.IsInfinity(result))
            throw new ArithmeticException($"Evaluating f(x) at x = {xValue} produced an undefined/infinite value.");

        return result;
    }

    private double ParseExpression(double x)
    {
        double value = ParseTerm(x);

        while (true)
        {
            SkipWhitespace();
            if (Match('+'))
                value += ParseTerm(x);
            else if (Match('-'))
                value -= ParseTerm(x);
            else
                break;
        }

        return value;
    }

    private double ParseTerm(double x)
    {
        double value = ParsePower(x);

        while (true)
        {
            SkipWhitespace();
            if (Match('*'))
            {
                value *= ParsePower(x);
            }
            else if (Match('/'))
            {
                double divisor = ParsePower(x);
                if (Math.Abs(divisor) < 1e-15)
                    throw new DivideByZeroException("Division by zero occurred while evaluating f(x).");
                value /= divisor;
            }
            else if (PeekStartsFactor())
            {
                throw new FormatException("Implicit multiplication is not supported (e.g., use '2*x' instead of '2x').");
            }
            else
            {
                break;
            }
        }

        return value;
    }

    private double ParsePower(double x)
    {
        double baseVal = ParseUnary(x);
        SkipWhitespace();

        if (Match('^'))
        {
            double exponent = ParsePower(x);
            return Math.Pow(baseVal, exponent);
        }

        return baseVal;
    }

    private double ParseUnary(double x)
    {
        SkipWhitespace();
        if (Match('+'))
            return ParseUnary(x);
        if (Match('-'))
            return -ParseUnary(x);

        return ParsePrimary(x);
    }

    private double ParsePrimary(double x)
    {
        SkipWhitespace();

        if (_pos >= _expression.Length)
            throw new FormatException("Unexpected end of expression in f(x).");

        if (Match('('))
        {
            double inner = ParseExpression(x);
            SkipWhitespace();
            if (!Match(')'))
                throw new FormatException("Missing closing parenthesis ')' in f(x).");
            return inner;
        }

        if (char.IsDigit(_expression[_pos]) || _expression[_pos] == '.')
        {
            var sb = new StringBuilder();
            bool hasDot = false;

            while (_pos < _expression.Length)
            {
                char c = _expression[_pos];
                if (char.IsDigit(c))
                {
                    sb.Append(c);
                    _pos++;
                }
                else if (c == '.' && !hasDot)
                {
                    hasDot = true;
                    sb.Append(c);
                    _pos++;
                }
                else
                {
                    break;
                }
            }

            if (!double.TryParse(sb.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                throw new FormatException($"Invalid number '{sb}' in f(x).");

            return number;
        }

        if (char.IsLetter(_expression[_pos]))
        {
            var sb = new StringBuilder();
            while (_pos < _expression.Length && (char.IsLetterOrDigit(_expression[_pos]) || _expression[_pos] == '_'))
            {
                sb.Append(_expression[_pos]);
                _pos++;
            }

            string token = sb.ToString().ToLowerInvariant();
            if (token == "x")
                return x;

            if (token == "e")
                return Math.E;

            if (token == "pi")
                return Math.PI;

            SkipWhitespace();
            if (!Match('('))
                throw new FormatException($"Unknown identifier or missing '(' after '{token}' in f(x).");

            double arg = ParseExpression(x);
            SkipWhitespace();
            if (!Match(')'))
                throw new FormatException($"Missing closing ')' after function '{token}' argument.");

            return token switch
            {
                "sin" => Math.Sin(arg),
                "cos" => Math.Cos(arg),
                "tan" => Math.Tan(arg),
                "exp" => Math.Exp(arg),
                "sqrt" => arg < 0 ? throw new ArithmeticException("Square root of a negative number in f(x).") : Math.Sqrt(arg),
                "abs" => Math.Abs(arg),
                "ln" or "log" => arg <= 0 ? throw new ArithmeticException("Logarithm of non-positive number in f(x).") : Math.Log(arg),
                "log10" => arg <= 0 ? throw new ArithmeticException("Log10 of non-positive number in f(x).") : Math.Log10(arg),
                _ => throw new FormatException($"Unsupported function '{token}' in f(x).")
            };
        }

        throw new FormatException($"Unexpected token '{_expression[_pos]}' in f(x).");
    }

    private bool PeekStartsFactor()
    {
        if (_pos >= _expression.Length)
            return false;

        char c = _expression[_pos];
        return char.IsLetterOrDigit(c) || c == '(';
    }

    private bool Match(char expected)
    {
        if (_pos < _expression.Length && _expression[_pos] == expected)
        {
            _pos++;
            return true;
        }
        return false;
    }

    private void SkipWhitespace()
    {
        while (_pos < _expression.Length && char.IsWhiteSpace(_expression[_pos]))
            _pos++;
    }
}