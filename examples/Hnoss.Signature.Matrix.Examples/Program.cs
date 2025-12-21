using Hnoss.Signature.Matrix;

Console.WriteLine("=== Hnoss Signature Matrix - Examples ===\n");

// Example 1: Basic Matrix Operations
Console.WriteLine("Example 1: Basic Matrix Operations");
Console.WriteLine("-----------------------------------");

var matrix1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
var matrix2 = new SignatureMatrix(new double[,] { { 5, 6 }, { 7, 8 } });

Console.WriteLine("Matrix 1:");
Console.WriteLine(matrix1);

Console.WriteLine("Matrix 2:");
Console.WriteLine(matrix2);

var product = matrix1.Multiply(matrix2);
Console.WriteLine("Product (Matrix 1 × Matrix 2):");
Console.WriteLine(product);

var sum = matrix1.Add(matrix2);
Console.WriteLine("Sum (Matrix 1 + Matrix 2):");
Console.WriteLine(sum);

var transpose = matrix1.Transpose();
Console.WriteLine("Transpose of Matrix 1:");
Console.WriteLine(transpose);

// Example 2: Signature Generation and Verification
Console.WriteLine("\n\nExample 2: Digital Signature");
Console.WriteLine("-----------------------------------");

var signer = new MatrixSigner(4);
var message = "Hello, World! This is a secure message.";

Console.WriteLine($"Message: {message}");

var signature = signer.Sign(message);
Console.WriteLine($"Signature (first 32 bytes): {BitConverter.ToString(signature.Take(32).ToArray())}");

var isValid = MatrixSigner.Verify(message, signature, signer.PublicKey);
Console.WriteLine($"Signature Valid: {isValid}");

// Attempt verification with tampered message
var tamperedMessage = "Hello, World! This is a tampered message.";
var isValidTampered = MatrixSigner.Verify(tamperedMessage, signature, signer.PublicKey);
Console.WriteLine($"Tampered Message Valid: {isValidTampered}");

// Example 3: Key Management
Console.WriteLine("\n\nExample 3: Key Management");
Console.WriteLine("-----------------------------------");

var privateKeyBytes = signer.ExportPrivateKey();
var publicKeyBytes = signer.ExportPublicKey();

Console.WriteLine($"Private Key Size: {privateKeyBytes.Length} bytes");
Console.WriteLine($"Public Key Size: {publicKeyBytes.Length} bytes");

// Recreate signer from private key
var restoredSigner = MatrixSigner.FromPrivateKey(privateKeyBytes, 4);
var signature2 = restoredSigner.Sign(message);

Console.WriteLine($"Signatures match: {signature.SequenceEqual(signature2)}");

// Example 4: Cryptographic Utilities
Console.WriteLine("\n\nExample 4: Cryptographic Utilities");
Console.WriteLine("-----------------------------------");

var (privateKey, publicKey) = CryptoUtilities.GenerateKeyPair(4);
Console.WriteLine($"Generated key pair with matrix size: {privateKey.Rows}x{privateKey.Columns}");

var randomMatrix = CryptoUtilities.GenerateSecureRandomMatrix(3, 3);
var matrixHash = CryptoUtilities.ComputeMatrixHash(randomMatrix);
Console.WriteLine($"Random Matrix Hash: {BitConverter.ToString(matrixHash).Replace("-", "")}");

var deterministicMatrix = CryptoUtilities.GenerateDeterministicMatrix("my-seed", 3, 3);
Console.WriteLine($"Deterministic Matrix (from seed 'my-seed'):");
Console.WriteLine(deterministicMatrix);

var norm = CryptoUtilities.ComputeFrobeniusNorm(deterministicMatrix);
Console.WriteLine($"Frobenius Norm: {norm:F4}");

var normalized = CryptoUtilities.NormalizeMatrix(deterministicMatrix);
Console.WriteLine($"Normalized Matrix:");
Console.WriteLine(normalized);

// Example 5: Serialization
Console.WriteLine("\n\nExample 5: Matrix Serialization");
Console.WriteLine("-----------------------------------");

var originalMatrix = new SignatureMatrix(new double[,] { { 1.5, 2.7, 3.9 }, { 4.2, 5.1, 6.3 } });
Console.WriteLine("Original Matrix:");
Console.WriteLine(originalMatrix);

var bytes = originalMatrix.ToBytes();
Console.WriteLine($"Serialized to {bytes.Length} bytes");

var restoredMatrix = SignatureMatrix.FromBytes(bytes, 2, 3);
Console.WriteLine("Restored Matrix:");
Console.WriteLine(restoredMatrix);

Console.WriteLine("\n=== Examples Complete ===");
