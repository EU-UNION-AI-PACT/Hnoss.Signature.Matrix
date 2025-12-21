# API Reference

## Hnoss.Signature.Matrix

### Classes

#### SignatureMatrix

The fundamental matrix class for cryptographic operations.

##### Constructors

```csharp
public SignatureMatrix(int rows, int columns)
```
Creates a new matrix with random cryptographic values.

**Parameters:**
- `rows` - Number of rows (must be positive)
- `columns` - Number of columns (must be positive)

**Throws:**
- `ArgumentException` - If dimensions are not positive

```csharp
public SignatureMatrix(double[,] matrix)
```
Creates a new matrix from existing values.

**Parameters:**
- `matrix` - A 2D array of values

**Throws:**
- `ArgumentNullException` - If matrix is null

##### Properties

```csharp
public int Rows { get; }
```
Gets the number of rows in the matrix.

```csharp
public int Columns { get; }
```
Gets the number of columns in the matrix.

```csharp
public double this[int row, int col] { get; set; }
```
Gets or sets the value at the specified position.

##### Methods

```csharp
public SignatureMatrix Multiply(SignatureMatrix other)
```
Multiplies this matrix with another matrix.

**Parameters:**
- `other` - The matrix to multiply with

**Returns:** The product matrix

**Throws:**
- `ArgumentException` - If matrix dimensions are incompatible

```csharp
public SignatureMatrix Add(SignatureMatrix other)
```
Adds another matrix to this matrix.

**Parameters:**
- `other` - The matrix to add

**Returns:** The sum matrix

**Throws:**
- `ArgumentException` - If matrix dimensions don't match

```csharp
public SignatureMatrix Transpose()
```
Computes the transpose of this matrix.

**Returns:** The transposed matrix

```csharp
public byte[] ToBytes()
```
Converts the matrix to a byte array for serialization.

**Returns:** Byte array representation

```csharp
public static SignatureMatrix FromBytes(byte[] bytes, int rows, int columns)
```
Creates a matrix from a byte array.

**Parameters:**
- `bytes` - The byte array to deserialize
- `rows` - Number of rows
- `columns` - Number of columns

**Returns:** A new SignatureMatrix

**Throws:**
- `ArgumentNullException` - If bytes is null
- `ArgumentException` - If byte array length is invalid

---

#### MatrixSigner

Provides digital signature functionality using matrix-based cryptography.

##### Constructors

```csharp
public MatrixSigner(int matrixSize = 4)
```
Creates a new signer with a randomly generated key pair.

**Parameters:**
- `matrixSize` - Size of the square matrix (default: 4)

**Throws:**
- `ArgumentException` - If matrix size is not positive

```csharp
public MatrixSigner(SignatureMatrix privateKey)
```
Creates a new signer with an existing private key.

**Parameters:**
- `privateKey` - The private key matrix (must be square)

**Throws:**
- `ArgumentNullException` - If privateKey is null
- `ArgumentException` - If privateKey is not square

##### Properties

```csharp
public SignatureMatrix PublicKey { get; }
```
Gets the public key matrix.

##### Methods

```csharp
public byte[] Sign(string message)
```
Signs a message using the private key.

**Parameters:**
- `message` - The message to sign

**Returns:** The signature as a byte array

**Throws:**
- `ArgumentException` - If message is null or empty

```csharp
public static bool Verify(string message, byte[] signature, SignatureMatrix publicKey)
```
Verifies a signature against a message using the public key.

**Parameters:**
- `message` - The original message
- `signature` - The signature to verify
- `publicKey` - The public key to verify against

**Returns:** True if signature is valid, false otherwise

**Throws:**
- `ArgumentException` - If message is null or empty
- `ArgumentNullException` - If signature or publicKey is null

**Remarks:**
This is a simplified verification scheme for demonstration purposes. Production systems should use established signature algorithms (RSA, ECDSA, EdDSA).

```csharp
public byte[] ExportPrivateKey()
```
Exports the private key as bytes.

**Returns:** Byte array representation of the private key

```csharp
public byte[] ExportPublicKey()
```
Exports the public key as bytes.

**Returns:** Byte array representation of the public key

```csharp
public static MatrixSigner FromPrivateKey(byte[] privateKeyBytes, int matrixSize)
```
Creates a MatrixSigner from an exported private key.

**Parameters:**
- `privateKeyBytes` - The exported private key bytes
- `matrixSize` - Size of the square matrix

