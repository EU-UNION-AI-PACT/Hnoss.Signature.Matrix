using System.Security.Cryptography;

namespace Hnoss.Signature.Matrix;

/// <summary>
/// Provides cryptographic utilities for the signature matrix system
/// </summary>
public static class CryptoUtilities
{
    /// <summary>
    /// Generates a cryptographically secure random matrix
    /// </summary>
    /// <param name="rows">Number of rows</param>
    /// <param name="columns">Number of columns</param>
    /// <returns>A new SignatureMatrix with random values</returns>
    public static SignatureMatrix GenerateSecureRandomMatrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("Matrix dimensions must be positive");

        return new SignatureMatrix(rows, columns);
    }

    /// <summary>
    /// Generates a key pair for signature operations
    /// </summary>
    /// <param name="matrixSize">Size of the square matrix</param>
    /// <returns>A tuple containing the private and public key matrices</returns>
    public static (SignatureMatrix PrivateKey, SignatureMatrix PublicKey) GenerateKeyPair(int matrixSize = 4)
    {
        var signer = new MatrixSigner(matrixSize);
        var privateKeyBytes = signer.ExportPrivateKey();
        var privateKey = SignatureMatrix.FromBytes(privateKeyBytes, matrixSize, matrixSize);
        
        return (privateKey, signer.PublicKey);
    }

    /// <summary>
    /// Computes a SHA-256 hash of the matrix
    /// </summary>
    /// <param name="matrix">The matrix to hash</param>
    /// <returns>The hash as a byte array</returns>
    public static byte[] ComputeMatrixHash(SignatureMatrix matrix)
    {
        if (matrix == null)
            throw new ArgumentNullException(nameof(matrix));

        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(matrix.ToBytes());
    }

    /// <summary>
    /// Generates a deterministic matrix from a seed value
    /// </summary>
    /// <param name="seed">The seed value</param>
    /// <param name="rows">Number of rows</param>
    /// <param name="columns">Number of columns</param>
    /// <returns>A new SignatureMatrix with deterministic values</returns>
    public static SignatureMatrix GenerateDeterministicMatrix(string seed, int rows, int columns)
    {
        if (string.IsNullOrEmpty(seed))
            throw new ArgumentException("Seed cannot be null or empty", nameof(seed));

        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("Matrix dimensions must be positive");

        var matrix = new double[rows, columns];
        using var sha256 = SHA256.Create();
        var seedBytes = System.Text.Encoding.UTF8.GetBytes(seed);
        var hash = sha256.ComputeHash(seedBytes);

        int hashIndex = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                if (hashIndex >= hash.Length)
                {
                    // Re-hash to get more bytes
                    hash = sha256.ComputeHash(hash);
                    hashIndex = 0;
                }

                // Use bytes to create a double between -1 and 1
                var value = (hash[hashIndex] / 255.0) * 2.0 - 1.0;
                matrix[i, j] = value;
                hashIndex++;
            }
        }

        return new SignatureMatrix(matrix);
    }

    /// <summary>
    /// Computes the Frobenius norm of a matrix
    /// </summary>
    /// <param name="matrix">The matrix</param>
    /// <returns>The Frobenius norm</returns>
    public static double ComputeFrobeniusNorm(SignatureMatrix matrix)
    {
        if (matrix == null)
            throw new ArgumentNullException(nameof(matrix));

        double sum = 0;
        for (int i = 0; i < matrix.Rows; i++)
        {
            for (int j = 0; j < matrix.Columns; j++)
            {
                sum += matrix[i, j] * matrix[i, j];
            }
        }

        return Math.Sqrt(sum);
    }

    /// <summary>
    /// Normalizes a matrix to have values between 0 and 1
    /// </summary>
    /// <param name="matrix">The matrix to normalize</param>
    /// <returns>A new normalized matrix</returns>
    public static SignatureMatrix NormalizeMatrix(SignatureMatrix matrix)
    {
        if (matrix == null)
            throw new ArgumentNullException(nameof(matrix));

        double min = double.MaxValue;
        double max = double.MinValue;

        // Find min and max
        for (int i = 0; i < matrix.Rows; i++)
        {
            for (int j = 0; j < matrix.Columns; j++)
            {
                var value = matrix[i, j];
                if (value < min) min = value;
                if (value > max) max = value;
            }
        }

        // Normalize
        var range = max - min;
        if (range == 0) range = 1; // Avoid division by zero

        var normalized = new double[matrix.Rows, matrix.Columns];
        for (int i = 0; i < matrix.Rows; i++)
        {
            for (int j = 0; j < matrix.Columns; j++)
            {
                normalized[i, j] = (matrix[i, j] - min) / range;
            }
        }

        return new SignatureMatrix(normalized);
    }
}
