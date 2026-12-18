using SimplexOptimizationApp.Models;

namespace SimplexOptimizationApp.Core;

/// <summary>
/// Big-M Simplex tablosunun durumunu, pivot seçimini ve Gauss-Jordan satır işlemlerini kapsüller.
/// </summary>
public class SimplexTableau
{
    private const double Eps = 1e-9;

    private readonly int _decisionVarCount;
    private readonly int _rowCount;
    private readonly int _colCount;
    private readonly string[] _columnHeaders;
    private readonly bool[] _isArtificial;
    private readonly int[] _basicVarIndices;
    private readonly double[,] _matrix;
    private readonly double[] _rhs;
    private readonly BigMValue[] _zRow;
    private BigMValue _zRhs;

    public int RowCount => _rowCount;
    public int ColCount => _colCount;

    public SimplexTableau(LinearProgram problem)
    {
        _decisionVarCount = problem.VariableCount;
        _rowCount = problem.ConstraintCount;

        // 1) Negatif RHS varsa kısıtı -1 ile çarpıp eşitsizlik yönünü çevir
        var normalized = new List<(double[] coeffs, ConstraintRelation rel, double rhs)>();
        foreach (var c in problem.Constraints)
        {
            var coeffs = c.Coefficients.ToArray();
            var rel = c.Relation;
            var rhs = c.Rhs;

            if (rhs < -Eps)
            {
                for (int j = 0; j < coeffs.Length; j++) coeffs[j] = -coeffs[j];
                rhs = -rhs;
                rel = rel switch
                {
                    ConstraintRelation.LessThanOrEqual => ConstraintRelation.GreaterThanOrEqual,
                    ConstraintRelation.GreaterThanOrEqual => ConstraintRelation.LessThanOrEqual,
                    _ => ConstraintRelation.Equal
                };
            }
            normalized.Add((coeffs, rel, rhs));
        }

        // 2) Sütunları belirle: X1..Xn + S (slack) / E (surplus) / A (artificial)
        var headers = new List<string>();
        var artificialFlags = new List<bool>();

        for (int j = 0; j < _decisionVarCount; j++)
        {
            headers.Add($"X{j + 1}");
            artificialFlags.Add(false);
        }

        // Her kısıtın ekleyeceği değişken indekslerini takip et
        var rowSlackCol = new int[_rowCount];
        var rowSurplusCol = new int[_rowCount];
        var rowArtCol = new int[_rowCount];
        Array.Fill(rowSlackCol, -1);
        Array.Fill(rowSurplusCol, -1);
        Array.Fill(rowArtCol, -1);

        int sCount = 0, eCount = 0, aCount = 0;
        for (int i = 0; i < _rowCount; i++)
        {
            var rel = normalized[i].rel;
            if (rel == ConstraintRelation.LessThanOrEqual)
            {
                sCount++;
                rowSlackCol[i] = headers.Count;
                headers.Add($"S{sCount}");
                artificialFlags.Add(false);
            }
            else if (rel == ConstraintRelation.GreaterThanOrEqual)
            {
                eCount++;
                rowSurplusCol[i] = headers.Count;
                headers.Add($"E{eCount}");
                artificialFlags.Add(false);

                aCount++;
                rowArtCol[i] = headers.Count;
                headers.Add($"A{aCount}");
                artificialFlags.Add(true);
            }
            else // Equal
            {
                aCount++;
                rowArtCol[i] = headers.Count;
                headers.Add($"A{aCount}");
                artificialFlags.Add(true);
            }
        }

        _colCount = headers.Count;
        _columnHeaders = headers.ToArray();
        _isArtificial = artificialFlags.ToArray();
        _basicVarIndices = new int[_rowCount];
        _matrix = new double[_rowCount, _colCount];
        _rhs = new double[_rowCount];
        _zRow = new BigMValue[_colCount];
        _zRhs = BigMValue.Zero;

        // 3) Z satırını kur (Maximize Z' = sum(sign * c_j * x_j) -> Z' - sum(...) = 0)
        double objSign = problem.Objective == ObjectiveType.Maximize ? 1.0 : -1.0;
        for (int j = 0; j < _decisionVarCount; j++)
            _zRow[j] = new BigMValue(-objSign * problem.ObjectiveCoefficients[j], 0.0);

        for (int col = _decisionVarCount; col < _colCount; col++)
            _zRow[col] = _isArtificial[col] ? BigMValue.OneM : BigMValue.Zero;

        // 4) Kısıt matrisini ve başlangıç temel değişkenlerini doldur
        for (int i = 0; i < _rowCount; i++)
        {
            for (int j = 0; j < _decisionVarCount; j++)
                _matrix[i, j] = normalized[i].coeffs[j];

            if (rowSlackCol[i] != -1)
            {
                _matrix[i, rowSlackCol[i]] = 1.0;
                _basicVarIndices[i] = rowSlackCol[i];
            }
            if (rowSurplusCol[i] != -1)
            {
                _matrix[i, rowSurplusCol[i]] = -1.0;
            }
            if (rowArtCol[i] != -1)
            {
                _matrix[i, rowArtCol[i]] = 1.0;
                _basicVarIndices[i] = rowArtCol[i];
            }

            _rhs[i] = normalized[i].rhs;
        }

        // 5) Big-M kanonikleştirme: Temeldeki yapay değişkenleri Z satırından sıfırla
        for (int i = 0; i < _rowCount; i++)
        {
            if (rowArtCol[i] != -1)
            {
                for (int col = 0; col < _colCount; col++)
                    _zRow[col] -= BigMValue.OneM * _matrix[i, col];

                _zRhs -= BigMValue.OneM * _rhs[i];
            }
        }
    }

