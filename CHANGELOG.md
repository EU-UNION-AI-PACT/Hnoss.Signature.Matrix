# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-12-21

### Added
- Initial release of Hnoss.Signature.Matrix
- `SignatureMatrix` class for matrix operations
  - Matrix creation and initialization
  - Matrix multiplication, addition, and transposition
  - Serialization to/from byte arrays
- `MatrixSigner` class for digital signatures
  - Key pair generation (private/public keys)
  - Message signing with SHA-256 hashing
  - Signature verification
  - Key export and import functionality
- `CryptoUtilities` class with helper functions
  - Secure random matrix generation
  - Deterministic matrix generation from seeds
  - Matrix hashing (SHA-256)
  - Frobenius norm calculation
  - Matrix normalization
- Comprehensive unit tests
- Example applications demonstrating library usage
- Full XML documentation for IntelliSense support
- MIT License
- Security policy documentation

### Security
- Uses cryptographically secure random number generation
- Implements SHA-256 for message hashing
- Note: This is an experimental signature scheme; use established algorithms for production

[1.0.0]: https://github.com/EU-UNION-AI-PACT/Hnoss.Signature.Matrix/releases/tag/v1.0.0
