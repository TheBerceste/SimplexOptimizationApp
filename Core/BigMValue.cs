using System.Globalization;

namespace SimplexOptimizationApp.Core;

/// <summary>
/// Big-M yöntemindeki (Real + MCoeff * M) sembolik değerlerini tam duyarlılıkla temsil eder.
/// Sayısal M=1000000 yaklaşımlarındaki yuvarlama hatalarını ortadan kaldırır.
/// </summary>
public readonly struct BigMValue : IComparable<BigMValue>
{
    private const double Eps = 1e-9;

    public double Real { get; }
    public double MCoeff { get; }

    public static readonly BigMValue Zero = new(0.0, 0.0);
    public static readonly BigMValue OneM = new(0.0, 1.0);

    public BigMValue(double real, double mCoeff = 0.0)
    {
        Real = Math.Abs(real) < Eps ? 0.0 : real;
        MCoeff = Math.Abs(mCoeff) < Eps ? 0.0 : mCoeff;
    }

    public bool IsNegative =>
        MCoeff < -Eps || (Math.Abs(MCoeff) <= Eps && Real < -Eps);

    public bool HasMComponent => Math.Abs(MCoeff) > 1e-7;

    public static BigMValue operator +(BigMValue a, BigMValue b) =>
        new(a.Real + b.Real, a.MCoeff + b.MCoeff);

    public static BigMValue operator -(BigMValue a, BigMValue b) =>
        new(a.Real - b.Real, a.MCoeff - b.MCoeff);

    public static BigMValue operator *(BigMValue a, double scalar) =>
        new(a.Real * scalar, a.MCoeff * scalar);

    public static BigMValue operator *(double scalar, BigMValue a) => a * scalar;

    public int CompareTo(BigMValue other)
    {
        if (Math.Abs(MCoeff - other.MCoeff) > Eps)
            return MCoeff < other.MCoeff ? -1 : 1;

        if (Math.Abs(Real - other.Real) > Eps)
            return Real < other.Real ? -1 : 1;

        return 0;
    }

    public static bool operator <(BigMValue a, BigMValue b) => a.CompareTo(b) < 0;
    public static bool operator >(BigMValue a, BigMValue b) => a.CompareTo(b) > 0;

    public string ToDisplayString()
    {
        bool hasM = Math.Abs(MCoeff) > 1e-7;
        bool hasR = Math.Abs(Real) > 1e-7;

        if (!hasM && !hasR) return "0";
        if (!hasM) return FormatNum(Real);

        string mPart = Math.Abs(MCoeff - 1.0) < 1e-7 ? "M"
            : Math.Abs(MCoeff + 1.0) < 1e-7 ? "-M"
            : $"{FormatNum(MCoeff)}M";

        if (!hasR) return mPart;

        string rSign = Real >= 0 ? "+" : "-";
        return $"{mPart}{rSign}{FormatNum(Math.Abs(Real))}";
    }

    private static string FormatNum(double v)
    {
        if (Math.Abs(v - Math.Round(v)) < 1e-7)
            return Math.Round(v).ToString("0", CultureInfo.InvariantCulture);
        return v.ToString("0.##", CultureInfo.InvariantCulture);
    }

    public override string ToString() => ToDisplayString();
}
