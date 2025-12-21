using System.Security.Cryptography;

namespace Hnoss.Signature.Matrix;

/// <summary>
/// Represents a cryptographic matrix used for signature operations
/// </summary>
public class SignatureMatrix
{
    private readonly double[,] _matrix;
    private readonly int _rows;
    private readonly int _columns;

    /// <summary>
    /// Gets the number of rows in the matrix
    /// </summary>
    public int Rows => _rows;

    /// <summary>
    /// Gets the number of columns in the matrix
    /// </summary>
    public int Columns => _columns;

    /// <summary>
    /// Initializes a new instance of the SignatureMatrix class with random values
    /// </summary>
    /// <param name="rows">Number of rows</param>
    /// <param name="columns">Number of columns</param>
    public SignatureMatrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("Matrix dimensions must be positive");

        _rows = rows;
        _columns = columns;
        _matrix = new double[rows, columns];
        InitializeWithRandomValues();
    }

    /// <summary>
    /// Initializes a new instance of the SignatureMatrix class with provided values
    /// </summary>
    /// <param name="matrix">The matrix values</param>
    public SignatureMatrix(double[,] matrix)
    {
        if (matrix == null)
            throw new ArgumentNullException(nameof(matrix));

        _rows = matrix.GetLength(0);
        _columns = matrix.GetLength(1);
        _matrix = (double[,])matrix.Clone();
    }

    /// <summary>
    /// Gets or sets the value at the specified position
    /// </summary>
    public double this[int row, int col]
    {
        get => _matrix[row, col];
        set => _matrix[row, col] = value;
    }

    /// <summary>
    /// Multiplies this matrix with another matrix
    /// </summary>
    public SignatureMatrix Multiply(SignatureMatrix other)
    {
        if (_columns != other._rows)
            throw new ArgumentException("Matrix dimensions are incompatible for multiplication");

        var result = new double[_rows, other._columns];
        
        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < other._columns; j++)
            {
                double sum = 0;
                for (int k = 0; k < _columns; k++)
                {
                    sum += _matrix[i, k] * other._matrix[k, j];
                }
                result[i, j] = sum;
            }
        }

        return new SignatureMatrix(result);
    }

    /// <summary>
    /// Adds another matrix to this matrix
    /// </summary>
    public SignatureMatrix Add(SignatureMatrix other)
    {
        if (_rows != other._rows || _columns != other._columns)
            throw new ArgumentException("Matrix dimensions must match for addition");

        var result = new double[_rows, _columns];
        
        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < _columns; j++)
            {
                result[i, j] = _matrix[i, j] + other._matrix[i, j];
            }
        }

        return new SignatureMatrix(result);
    }

    /// <summary>
    /// Computes the transpose of this matrix
    /// </summary>
    public SignatureMatrix Transpose()
    {
        var result = new double[_columns, _rows];
        
        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < _columns; j++)
            {
                result[j, i] = _matrix[i, j];
            }
        }

        return new SignatureMatrix(result);
    }

    /// <summary>
    /// Converts the matrix to a byte array for cryptographic operations
    /// </summary>
    public byte[] ToBytes()
    {
        var bytes = new List<byte>();
        
        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < _columns; j++)
            {
                bytes.AddRange(BitConverter.GetBytes(_matrix[i, j]));
            }
        }

        return bytes.ToArray();
    }

    /// <summary>
    /// Creates a matrix from a byte array
    /// </summary>
    public static SignatureMatrix FromBytes(byte[] bytes, int rows, int columns)
    {
        if (bytes == null)
            throw new ArgumentNullException(nameof(bytes));
        
        int expectedLength = rows * columns * sizeof(double);
        if (bytes.Length != expectedLength)
            throw new ArgumentException($"Byte array length must be {expectedLength}");

        var matrix = new double[rows, columns];
        int index = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                matrix[i, j] = BitConverter.ToDouble(bytes, index);
                index += sizeof(double);
            }
        }

        return new SignatureMatrix(matrix);
    }

    private void InitializeWithRandomValues()
    {
        using var rng = RandomNumberGenerator.Create();
        var buffer = new byte[sizeof(double)];

        for (int i = 0; i < _rows; i++)
        {
            for (int j = 0; j < _columns; j++)
            {
                rng.GetBytes(buffer);
                _matrix[i, j] = BitConverter.ToDouble(buffer, 0);
            }
        }
    }

    /// <summary>
    /// Returns a string representation of the matrix
    /// </summary>
    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"SignatureMatrix ({_rows}x{_columns}):");
        
        for (int i = 0; i < _rows; i++)
        {
            sb.Append("[");
            for (int j = 0; j < _columns; j++)
            {
                sb.Append($"{_matrix[i, j]:F4}");
                if (j < _columns - 1)
                    sb.Append(", ");
            }
            sb.AppendLine("]");
        }

        return sb.ToString();
    }
}
