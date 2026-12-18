using System.Globalization;
using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.IO;

/// <summary>
/// Metin tabanlı örnek girdi dosyalarından (.txt) LinearProgram nesnesi oluşturur.
/// </summary>
public static class ProblemParser
{
    public static LinearProgram ParseFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Girdi dosyası bulunamadı: {filePath}");

        var lines = File.ReadAllLines(filePath)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith('#'))
            .ToList();

        string name = Path.GetFileNameWithoutExtension(filePath);
        ObjectiveType? objective = null;
        double[]? objCoeffs = null;
        var constraints = new List<Constraint>();

        foreach (var line in lines)
        {
            if (line.StartsWith("NAME:", StringComparison.OrdinalIgnoreCase))
            {
                name = line["NAME:".Length..].Trim();
            }
            else if (line.StartsWith("OBJ:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = line["OBJ:".Length..].Trim()
                    .Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

                objective = parts[0].ToUpperInvariant() switch
                {
                    "MAX" or "MAXIMIZE" => ObjectiveType.Maximize,
                    "MIN" or "MINIMIZE" => ObjectiveType.Minimize,
                    _ => throw new FormatException($"Geçersiz amaç yönü: {parts[0]}")
                };

                objCoeffs = parts.Skip(1)
                    .Select(p => double.Parse(p, CultureInfo.InvariantCulture))
                    .ToArray();
            }
            else if (line.StartsWith("CON:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = line["CON:".Length..].Trim()
                    .Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

                int relIndex = Array.FindIndex(parts, p => p is "<=" or ">=" or "=");
                if (relIndex < 1 || relIndex != parts.Length - 2)
                    throw new FormatException($"Geçersiz kısıt satırı: {line}");

                var coeffs = parts.Take(relIndex)
                    .Select(p => double.Parse(p, CultureInfo.InvariantCulture))
                    .ToArray();

                var rel = parts[relIndex] switch
                {
                    "<=" => ConstraintRelation.LessThanOrEqual,
                    ">=" => ConstraintRelation.GreaterThanOrEqual,
                    "=" => ConstraintRelation.Equal,
                    _ => throw new FormatException($"Geçersiz ilişki: {parts[relIndex]}")
                };

                double rhs = double.Parse(parts[relIndex + 1], CultureInfo.InvariantCulture);
                constraints.Add(new Constraint(coeffs, rel, rhs));
            }
        }

        if (objective == null || objCoeffs == null)
            throw new FormatException("Dosyada 'OBJ:' satırı bulunamadı.");

        return new LinearProgram(name, objective.Value, objCoeffs, constraints);
    }
}
