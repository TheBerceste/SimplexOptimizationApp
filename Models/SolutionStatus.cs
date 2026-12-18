namespace SimplexOptimizationApp.Models;

/// <summary>
/// Simplex algoritmasının sonlanma durumunu temsil eder.
/// </summary>
public enum SolutionStatus
{
    Optimal,
    Unbounded,
    Infeasible,
    MaxIterationsReached
}
