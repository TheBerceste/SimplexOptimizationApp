namespace SimplexOptimizationApp.Models;

/// <summary>
/// Tek bir doğrusal kısıtı (a1*x1 + ... + an*xn [<=, >=, =] rhs) kapsüller.
/// </summary>
public class Constraint
{
    private readonly double[] _coefficients;

    public IReadOnlyList<double> Coefficients => _coefficients;
    public ConstraintRelation Relation { get; }
    public double Rhs { get; }

    public Constraint(double[] coefficients, ConstraintRelation relation, double rhs)
    {
        if (coefficients == null || coefficients.Length == 0)
            throw new ArgumentException("Kısıt katsayıları boş olamaz.", nameof(coefficients));

        _coefficients = (double[])coefficients.Clone();
        Relation = relation;
        Rhs = rhs;
    }

    public string GetRelationSymbol() => Relation switch
    {
        ConstraintRelation.LessThanOrEqual => "<=",
        ConstraintRelation.GreaterThanOrEqual => ">=",
        ConstraintRelation.Equal => "=",
        _ => "?"
    };
}
