# Contributing to Hnoss.Signature.Matrix

Thank you for your interest in contributing to Hnoss.Signature.Matrix! This document provides guidelines for contributing to the project.

## Code of Conduct

By participating in this project, you agree to maintain a respectful and collaborative environment.

## How to Contribute

### Reporting Issues

- Use the GitHub issue tracker to report bugs
- Before creating an issue, please check if a similar issue already exists
- Include as much detail as possible:
  - Version of the library
  - .NET version
  - Steps to reproduce the issue
  - Expected vs actual behavior
  - Code samples if applicable

### Suggesting Enhancements

- Use GitHub issues to suggest enhancements
- Clearly describe the feature and its use case
- Explain why this enhancement would be useful

### Pull Requests

1. **Fork the repository** and create your branch from `main`
2. **Make your changes**:
   - Follow the coding style of the project
   - Add tests for new functionality
   - Update documentation as needed
3. **Test your changes**:
   ```bash
   dotnet build
   dotnet test
   ```
4. **Commit your changes**:
   - Use clear and meaningful commit messages
   - Reference related issues in your commits
5. **Submit a pull request**

## Development Setup

### Prerequisites

- .NET 8.0 SDK or later
- Git
- A code editor (Visual Studio, VS Code, Rider, etc.)

### Building the Project

```bash
# Clone the repository
git clone https://github.com/EU-UNION-AI-PACT/Hnoss.Signature.Matrix.git
cd Hnoss.Signature.Matrix

# Build the solution
dotnet build Hnoss.Signature.Matrix.sln

# Run tests
dotnet test

# Run examples
cd examples/Hnoss.Signature.Matrix.Examples
dotnet run
```

## Coding Guidelines

### C# Style

- Use C# 12 features appropriately
- Enable nullable reference types
- Follow standard .NET naming conventions:
  - PascalCase for public members
  - camelCase for private fields with `_` prefix
  - PascalCase for properties
- Add XML documentation comments for public APIs

### Code Quality

- Write clean, readable code
- Keep methods focused and small
- Avoid unnecessary complexity
- Handle edge cases and validate inputs
- Use meaningful variable and method names

### Testing

- Write unit tests for new functionality
- Maintain or improve code coverage
- Use descriptive test names: `MethodName_Scenario_ExpectedBehavior`
- Include tests for edge cases and error conditions

### Documentation

- Update README.md if adding new features
- Add XML documentation comments for public APIs
- Update API.md for significant API changes
- Include code examples in documentation

## Project Structure

```
Hnoss.Signature.Matrix/
├── src/
│   └── Hnoss.Signature.Matrix/     # Main library code
├── tests/
│   └── Hnoss.Signature.Matrix.Tests/ # Unit tests
├── examples/
│   └── Hnoss.Signature.Matrix.Examples/ # Example applications
├── README.md                        # Project overview
├── API.md                          # API documentation
├── SECURITY.md                     # Security policy
└── CONTRIBUTING.md                 # This file
```

## Release Process

Releases are managed by project maintainers:

1. Update version in `.csproj` files
2. Update CHANGELOG.md
3. Create a git tag
4. Build and publish NuGet package
5. Create GitHub release

## Questions?

If you have questions about contributing, feel free to:
- Open an issue for discussion
- Contact the maintainers

## License

By contributing to Hnoss.Signature.Matrix, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to Hnoss.Signature.Matrix!
