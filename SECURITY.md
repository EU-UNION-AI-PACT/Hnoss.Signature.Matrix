# Security Policy

## Reporting Security Vulnerabilities

If you discover a security vulnerability in Hnoss.Signature.Matrix, please report it by emailing the repository maintainers. Please do not disclose security vulnerabilities publicly until they have been addressed.

## Security Considerations

### Cryptographic Implementation

- This library uses `System.Security.Cryptography.RandomNumberGenerator` for secure random number generation
- SHA-256 is used for message hashing before signature generation
- The matrix-based signature scheme is experimental and designed for research and educational purposes

### Production Use

**Important**: This library implements a novel matrix-based signature scheme. While it demonstrates cryptographic concepts, it has not undergone extensive cryptanalysis or formal security proofs. For production systems requiring digital signatures, we recommend using well-established and thoroughly vetted algorithms such as:

- RSA (Rivest-Shamir-Adleman)
- ECDSA (Elliptic Curve Digital Signature Algorithm)
- EdDSA (Edwards-curve Digital Signature Algorithm)

### Best Practices

1. **Key Management**
   - Store private keys securely
   - Never expose private keys in logs or error messages
   - Use secure key storage mechanisms (HSM, key vaults, etc.)
   - Rotate keys periodically

2. **Implementation**
   - Always validate inputs
   - Use secure random number generation for key material
   - Implement proper error handling without leaking sensitive information
   - Keep dependencies up to date

3. **Usage**
   - Always verify signatures before trusting signed data
   - Use appropriate matrix sizes for your security requirements (larger is generally more secure but slower)
   - Consider the computational cost in your threat model

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 1.0.x   | :white_check_mark: |

## Security Updates

Security updates will be released as soon as possible after a vulnerability is confirmed. Users are encouraged to keep their installations up to date.

## Acknowledgments

We appreciate the security research community's efforts in responsibly disclosing vulnerabilities. Contributors who responsibly disclose security issues will be acknowledged (with permission) in release notes.
