namespace SimplexOptimizationApp.Models;

/// <summary>
/// Simplex algoritmasının tek bir iterasyonundaki tablo durumunun anlık görüntüsü.
/// </summary>
public class IterationSnapshot
{
    public int IterationNumber { get; }
    public IReadOnlyList<string> ColumnHeaders { get; }
    public IReadOnlyList<string> BasicVariables { get; }
    public IReadOnlyList<string> ZRowFormatted { get; }
    public double[,] ConstraintMatrix { get; }
    public double[] RhsValues { get; }
    public double?[] Ratios { get; }
    public int? PivotRow { get; }
    public int? PivotColumn { get; }
    public string DecisionNote { get; }

    public IterationSnapshot(
        int iterationNumber,
        string[] columnHeaders,
        string[] basicVariables,
        string[] zRowFormatted,
        double[,] constraintMatrix,
        double[] rhsValues,
        double?[] ratios,
        int? pivotRow,
        int? pivotColumn,
        string decisionNote)
    {
        IterationNumber = iterationNumber;
        ColumnHeaders = (string[])columnHeaders.Clone();
        BasicVariables = (string[])basicVariables.Clone();
        ZRowFormatted = (string[])zRowFormatted.Clone();
        ConstraintMatrix = (double[,])constraintMatrix.Clone();
        RhsValues = (double[])rhsValues.Clone();
        Ratios = (double?[])ratios.Clone();
        PivotRow = pivotRow;
        PivotColumn = pivotColumn;
        DecisionNote = decisionNote;
    }
}
