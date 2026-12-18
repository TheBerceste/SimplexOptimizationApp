using System.Globalization;
using System.Text;
using SimplexOptimizationApp.Core;
using SimplexOptimizationApp.IO;
using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.Testing;

/// <summary>
/// Tüm örnek problemleri çalıştırır, beklenen ve gerçekleşen sonuçları karşılaştırır
/// ve sonucu dosyaya (outputs/test_results.txt) kaydeder.
/// </summary>
public class TestRunner
{
    private const double Tolerance = 1e-4;
    private readonly ILinearProgramSolver _solver;
    private readonly ConsoleInterface _ui;

    public TestRunner(ILinearProgramSolver solver, ConsoleInterface ui)
    {
        _solver = solver;
        _ui = ui;
    }

    public static List<TestCase> GetDefaultTestCases(string baseDir)
    {
        string samplesDir = Path.Combine(baseDir, "samples");
        return new List<TestCase>
        {
            new TestCase(
                id: "TEST-1",
                description: "2. Grup Elle Çözümlü Ana Örnek (5 Değişken, 4 Kısıt, Max)",
                sampleFilePath: Path.Combine(samplesDir, "group2_hand_solved_5var_4con.txt"),
                expectedStatus: SolutionStatus.Optimal,
                expectedObjective: 26000.0 / 11.0,
                expectedVariables: new Dictionary<string, double>
                {
                    ["X1"] = 180.0 / 11.0,
                    ["X2"] = 210.0 / 11.0,
                    ["X3"] = 250.0 / 11.0,
                    ["X4"] = 0.0,
                    ["X5"] = 0.0
                }),

            new TestCase(
                id: "TEST-2",
                description: "Big-M Minimizasyon (>= ve = Kısıtları, 5 Değişken, 4 Kısıt)",
                sampleFilePath: Path.Combine(samplesDir, "bigm_minimization.txt"),
                expectedStatus: SolutionStatus.Optimal,
                expectedObjective: 14.0,
                expectedVariables: new Dictionary<string, double>
                {
                    ["X1"] = 2.0,
                    ["X2"] = 2.0,
                    ["X3"] = 0.0,
                    ["X4"] = 0.0,
                    ["X5"] = 0.0
                }),

            new TestCase(
                id: "TEST-3",
                description: "Sınırsız Çözüm Kontrolü (Unbounded)",
                sampleFilePath: Path.Combine(samplesDir, "unbounded_example.txt"),
                expectedStatus: SolutionStatus.Unbounded),

            new TestCase(
                id: "TEST-4",
                description: "Çözümsüz Problem Kontrolü (Big-M Infeasible)",
                sampleFilePath: Path.Combine(samplesDir, "infeasible_example.txt"),
                expectedStatus: SolutionStatus.Infeasible)
        };
    }

    public bool RunAllAndSave(string baseDir, string outputPath)
    {
        var cases = GetDefaultTestCases(baseDir);
        var fullLog = new StringBuilder();
        int passed = 0;

        fullLog.AppendLine("======================================================================");
        fullLog.AppendLine("  ENM301 / YZM205 - SIMPLEX OTOMATİK TEST VE DOĞRULAMA RAPORU");
        fullLog.AppendLine($"  Tarih: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        fullLog.AppendLine("======================================================================");

        foreach (var tc in cases)
        {
            var problem = ProblemParser.ParseFile(tc.SampleFilePath);
            var solution = _solver.Solve(problem);

            bool statusOk = solution.Status == tc.ExpectedStatus;
            bool objOk = !tc.ExpectedObjective.HasValue ||
                         Math.Abs(solution.ObjectiveValue - tc.ExpectedObjective.Value) <= Tolerance;
            bool varsOk = true;

            if (tc.ExpectedVariables != null && solution.Status == SolutionStatus.Optimal)
            {
                foreach (var expected in tc.ExpectedVariables)
                {
                    if (!solution.DecisionVariables.TryGetValue(expected.Key, out double actual) ||
                        Math.Abs(actual - expected.Value) > Tolerance)
                    {
                        varsOk = false;
                        break;
                    }
                }
            }

            bool ok = statusOk && objOk && varsOk;
            if (ok) passed++;

            fullLog.AppendLine();
            fullLog.AppendLine($"[{tc.Id}] {tc.Description} -> {(ok ? "BAŞARILI (PASS)" : "BAŞARISIZ (FAIL)")}");
            fullLog.AppendLine($"  Beklenen Durum     : {tc.ExpectedStatus}");
            fullLog.AppendLine($"  Gerçekleşen Durum  : {solution.Status}");
            if (tc.ExpectedObjective.HasValue)
            {
                fullLog.AppendLine($"  Beklenen Z*        : {tc.ExpectedObjective.Value.ToString("0.####", CultureInfo.InvariantCulture)}");
                fullLog.AppendLine($"  Gerçekleşen Z*     : {solution.ObjectiveValue.ToString("0.####", CultureInfo.InvariantCulture)}");
            }
            fullLog.AppendLine();
            fullLog.Append(_ui.FormatSolutionReport(problem, solution, includeTableaux: true));
            fullLog.AppendLine("----------------------------------------------------------------------");
        }

        fullLog.AppendLine();
        fullLog.AppendLine($"TOPLAM SONUÇ: {passed}/{cases.Count} test başarıyla geçti.");

        string? outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir))
            Directory.CreateDirectory(outDir);

        File.WriteAllText(outputPath, fullLog.ToString(), Encoding.UTF8);
        Console.WriteLine(fullLog.ToString());
        Console.WriteLine($"Test çıktıları kaydedildi: {outputPath}");

        return passed == cases.Count;
    }
}
