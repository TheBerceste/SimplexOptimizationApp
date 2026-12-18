namespace SimplexOptimizationApp.Models;

/// <summary>
/// Doğrusal Programlama (LP) probleminin tamamını tutar ve doğrulamasını yapar.
/// </summary>
public class LinearProgram
{
    private readonly double[] _objectiveCoefficients;
    private readonly List<Constraint> _constraints;

    public string Name { get; }
    public ObjectiveType Objective { get; }
    public IReadOnlyList<double> ObjectiveCoefficients => _objectiveCoefficients;
    public IReadOnlyList<Constraint> Constraints => _constraints;
    public int VariableCount => _objectiveCoefficients.Length;
    public int ConstraintCount => _constraints.Count;

    public LinearProgram(
        string name,
        ObjectiveType objective,
        double[] objectiveCoefficients,
        IEnumerable<Constraint> constraints)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Problem adı boş olamaz.", nameof(name));

        if (objectiveCoefficients == null || objectiveCoefficients.Length == 0)
            throw new ArgumentException("Amaç fonksiyonu en az bir değişken içermelidir.", nameof(objectiveCoefficients));

        var constraintList = constraints?.ToList()
            ?? throw new ArgumentNullException(nameof(constraints));

        if (constraintList.Count == 0)
            throw new ArgumentException("Problem en az bir kısıt içermelidir.", nameof(constraints));

        foreach (var c in constraintList)
        {
            if (c.Coefficients.Count != objectiveCoefficients.Length)
                throw new ArgumentException(
                    $"Her kısıt {objectiveCoefficients.Length} adet katsayı içermelidir.");
        }

        Name = name.Trim();
        Objective = objective;
        _objectiveCoefficients = (double[])objectiveCoefficients.Clone();
        _constraints = constraintList;
    }
}
