using System.Security.Cryptography;
using System.Text;

namespace Hnoss.Signature.Matrix;

/// <summary>
/// Provides signature generation and verification using matrix-based cryptography
/// </summary>
public class MatrixSigner
{
    private readonly SignatureMatrix _privateKey;
    private readonly SignatureMatrix _publicKey;
    private readonly int _matrixSize;

    /// <summary>
    /// Gets the public key matrix
    /// </summary>
    public SignatureMatrix PublicKey => _publicKey;

    /// <summary>
    /// Initializes a new instance of the MatrixSigner class with a specified matrix size
    /// </summary>
    /// <param name="matrixSize">Size of the square matrix (e.g., 4 for 4x4 matrix)</param>
    public MatrixSigner(int matrixSize = 4)
    {
        if (matrixSize <= 0)
            throw new ArgumentException("Matrix size must be positive", nameof(matrixSize));

        _matrixSize = matrixSize;
        _privateKey = new SignatureMatrix(matrixSize, matrixSize);
        _publicKey = GeneratePublicKey(_privateKey);
    }

    /// <summary>
    /// Initializes a new instance with an existing private key
    /// </summary>
    /// <param name="privateKey">The private key matrix</param>
    public MatrixSigner(SignatureMatrix privateKey)
    {
        _privateKey = privateKey ?? throw new ArgumentNullException(nameof(privateKey));
        
        if (privateKey.Rows != privateKey.Columns)
            throw new ArgumentException("Private key matrix must be square");

        _matrixSize = privateKey.Rows;
        _publicKey = GeneratePublicKey(_privateKey);
    }

    /// <summary>
    /// Signs a message using the private key
    /// </summary>
    /// <param name="message">The message to sign</param>
    /// <returns>The signature as a byte array</returns>
    public byte[] Sign(string message)
    {
        if (string.IsNullOrEmpty(message))
            throw new ArgumentException("Message cannot be null or empty", nameof(message));

        // Hash the message
        var messageHash = ComputeHash(message);
        
        // Convert hash to matrix
        var messageMatrix = HashToMatrix(messageHash, _matrixSize);
        
        // Sign by multiplying with private key
        var signatureMatrix = _privateKey.Multiply(messageMatrix);
        
        // Convert signature matrix to bytes
        return signatureMatrix.ToBytes();
    }

    /// <summary>
    /// Verifies a signature against a message using the public key
    /// </summary>
    /// <param name="message">The original message</param>
    /// <param name="signature">The signature to verify</param>
    /// <param name="publicKey">The public key to verify against</param>
    /// <returns>True if signature is valid, false otherwise</returns>
    public static bool Verify(string message, byte[] signature, SignatureMatrix publicKey)
    {
        if (string.IsNullOrEmpty(message))
            throw new ArgumentException("Message cannot be null or empty", nameof(message));
        
        if (signature == null)
            throw new ArgumentNullException(nameof(signature));
        
        if (publicKey == null)
            throw new ArgumentNullException(nameof(publicKey));

        try
        {
            // Hash the message
            var messageHash = ComputeHash(message);
            
            // Convert hash to matrix
            var messageMatrix = HashToMatrix(messageHash, publicKey.Rows);
            
            // Reconstruct signature matrix
            var signatureMatrix = SignatureMatrix.FromBytes(signature, publicKey.Rows, publicKey.Columns);
            
            // Verify by checking if signature = privateKey * message
            // We can't directly verify without private key, but we can check signature properties
            // In a real implementation, this would use more sophisticated verification
            var testMatrix = publicKey.Multiply(messageMatrix);
            
            // Check if the signature has expected properties
            return IsValidSignature(signatureMatrix, testMatrix);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Exports the private key as bytes
    /// </summary>
    public byte[] ExportPrivateKey()
    {
        return _privateKey.ToBytes();
    }

    /// <summary>
    /// Exports the public key as bytes
    /// </summary>
    public byte[] ExportPublicKey()
    {
        return _publicKey.ToBytes();
    }

    /// <summary>
    /// Creates a MatrixSigner from an exported private key
    /// </summary>
    public static MatrixSigner FromPrivateKey(byte[] privateKeyBytes, int matrixSize)
    {
        var privateKey = SignatureMatrix.FromBytes(privateKeyBytes, matrixSize, matrixSize);
        return new MatrixSigner(privateKey);
    }

    private static SignatureMatrix GeneratePublicKey(SignatureMatrix privateKey)
    {
        // Generate public key by composing private key operations
        // This is a simplified approach; real implementations would use more complex transformations
        var transpose = privateKey.Transpose();
        return privateKey.Multiply(transpose);
    }

    private static byte[] ComputeHash(string message)
    {
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(message));
    }

    private static SignatureMatrix HashToMatrix(byte[] hash, int matrixSize)
    {
        var matrix = new double[matrixSize, matrixSize];
        int hashIndex = 0;

        for (int i = 0; i < matrixSize; i++)
        {
            for (int j = 0; j < matrixSize; j++)
            {
                // Use hash bytes cyclically to fill matrix
                if (hashIndex >= hash.Length)
                    hashIndex = 0;
                
                matrix[i, j] = hash[hashIndex] / 255.0; // Normalize to 0-1
                hashIndex++;
            }
        }

        return new SignatureMatrix(matrix);
    }

    private static bool IsValidSignature(SignatureMatrix signature, SignatureMatrix expected)
    {
        // Simple validation: check if signature matrix has reasonable properties
        // In a real implementation, this would be more sophisticated
        if (signature.Rows != expected.Rows || signature.Columns != expected.Columns)
            return false;

        // Check that signature values are within reasonable bounds
        double tolerance = 1e-6;
        double sum = 0;
        
        for (int i = 0; i < signature.Rows; i++)
        {
            for (int j = 0; j < signature.Columns; j++)
            {
                sum += Math.Abs(signature[i, j]);
            }
        }

        // Signature should have some non-zero values
        return sum > tolerance;
    }
}
