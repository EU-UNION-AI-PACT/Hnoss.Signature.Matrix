# Hnoss.Signature.Matrix

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A cryptographic signature matrix library for secure digital signatures using matrix-based operations. Named after Hnoss, the Norse goddess representing treasure and beauty, this library provides a unique approach to digital signatures using matrix mathematics.

## 🌟 Features

- **Matrix-Based Cryptography**: Leverage matrix operations for signature generation
- **Digital Signatures**: Sign and verify messages using matrix-based keys
- **Secure Random Generation**: Cryptographically secure matrix generation
- **Key Management**: Export/import private and public keys
- **Deterministic Generation**: Create reproducible matrices from seeds
- **Matrix Operations**: Multiply, add, transpose, and normalize matrices
- **Full .NET 8.0 Support**: Modern C# implementation with nullable reference types

## 📦 Installation

### From NuGet (when published)
```bash
dotnet add package Hnoss.Signature.Matrix
```

### From Source
```bash
git clone https://github.com/EU-UNION-AI-PACT/Hnoss.Signature.Matrix.git
cd Hnoss.Signature.Matrix
dotnet build
```

## 🚀 Quick Start

### Basic Signature Generation

```csharp
using Hnoss.Signature.Matrix;

// Create a signer with a 4x4 matrix
var signer = new MatrixSigner(4);

// Sign a message
var message = "Hello, World!";
var signature = signer.Sign(message);

// Verify the signature
bool isValid = MatrixSigner.Verify(message, signature, signer.PublicKey);
Console.WriteLine($"Signature valid: {isValid}");
```

### Matrix Operations

```csharp
// Create matrices
var matrix1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
var matrix2 = new SignatureMatrix(new double[,] { { 5, 6 }, { 7, 8 } });

// Multiply matrices
var product = matrix1.Multiply(matrix2);

// Add matrices
var sum = matrix1.Add(matrix2);

// Transpose
var transpose = matrix1.Transpose();
```

### Key Management

```csharp
// Generate a key pair
var (privateKey, publicKey) = CryptoUtilities.GenerateKeyPair(4);

// Export keys
var privateKeyBytes = signer.ExportPrivateKey();
var publicKeyBytes = signer.ExportPublicKey();

// Restore signer from private key
var restoredSigner = MatrixSigner.FromPrivateKey(privateKeyBytes, 4);
```

### Advanced Utilities

```csharp
// Generate deterministic matrix from seed
var matrix = CryptoUtilities.GenerateDeterministicMatrix("my-seed", 4, 4);

// Compute matrix hash
var hash = CryptoUtilities.ComputeMatrixHash(matrix);

// Calculate Frobenius norm
var norm = CryptoUtilities.ComputeFrobeniusNorm(matrix);

// Normalize matrix values
var normalized = CryptoUtilities.NormalizeMatrix(matrix);
```

## 📚 Documentation

### Core Classes

#### `SignatureMatrix`
The fundamental matrix class supporting:
- Matrix creation and initialization
- Basic operations (multiply, add, transpose)
- Serialization to/from byte arrays
- Indexer access to matrix elements

#### `MatrixSigner`
Digital signature functionality:
- Key generation (private/public key pairs)
- Message signing with SHA-256 hashing
- Signature verification
- Key export/import

#### `CryptoUtilities`
Helper utilities for:
- Secure random matrix generation
- Key pair generation
- Deterministic matrix creation from seeds
- Matrix hashing and normalization
- Frobenius norm calculation

## 🔧 Building and Testing

### Build the solution
```bash
dotnet build Hnoss.Signature.Matrix.sln
```

### Run tests
```bash
dotnet test
```

### Run examples
```bash
cd examples/Hnoss.Signature.Matrix.Examples
dotnet run
```

## 🏗️ Project Structure

```
Hnoss.Signature.Matrix/
├── src/
│   └── Hnoss.Signature.Matrix/        # Main library
│       ├── SignatureMatrix.cs          # Core matrix class
│       ├── MatrixSigner.cs             # Signature operations
│       └── CryptoUtilities.cs          # Utility functions
├── tests/
│   └── Hnoss.Signature.Matrix.Tests/  # Unit tests
├── examples/
│   └── Hnoss.Signature.Matrix.Examples/ # Usage examples
└── Hnoss.Signature.Matrix.sln          # Solution file
```

## 🔐 Security Considerations

- This library uses `System.Security.Cryptography` for secure random number generation
- SHA-256 is used for message hashing
- The matrix-based signature scheme is designed for educational and experimental purposes
- For production use, consider established signature algorithms (RSA, ECDSA, EdDSA)
- Always keep private keys secure and never expose them

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🌍 About Hnoss

In Norse mythology, Hnoss is the daughter of Freyja, and her name means "treasure" or "jewel". Any beautiful or precious object was called "hnossir" in her honor. This library embodies the concept of something valuable and secure - protecting digital treasures through cryptographic signatures.

## 🔗 Links

- [Repository](https://github.com/EU-UNION-AI-PACT/Hnoss.Signature.Matrix)
- [EU AI Pact](https://digital-strategy.ec.europa.eu/en/policies/ai-pact)

## 📮 Contact

For questions or support, please open an issue on GitHub.

---

**Developed with ❤️ by EU-UNION-AI-PACT**
