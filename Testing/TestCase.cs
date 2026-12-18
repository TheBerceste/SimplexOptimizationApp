using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.Testing;

/// <summary>
/// Tekrarlanabilir bir test senaryosunu ve beklenen doğrulama çıktılarını tanımlar.
/// </summary>
public class TestCase
{
    public string Id { get; }
    public string Description { get; }
    public string SampleFilePath { get; }
    public SolutionStatus ExpectedStatus { get; }
    public double? ExpectedObjective { get; }
    public IReadOnlyDictionary<string, double>? ExpectedVariables { get; }

    public TestCase(
        string id,
        string description,
        string sampleFilePath,
        SolutionStatus expectedStatus,
        double? expectedObjective = null,
        Dictionary<string, double>? expectedVariables = null)
    {
        Id = id;
        Description = description;
        SampleFilePath = sampleFilePath;
        ExpectedStatus = expectedStatus;
        ExpectedObjective = expectedObjective;
        ExpectedVariables = expectedVariables;
    }
}