**Returns:** A new MatrixSigner instance

---

#### CryptoUtilities

Provides cryptographic utility functions for matrix operations.

##### Methods

```csharp
public static SignatureMatrix GenerateSecureRandomMatrix(int rows, int columns)
```
Generates a cryptographically secure random matrix.

**Parameters:**
- `rows` - Number of rows
- `columns` - Number of columns

**Returns:** A new random matrix

**Throws:**
- `ArgumentException` - If dimensions are not positive

```csharp
public static (SignatureMatrix PrivateKey, SignatureMatrix PublicKey) GenerateKeyPair(int matrixSize = 4)
```
Generates a key pair for signature operations.

**Parameters:**
- `matrixSize` - Size of the square matrix (default: 4)

**Returns:** A tuple containing the private and public key matrices

```csharp
public static byte[] ComputeMatrixHash(SignatureMatrix matrix)
```
Computes a SHA-256 hash of the matrix.

**Parameters:**
- `matrix` - The matrix to hash

**Returns:** The hash as a byte array (32 bytes)

**Throws:**
- `ArgumentNullException` - If matrix is null

```csharp
public static SignatureMatrix GenerateDeterministicMatrix(string seed, int rows, int columns)
```
Generates a deterministic matrix from a seed value.

**Parameters:**
- `seed` - The seed string
- `rows` - Number of rows
- `columns` - Number of columns

**Returns:** A deterministic matrix

**Throws:**
- `ArgumentException` - If seed is null/empty or dimensions are not positive

```csharp
public static double ComputeFrobeniusNorm(SignatureMatrix matrix)
```
Computes the Frobenius norm of a matrix.

**Parameters:**
- `matrix` - The matrix

**Returns:** The Frobenius norm (square root of sum of squared elements)

**Throws:**
- `ArgumentNullException` - If matrix is null

```csharp
public static SignatureMatrix NormalizeMatrix(SignatureMatrix matrix)
```
Normalizes a matrix to have values between 0 and 1.

**Parameters:**
- `matrix` - The matrix to normalize

**Returns:** A new normalized matrix

**Throws:**
- `ArgumentNullException` - If matrix is null

---

## Usage Examples

### Basic Signing and Verification

```csharp
// Create a signer
var signer = new MatrixSigner(4);

// Sign a message
var message = "Hello, World!";
var signature = signer.Sign(message);

// Verify the signature
bool isValid = MatrixSigner.Verify(message, signature, signer.PublicKey);
// isValid == true
```

### Key Management

```csharp
// Export keys
var privateKeyBytes = signer.ExportPrivateKey();
var publicKeyBytes = signer.ExportPublicKey();

// Restore signer from private key
var restoredSigner = MatrixSigner.FromPrivateKey(privateKeyBytes, 4);

// Signatures will match
var sig1 = signer.Sign(message);
var sig2 = restoredSigner.Sign(message);
// sig1 == sig2
```

### Matrix Operations

```csharp
// Create matrices
var m1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
var m2 = new SignatureMatrix(new double[,] { { 5, 6 }, { 7, 8 } });

// Multiply
var product = m1.Multiply(m2);

// Add
var sum = m1.Add(m2);

// Transpose
var transpose = m1.Transpose();

// Serialize
var bytes = m1.ToBytes();
var restored = SignatureMatrix.FromBytes(bytes, 2, 2);
```

### Cryptographic Utilities

```csharp
// Generate random matrix
var random = CryptoUtilities.GenerateSecureRandomMatrix(4, 4);

// Generate deterministic matrix
var det = CryptoUtilities.GenerateDeterministicMatrix("my-seed", 4, 4);

// Compute hash
var hash = CryptoUtilities.ComputeMatrixHash(random);

// Compute norm
var norm = CryptoUtilities.ComputeFrobeniusNorm(random);

// Normalize
var normalized = CryptoUtilities.NormalizeMatrix(random);
```

## Security Considerations

- Uses `System.Security.Cryptography.RandomNumberGenerator` for secure random generation
- SHA-256 for message hashing and matrix fingerprinting
- Constant-time comparison to prevent timing attacks
- **Important:** This is an experimental signature scheme for educational purposes
- For production use, employ established algorithms: RSA, ECDSA, or EdDSA

## Thread Safety

The library classes are not inherently thread-safe. When using from multiple threads:
- Create separate `MatrixSigner` instances per thread, or
- Use appropriate locking mechanisms when sharing instances
