using System.Text.RegularExpressions;

namespace SecantMethodNumSolJavier.UI;

public static class PreviewFormatter
{
    private static readonly Dictionary<char, char> Superscripts = new()
    {
        ['0'] = '⁰',
        ['1'] = '¹',
        ['2'] = '²',
        ['3'] = '³',
        ['4'] = '⁴',
        ['5'] = '⁵',
        ['6'] = '⁶',
        ['7'] = '⁷',
        ['8'] = '⁸',
        ['9'] = '⁹'
    };

    public static string Format(string? rawExpression)
    {
        if (string.IsNullOrWhiteSpace(rawExpression))
            return "f(x) = ...";

        // Normalize extra whitespace while preserving fractions/parentheses cleanly
        string cleaned = Regex.Replace(rawExpression.Trim(), @"\s+", " ");

        // Convert ^digits (e.g., x^2 -> x²) without altering division slashes or parentheses
        cleaned = Regex.Replace(cleaned, @"\^(\d+)", match =>
        {
            string digits = match.Groups[1].Value;
            return new string(digits.Select(c => Superscripts.TryGetValue(c, out char sup) ? sup : c).ToArray());
        });

        return $"f(x) = {cleaned}";
    }
}