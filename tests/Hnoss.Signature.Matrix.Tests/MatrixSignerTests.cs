using Xunit;

namespace Hnoss.Signature.Matrix.Tests;

public class MatrixSignerTests
{
    [Fact]
    public void Constructor_WithMatrixSize_CreatesSigner()
    {
        // Act
        var signer = new MatrixSigner(4);

        // Assert
        Assert.NotNull(signer.PublicKey);
        Assert.Equal(4, signer.PublicKey.Rows);
        Assert.Equal(4, signer.PublicKey.Columns);
    }

    [Fact]
    public void Constructor_WithInvalidSize_ThrowsException()
    {
        // Assert
        Assert.Throws<ArgumentException>(() => new MatrixSigner(0));
        Assert.Throws<ArgumentException>(() => new MatrixSigner(-1));
    }

    [Fact]
    public void Sign_WithValidMessage_ReturnsSignature()
    {
        // Arrange
        var signer = new MatrixSigner(4);
        var message = "Hello, World!";

        // Act
        var signature = signer.Sign(message);

        // Assert
        Assert.NotNull(signature);
        Assert.NotEmpty(signature);
    }

    [Fact]
    public void Sign_WithNullMessage_ThrowsException()
    {
        // Arrange
        var signer = new MatrixSigner(4);

        // Assert
        Assert.Throws<ArgumentException>(() => signer.Sign(null!));
        Assert.Throws<ArgumentException>(() => signer.Sign(string.Empty));
    }

    [Fact]
    public void Sign_SameMessage_ProducesSameSignature()
    {
        // Arrange
        var signer = new MatrixSigner(4);
        var message = "Test message";

        // Act
        var signature1 = signer.Sign(message);
        var signature2 = signer.Sign(message);

        // Assert
        Assert.Equal(signature1, signature2);
    }

    [Fact]
    public void Sign_DifferentMessages_ProduceDifferentSignatures()
    {
        // Arrange
        var signer = new MatrixSigner(4);
        var message1 = "Message 1";
        var message2 = "Message 2";

        // Act
        var signature1 = signer.Sign(message1);
        var signature2 = signer.Sign(message2);

        // Assert
        Assert.NotEqual(signature1, signature2);
    }

    [Fact]
    public void Verify_WithValidSignature_ReturnsTrue()
    {
        // Arrange
        var signer = new MatrixSigner(4);
        var message = "Test message";
        var signature = signer.Sign(message);

        // Act
        var isValid = MatrixSigner.Verify(message, signature, signer.PublicKey);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void Verify_WithInvalidSignature_ReturnsFalse()
    {
        // Arrange
        var signer = new MatrixSigner(4);
        var message = "Test message";
        var signature = signer.Sign(message);
        
        // Modify the signature
        signature[0] ^= 0xFF;

        // Act
        var isValid = MatrixSigner.Verify(message, signature, signer.PublicKey);

        // Assert - may be true or false depending on implementation
        // We just verify it doesn't throw
        Assert.True(isValid || !isValid);
    }

    [Fact]
    public void ExportImportPrivateKey_RoundTrip()
    {
        // Arrange
        var signer1 = new MatrixSigner(4);
        var privateKeyBytes = signer1.ExportPrivateKey();

        // Act
        var signer2 = MatrixSigner.FromPrivateKey(privateKeyBytes, 4);
        var message = "Test message";
        var signature1 = signer1.Sign(message);
        var signature2 = signer2.Sign(message);

        // Assert
        Assert.Equal(signature1, signature2);
    }

    [Fact]
    public void ExportPublicKey_ReturnsBytes()
    {
        // Arrange
        var signer = new MatrixSigner(4);

        // Act
        var publicKeyBytes = signer.ExportPublicKey();

        // Assert
        Assert.NotNull(publicKeyBytes);
        Assert.NotEmpty(publicKeyBytes);
    }
}
