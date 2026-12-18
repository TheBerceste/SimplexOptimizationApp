namespace SimplexOptimizationApp.Models;

/// <summary>
/// Simplex çözüm motorunun döndürdüğü sonuç nesnesi (I/O katmanından bağımsız).
/// </summary>
public class SimplexSolution
{
    public SolutionStatus Status { get; }
    public double ObjectiveValue { get; }
    public IReadOnlyDictionary<string, double> DecisionVariables { get; }
    public IReadOnlyDictionary<string, double> AuxiliaryVariables { get; }
    public IReadOnlyList<IterationSnapshot> Iterations { get; }
    public string Message { get; }

    public SimplexSolution(
        SolutionStatus status,
        double objectiveValue,
        Dictionary<string, double> decisionVariables,
        Dictionary<string, double> auxiliaryVariables,
        List<IterationSnapshot> iterations,
        string message)
    {
        Status = status;
        ObjectiveValue = objectiveValue;
        DecisionVariables = new Dictionary<string, double>(decisionVariables);
        AuxiliaryVariables = new Dictionary<string, double>(auxiliaryVariables);
        Iterations = iterations.AsReadOnly();
        Message = message;
    }
}
