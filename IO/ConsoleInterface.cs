using System.Globalization;
using System.Text;
using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.IO;

/// <summary>
/// Tüm komut satırı girdi/çıktı (Console I/O) ve tablo biçimlendirme işlemlerini yönetir.
/// Çözüm algoritmasından tamamen ayrıdır.
/// </summary>
public class ConsoleInterface
{
    public void PrintHeader()
    {
        Console.WriteLine("======================================================================");
        Console.WriteLine("  SAMSUN ÜNİVERSİTESİ | ENM301 - YZM205 OPTİMİZASYON PROJESİ (2. GRUP)");
        Console.WriteLine("  Doğrusal Programlama - Big-M Simplex Çözüm Uygulaması (C# OOP)");
        Console.WriteLine("======================================================================");
    }

    public int ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("[1] 2. Grup Ana Örneğini Çöz (5 Değişken, 4 Kısıt - Elle Çözüm Doğrulama)");
        Console.WriteLine("[2] Yeni Doğrusal Programlama Problemi Gir (Manuel)");
        Console.WriteLine("[3] Dosyadan Problem Yükle ve Çöz (.txt)");
        Console.WriteLine("[4] Tüm Otomatik Test Senaryolarını Çalıştır ve Kaydet");
        Console.WriteLine("[0] Çıkış");
        Console.Write("Seçiminiz: ");

