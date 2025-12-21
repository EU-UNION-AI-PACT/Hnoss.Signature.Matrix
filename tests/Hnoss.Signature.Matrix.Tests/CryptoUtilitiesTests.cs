using Xunit;

namespace Hnoss.Signature.Matrix.Tests;

public class CryptoUtilitiesTests
{
    [Fact]
    public void GenerateSecureRandomMatrix_CreatesMatrix()
    {
        // Act
        var matrix = CryptoUtilities.GenerateSecureRandomMatrix(3, 4);

        // Assert
        Assert.NotNull(matrix);
        Assert.Equal(3, matrix.Rows);
        Assert.Equal(4, matrix.Columns);
    }

    [Fact]
    public void GenerateKeyPair_CreatesKeyPair()
    {
        // Act
        var (privateKey, publicKey) = CryptoUtilities.GenerateKeyPair(4);

        // Assert
        Assert.NotNull(privateKey);
        Assert.NotNull(publicKey);
        Assert.Equal(4, privateKey.Rows);
        Assert.Equal(4, publicKey.Rows);
    }

    [Fact]
    public void ComputeMatrixHash_ReturnsHash()
    {
        // Arrange
        var matrix = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

        // Act
        var hash = CryptoUtilities.ComputeMatrixHash(matrix);

        // Assert
        Assert.NotNull(hash);
        Assert.Equal(32, hash.Length); // SHA-256 produces 32 bytes
    }

    [Fact]
    public void ComputeMatrixHash_SameMatrix_SameHash()
    {
        // Arrange
        var matrix1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
        var matrix2 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });

        // Act
        var hash1 = CryptoUtilities.ComputeMatrixHash(matrix1);
        var hash2 = CryptoUtilities.ComputeMatrixHash(matrix2);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void GenerateDeterministicMatrix_SameSeed_SameMatrix()
    {
        // Arrange
        var seed = "test-seed";

        // Act
        var matrix1 = CryptoUtilities.GenerateDeterministicMatrix(seed, 3, 3);
        var matrix2 = CryptoUtilities.GenerateDeterministicMatrix(seed, 3, 3);

        // Assert
        for (int i = 0; i < matrix1.Rows; i++)
        {
            for (int j = 0; j < matrix1.Columns; j++)
            {
                Assert.Equal(matrix1[i, j], matrix2[i, j]);
            }
        }
    }

    [Fact]
    public void GenerateDeterministicMatrix_DifferentSeeds_DifferentMatrices()
    {
        // Act
        var matrix1 = CryptoUtilities.GenerateDeterministicMatrix("seed1", 3, 3);
        var matrix2 = CryptoUtilities.GenerateDeterministicMatrix("seed2", 3, 3);

        // Assert
        bool different = false;
        for (int i = 0; i < matrix1.Rows; i++)
        {
            for (int j = 0; j < matrix1.Columns; j++)
            {
                if (Math.Abs(matrix1[i, j] - matrix2[i, j]) > 1e-10)
                {
                    different = true;
                    break;
                }
            }
            if (different) break;
        }
        Assert.True(different);
    }

    [Fact]
    public void ComputeFrobeniusNorm_ReturnsCorrectValue()
    {
        // Arrange
        var matrix = new SignatureMatrix(new double[,] { { 3, 4 }, { 0, 0 } });

        // Act
        var norm = CryptoUtilities.ComputeFrobeniusNorm(matrix);

        // Assert
        Assert.Equal(5.0, norm, 5); // sqrt(3^2 + 4^2) = 5
    }

    [Fact]
    public void NormalizeMatrix_ReturnsNormalizedMatrix()
    {
        // Arrange
        var matrix = new SignatureMatrix(new double[,] { { -10, 0 }, { 5, 10 } });

        // Act
        var normalized = CryptoUtilities.NormalizeMatrix(matrix);

        // Assert
        Assert.True(normalized[0, 0] >= 0 && normalized[0, 0] <= 1);
        Assert.True(normalized[0, 1] >= 0 && normalized[0, 1] <= 1);
        Assert.True(normalized[1, 0] >= 0 && normalized[1, 0] <= 1);
        Assert.True(normalized[1, 1] >= 0 && normalized[1, 1] <= 1);
    }
}
