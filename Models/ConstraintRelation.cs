namespace SimplexOptimizationApp.Models;

/// <summary>
/// Bir doğrusal kısıtın eşitsizlik / eşitlik türünü belirtir.
/// </summary>
public enum ConstraintRelation
{
    LessThanOrEqual,    // <=
    GreaterThanOrEqual, // >=
    Equal               // =
}