        string? input = Console.ReadLine()?.Trim();
        return int.TryParse(input, out int choice) ? choice : -1;
    }

    public LinearProgram ReadProblemFromConsole()
    {
        Console.Write("\nProblem adı: ");
        string name = Console.ReadLine()?.Trim() ?? "Manuel Problem";
        if (string.IsNullOrWhiteSpace(name)) name = "Manuel Problem";

        Console.Write("Amaç yönü (MAX / MIN): ");
        string objText = (Console.ReadLine() ?? "MAX").Trim().ToUpperInvariant();
        ObjectiveType objType = objText.StartsWith("MIN") ? ObjectiveType.Minimize : ObjectiveType.Maximize;

        int varCount = ReadPositiveInt("Karar değişkeni sayısı (ör. 5): ");
        int conCount = ReadPositiveInt("Kısıt sayısı (ör. 4): ");

        Console.WriteLine($"Amaç fonksiyonu katsayılarını boşlukla ayırarak girin ({varCount} adet, ör. 40 30 50 25 35):");
        double[] objCoeffs = ReadDoubles(varCount);

        var constraints = new List<Constraint>();
        Console.WriteLine("Her kısıt için katsayıları, işaretini (<=, >=, =) ve sağ tarafı (RHS) girin.");
        for (int i = 0; i < conCount; i++)
        {
            Console.WriteLine($"Kısıt {i + 1} (ör. 2 1 3 1 2 <= 120):");
            constraints.Add(ReadConstraint(varCount));
        }

        return new LinearProgram(name, objType, objCoeffs, constraints);
    }

    public string ReadFilePath()
    {
        Console.Write("Dosya yolu (ör. samples/group2_hand_solved_5var_4con.txt): ");
        return (Console.ReadLine() ?? string.Empty).Trim().Trim('"');
    }

    public string FormatProblemSummary(LinearProgram problem)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Problem: {problem.Name}");

        string dir = problem.Objective == ObjectiveType.Maximize ? "Max Z =" : "Min Z =";
        var objTerms = problem.ObjectiveCoefficients
            .Select((c, i) => $"{FormatNumber(c)}*X{i + 1}");
        sb.AppendLine($"  {dir} {string.Join(" + ", objTerms)}");
        sb.AppendLine("  Kısıtlar:");

        for (int i = 0; i < problem.ConstraintCount; i++)
        {
            var c = problem.Constraints[i];
            var terms = c.Coefficients.Select((a, j) => $"{FormatNumber(a)}*X{j + 1}");
            sb.AppendLine($"    ({i + 1}) {string.Join(" + ", terms)} {c.GetRelationSymbol()} {FormatNumber(c.Rhs)}");
        }
        sb.AppendLine($"    X1..X{problem.VariableCount} >= 0");
        return sb.ToString();
    }

    public string FormatSolutionReport(LinearProgram problem, SimplexSolution solution, bool includeTableaux = true)
    {
        var sb = new StringBuilder();
        sb.Append(FormatProblemSummary(problem));

        if (includeTableaux)
        {
            foreach (var snap in solution.Iterations)
            {
                sb.AppendLine();
                sb.AppendLine(snap.IterationNumber == 0
                    ? "--- Başlangıç Tablosu (İterasyon 0) ---"
                    : $"--- İterasyon {snap.IterationNumber} Tablosu ---");
                sb.Append(FormatTableau(snap));
                sb.AppendLine($"  Not: {snap.DecisionNote}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("=== ÇÖZÜM ÖZETİ ===");
        sb.AppendLine($"  Durum : {solution.Status} ({solution.Message})");

        if (solution.Status == SolutionStatus.Optimal)
        {
            sb.AppendLine($"  Z*    = {solution.ObjectiveValue.ToString("0.####", CultureInfo.InvariantCulture)}");
            sb.AppendLine("  Karar Değişkenleri:");
            foreach (var kv in solution.DecisionVariables)
                sb.AppendLine($"    {kv.Key} = {kv.Value.ToString("0.####", CultureInfo.InvariantCulture)}");

            sb.AppendLine("  Aylak / Artık / Yapay Değişkenler:");
            foreach (var kv in solution.AuxiliaryVariables)
                sb.AppendLine($"    {kv.Key} = {kv.Value.ToString("0.####", CultureInfo.InvariantCulture)}");
        }

        return sb.ToString();
    }

    public string FormatTableau(IterationSnapshot snap)
    {
        const int colWidth = 10;
        var sb = new StringBuilder();

        // Başlık satırı
        sb.Append("Temel".PadRight(8));
        foreach (var h in snap.ColumnHeaders)
            sb.Append(h.PadLeft(colWidth));
        sb.Append("RHS".PadLeft(colWidth));
        sb.Append("Ratio".PadLeft(colWidth));
        sb.AppendLine();

        sb.AppendLine(new string('-', 8 + (snap.ColumnHeaders.Count + 2) * colWidth));

        // Z satırı
        sb.Append("Z".PadRight(8));
        foreach (var zCell in snap.ZRowFormatted)
            sb.Append(zCell.PadLeft(colWidth));
        sb.Append("-".PadLeft(colWidth));
        sb.AppendLine();

        // Kısıt satırları
        int rows = snap.BasicVariables.Count;
        int cols = snap.ColumnHeaders.Count;
        for (int i = 0; i < rows; i++)
        {
            sb.Append(snap.BasicVariables[i].PadRight(8));
            for (int j = 0; j < cols; j++)
            {
                string cell = FormatNumber(snap.ConstraintMatrix[i, j]);
                if (snap.PivotRow == i && snap.PivotColumn == j)
                    cell = $"[{cell}]";
                sb.Append(cell.PadLeft(colWidth));
            }
            sb.Append(FormatNumber(snap.RhsValues[i]).PadLeft(colWidth));
            string ratioStr = snap.Ratios[i].HasValue ? FormatNumber(snap.Ratios[i]!.Value) : "-";
            sb.Append(ratioStr.PadLeft(colWidth));
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static string FormatNumber(double value)
    {
        if (Math.Abs(value) < 1e-9) return "0";
        if (Math.Abs(value - Math.Round(value)) < 1e-7)
            return Math.Round(value).ToString("0", CultureInfo.InvariantCulture);
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int val) && val > 0)
                return val;
            Console.WriteLine("Lütfen pozitif bir tam sayı girin.");
        }
    }

    private static double[] ReadDoubles(int expectedCount)
    {
        while (true)
        {
            Console.Write("> ");
            var parts = (Console.ReadLine() ?? "")
                .Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == expectedCount &&
                parts.All(p => double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out _)))
            {
                return parts.Select(p => double.Parse(p, CultureInfo.InvariantCulture)).ToArray();
            }
            Console.WriteLine($"Lütfen tam olarak {expectedCount} adet sayı girin (ondalık için nokta kullanın).");
        }
    }

    private static Constraint ReadConstraint(int expectedVars)
    {
        while (true)
        {
            Console.Write("> ");
            var parts = (Console.ReadLine() ?? "")
                .Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == expectedVars + 2 &&
                parts[expectedVars] is "<=" or ">=" or "=" &&
                parts.Take(expectedVars).All(p => double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out _)) &&
                double.TryParse(parts[expectedVars + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out double rhs))
            {
                var coeffs = parts.Take(expectedVars)
                    .Select(p => double.Parse(p, CultureInfo.InvariantCulture))
                    .ToArray();

                var rel = parts[expectedVars] switch
                {
                    "<=" => ConstraintRelation.LessThanOrEqual,
                    ">=" => ConstraintRelation.GreaterThanOrEqual,
                    _ => ConstraintRelation.Equal
                };
                return new Constraint(coeffs, rel, rhs);
            }

            Console.WriteLine($"Hatalı format. Örnek: {expectedVars} katsayı + (<= | >= | =) + RHS");
        }
    }
}
