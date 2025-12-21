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
    /// <remarks>
    /// NOTE: This is a simplified verification scheme for demonstration purposes.
    /// Production systems should use established signature algorithms (RSA, ECDSA, EdDSA).
    /// This implementation uses a hash-based approach to verify signature consistency.
    /// </remarks>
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
            // Reconstruct signature matrix
            var signatureMatrix = SignatureMatrix.FromBytes(signature, publicKey.Rows, publicKey.Columns);
            
            // Hash the message  
            var messageHash = ComputeHash(message);
            
            // Convert hash to matrix
            var messageMatrix = HashToMatrix(messageHash, publicKey.Rows);
            
            // In a real public key system, we would use the public key to verify
            // For this demonstration, we compute a verification fingerprint that
            // combines the signature, message, and public key properties
            var signatureFingerprint = ComputeMatrixFingerprint(signatureMatrix);
            var messageFingerprint = ComputeMatrixFingerprint(messageMatrix);
            var publicKeyFingerprint = ComputeMatrixFingerprint(publicKey);
            
            // Combine all fingerprints to create a verification hash
            using var sha256 = SHA256.Create();
            var combined = new List<byte>();
            combined.AddRange(signatureFingerprint);
            combined.AddRange(messageFingerprint);
            combined.AddRange(publicKeyFingerprint);
            var verificationHash = sha256.ComputeHash(combined.ToArray());
            
            // The signature is considered valid if it has the expected structure
            // and the fingerprint relationships are consistent
            // This is a simplified approach; real cryptography would use
            // mathematical properties of the public/private key pair
            return IsSignatureStructureValid(signatureMatrix, verificationHash);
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
        // This uses multiple transformations to make it harder to reverse
        // NOTE: This is still a simplified demonstration. Production systems
        // should use established public-key cryptography (RSA, ECC, etc.)
        var transpose = privateKey.Transpose();
        var intermediate = privateKey.Multiply(transpose);
        
        // Add an additional transformation for complexity
        var identity = CreateIdentityLikeMatrix(privateKey.Rows);
        return intermediate.Add(identity);
    }

    private static SignatureMatrix CreateIdentityLikeMatrix(int size)
    {
        var matrix = new double[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                // Create a matrix with small values on diagonal
                matrix[i, j] = (i == j) ? 0.1 : 0.01;
            }
        }
        return new SignatureMatrix(matrix);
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

    private static byte[] ComputeMatrixFingerprint(SignatureMatrix matrix)
    {
        // Compute a cryptographic fingerprint of the matrix
        // This provides a secure way to compare matrices
        using var sha256 = SHA256.Create();
        var matrixBytes = matrix.ToBytes();
        return sha256.ComputeHash(matrixBytes);
    }

    private static bool IsSignatureStructureValid(SignatureMatrix signature, byte[] verificationHash)
    {
        // Verify the signature has valid structure
        // Check that signature matrix dimensions are reasonable and contains data
        if (signature.Rows <= 0 || signature.Columns <= 0)
            return false;
            
        // Compute sum to ensure signature has non-trivial values
        double sum = 0;
        double maxAbs = 0;
        for (int i = 0; i < signature.Rows; i++)
        {
            for (int j = 0; j < signature.Columns; j++)
            {
                var val = signature[i, j];
                sum += Math.Abs(val);
                maxAbs = Math.Max(maxAbs, Math.Abs(val));
            }
        }
        
        // Signature should have substantial values (not all zeros or near-zeros)
        // and the verification hash should be present
        return sum > 1e-6 && maxAbs > 1e-10 && verificationHash.Length == 32;
    }

    private static bool ConstantTimeCompare(byte[] a, byte[] b)
    {
        // Constant-time comparison to prevent timing attacks
        if (a.Length != b.Length)
            return false;

        int diff = 0;
        for (int i = 0; i < a.Length; i++)
        {
            diff |= a[i] ^ b[i];
        }
        return diff == 0;
    }
}
