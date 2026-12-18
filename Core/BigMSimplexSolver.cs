using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.Core;

/// <summary>
/// Big-M Simplex algoritmasını uygulayan çözüm motoru.
/// Girdi/Çıktı (Console/Dosya) işlemlerinden tamamen bağımsızdır.
/// </summary>
public class BigMSimplexSolver : ILinearProgramSolver
{
    private readonly int _maxIterations;

    public BigMSimplexSolver(int maxIterations = 200)
    {
        _maxIterations = maxIterations;
    }

    public SimplexSolution Solve(LinearProgram problem)
    {
        ArgumentNullException.ThrowIfNull(problem);

        var tableau = new SimplexTableau(problem);
        var snapshots = new List<IterationSnapshot>();

        for (int iter = 0; iter < _maxIterations; iter++)
        {
            int pivotCol = tableau.FindEnteringColumn();

            // 1) Optimallik kontrolü: Z satırında negatif katsayı kalmadıysa dur
            if (pivotCol == -1)
            {
                var emptyRatios = new double?[tableau.RowCount];

                if (tableau.HasPositiveArtificialInBasis())
                {
                    snapshots.Add(tableau.CreateSnapshot(
                        iter, null, null, emptyRatios,
                        "Yapay değişken temelde pozitif değerle kaldı -> Çözüm YOK (Infeasible)."));

                    var (dVars, aVars) = tableau.ExtractVariables();
                    return new SimplexSolution(
                        SolutionStatus.Infeasible,
                        double.NaN,
                        dVars,
                        aVars,
                        snapshots,
                        "Problem çözümsüzdür (Infeasible): Kısıtlar aynı anda sağlanamıyor.");
                }

                snapshots.Add(tableau.CreateSnapshot(
                    iter, null, null, emptyRatios,
                    "Z satırındaki tüm indirgenmiş maliyet katsayıları >= 0 -> Optimal çözüme ulaşıldı."));

                var (decisionVars, auxVars) = tableau.ExtractVariables();
                double optZ = tableau.GetObjectiveValue(problem.Objective);
                return new SimplexSolution(
                    SolutionStatus.Optimal,
                    optZ,
                    decisionVars,
                    auxVars,
                    snapshots,
                    "Optimal çözüme başarıyla ulaşıldı.");
            }

            // 2) Oran testi: Çıkan değişkeni (pivot satırı) seç
            int pivotRow = tableau.FindLeavingRow(pivotCol, out double?[] ratios);
            string enteringName = tableau.GetColumnHeader(pivotCol);

            if (pivotRow == -1)
            {
                snapshots.Add(tableau.CreateSnapshot(
                    iter, null, pivotCol, ratios,
                    $"Giren değişken {enteringName} sütununda pozitif eleman yok -> Sınırsız çözüm (Unbounded)."));

                var (dVars, aVars) = tableau.ExtractVariables();
                return new SimplexSolution(
                    SolutionStatus.Unbounded,
                    problem.Objective == ObjectiveType.Maximize
                        ? double.PositiveInfinity
                        : double.NegativeInfinity,
                    dVars,
                    aVars,
                    snapshots,
                    $"Problem sınırsızdır (Unbounded): {enteringName} sınırsız büyütülebilir.");
            }

            string leavingName = tableau.GetBasicVariableName(pivotRow);
            string note = $"Pivot kararı: En negatif Z katsayısı {tableau.GetZEntry(pivotCol)} -> " +
                          $"Giren: {enteringName}, Çıkan: {leavingName} (min oran = {ratios[pivotRow]:0.##}).";

            snapshots.Add(tableau.CreateSnapshot(iter, pivotRow, pivotCol, ratios, note));

            // 3) Gauss-Jordan pivot işlemi
            tableau.Pivot(pivotRow, pivotCol);
        }

        var (fallbackDec, fallbackAux) = tableau.ExtractVariables();
        return new SimplexSolution(
            SolutionStatus.MaxIterationsReached,
            double.NaN,
            fallbackDec,
            fallbackAux,
            snapshots,
            $"Maksimum iterasyon sınırına ({_maxIterations}) ulaşıldı.");
    }
}
