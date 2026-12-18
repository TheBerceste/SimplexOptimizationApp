using System.Text;
using SimplexOptimizationApp.Core;
using SimplexOptimizationApp.IO;
using SimplexOptimizationApp.Testing;

namespace SimplexOptimizationApp;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        ILinearProgramSolver solver = new BigMSimplexSolver();
        var ui = new ConsoleInterface();
        string baseDir = ResolveProjectBaseDirectory();

        // Komut satırı argümanları: --test veya --file <yol>
        if (args.Length > 0)
        {
            if (args[0].Equals("--test", StringComparison.OrdinalIgnoreCase))
            {
                var runner = new TestRunner(solver, ui);
                string outputPath = Path.Combine(baseDir, "outputs", "test_results.txt");
                bool allPassed = runner.RunAllAndSave(baseDir, outputPath);
                return allPassed ? 0 : 1;
            }

            if (args[0].Equals("--file", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
            {
                var problem = ProblemParser.ParseFile(args[1]);
                var solution = solver.Solve(problem);
                Console.WriteLine(ui.FormatSolutionReport(problem, solution, includeTableaux: true));
                return 0;
            }
        }

        // Etkileşimli konsol menüsü
        ui.PrintHeader();
        while (true)
        {
            int choice = ui.ShowMainMenu();
            try
            {
                switch (choice)
                {
                    case 1:
                        string mainSample = Path.Combine(baseDir, "samples", "group2_hand_solved_5var_4con.txt");
                        var group2Problem = ProblemParser.ParseFile(mainSample);
                        var group2Solution = solver.Solve(group2Problem);
                        Console.WriteLine();
                        Console.WriteLine(ui.FormatSolutionReport(group2Problem, group2Solution, includeTableaux: true));
                        break;

                    case 2:
                        var manualProblem = ui.ReadProblemFromConsole();
                        var manualSolution = solver.Solve(manualProblem);
                        Console.WriteLine();
                        Console.WriteLine(ui.FormatSolutionReport(manualProblem, manualSolution, includeTableaux: true));
                        break;

                    case 3:
                        string path = ui.ReadFilePath();
                        if (!Path.IsPathRooted(path) && !File.Exists(path))
                            path = Path.Combine(baseDir, path);
                        var fileProblem = ProblemParser.ParseFile(path);
                        var fileSolution = solver.Solve(fileProblem);
                        Console.WriteLine();
                        Console.WriteLine(ui.FormatSolutionReport(fileProblem, fileSolution, includeTableaux: true));
                        break;

                    case 4:
                        var runner = new TestRunner(solver, ui);
                        string outputPath = Path.Combine(baseDir, "outputs", "test_results.txt");
                        runner.RunAllAndSave(baseDir, outputPath);
                        break;

                    case 0:
                        Console.WriteLine("Program kapatılıyor...");
                        return 0;

                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen 0-4 arasında bir değer girin.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }
        }
    }

    private static string ResolveProjectBaseDirectory()
    {
        if (Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "samples")))
            return Directory.GetCurrentDirectory();

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "samples")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