    /// <summary>
    /// Z satırındaki en negatif indirgenmiş maliyetli sütunu (giren değişken) bulur.
    /// Tüm katsayılar >= 0 ise -1 döndürür (optimum).
    /// </summary>
    public int FindEnteringColumn()
    {
        int bestCol = -1;
        BigMValue mostNegative = BigMValue.Zero;

        for (int col = 0; col < _colCount; col++)
        {
            if (_zRow[col].IsNegative && (bestCol == -1 || _zRow[col] < mostNegative))
            {
                mostNegative = _zRow[col];
                bestCol = col;
            }
        }
        return bestCol;
    }

    /// <summary>
    /// Minimum oran testi ile çıkan değişkeni (pivot satırı) belirler.
    /// Tüm pozitif girişler yoksa -1 döndürür (sınırsız çözüm).
    /// </summary>
    public int FindLeavingRow(int pivotCol, out double?[] ratios)
    {
        ratios = new double?[_rowCount];
        int bestRow = -1;
        double minRatio = double.PositiveInfinity;

        for (int i = 0; i < _rowCount; i++)
        {
            double elem = _matrix[i, pivotCol];
            if (elem > Eps)
            {
                double ratio = _rhs[i] / elem;
                ratios[i] = ratio;

                if (ratio < minRatio - Eps)
                {
                    minRatio = ratio;
                    bestRow = i;
                }
            }
            else
            {
                ratios[i] = null;
            }
        }
        return bestRow;
    }

    /// <summary>
    /// Seçilen (pivotRow, pivotCol) üzerinde Gauss-Jordan pivot işlemini uygular.
    /// </summary>
    public void Pivot(int pivotRow, int pivotCol)
    {
        double pivotVal = _matrix[pivotRow, pivotCol];

        // 1) Pivot satırını pivot elemana böl
        for (int col = 0; col < _colCount; col++)
            _matrix[pivotRow, col] /= pivotVal;
        _rhs[pivotRow] /= pivotVal;

        // 2) Diğer kısıt satırlarını güncelle
        for (int r = 0; r < _rowCount; r++)
        {
            if (r == pivotRow) continue;
            double factor = _matrix[r, pivotCol];
            if (Math.Abs(factor) < Eps) continue;

            for (int col = 0; col < _colCount; col++)
                _matrix[r, col] -= factor * _matrix[pivotRow, col];
            _rhs[r] -= factor * _rhs[pivotRow];
        }

        // 3) Z satırını güncelle
        BigMValue zFactor = _zRow[pivotCol];
        for (int col = 0; col < _colCount; col++)
            _zRow[col] -= zFactor * _matrix[pivotRow, col];
        _zRhs -= zFactor * _rhs[pivotRow];

        // 4) Temel değişkeni güncelle
        _basicVarIndices[pivotRow] = pivotCol;
    }

    public bool HasPositiveArtificialInBasis()
    {
        if (_zRhs.HasMComponent)
            return true;

        for (int i = 0; i < _rowCount; i++)
        {
            if (_isArtificial[_basicVarIndices[i]] && _rhs[i] > 1e-7)
                return true;
        }
        return false;
    }

    public double GetObjectiveValue(ObjectiveType originalObjective)
    {
        double val = Math.Abs(_zRhs.Real) < Eps ? 0.0 : _zRhs.Real;
        return originalObjective == ObjectiveType.Maximize ? val : -val;
    }

    public (Dictionary<string, double> decisionVars, Dictionary<string, double> auxVars) ExtractVariables()
    {
        var allValues = new double[_colCount];
        for (int i = 0; i < _rowCount; i++)
            allValues[_basicVarIndices[i]] = Math.Abs(_rhs[i]) < Eps ? 0.0 : _rhs[i];

        var decisionVars = new Dictionary<string, double>();
        var auxVars = new Dictionary<string, double>();

        for (int col = 0; col < _colCount; col++)
        {
            if (col < _decisionVarCount)
                decisionVars[_columnHeaders[col]] = allValues[col];
            else
                auxVars[_columnHeaders[col]] = allValues[col];
        }

        return (decisionVars, auxVars);
    }

    public string GetColumnHeader(int col) => _columnHeaders[col];
    public string GetBasicVariableName(int row) => _columnHeaders[_basicVarIndices[row]];
    public BigMValue GetZEntry(int col) => _zRow[col];

    public IterationSnapshot CreateSnapshot(int iteration, int? pivotRow, int? pivotCol, double?[] ratios, string note)
    {
        var basicNames = new string[_rowCount];
        for (int i = 0; i < _rowCount; i++)
            basicNames[i] = _columnHeaders[_basicVarIndices[i]];

        var zFormatted = new string[_colCount + 1];
        for (int col = 0; col < _colCount; col++)
            zFormatted[col] = _zRow[col].ToDisplayString();
        zFormatted[_colCount] = _zRhs.ToDisplayString();

        return new IterationSnapshot(
            iteration,
            _columnHeaders,
            basicNames,
            zFormatted,
            _matrix,
            _rhs,
            ratios,
            pivotRow,
            pivotCol,
            note);
    }
}
