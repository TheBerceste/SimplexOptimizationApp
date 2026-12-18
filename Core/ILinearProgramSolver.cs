using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.Core;

/// <summary>
/// Doğrusal programlama çözücüleri için soyut arayüz (Dependency Inversion).
/// </summary>
public interface ILinearProgramSolver
{
    SimplexSolution Solve(LinearProgram problem);
}
