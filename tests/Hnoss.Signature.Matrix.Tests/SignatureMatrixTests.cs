using Xunit;

namespace Hnoss.Signature.Matrix.Tests;

public class SignatureMatrixTests
{
    [Fact]
    public void Constructor_WithDimensions_CreatesMatrix()
    {
        // Arrange & Act
        var matrix = new SignatureMatrix(3, 4);

        // Assert
        Assert.Equal(3, matrix.Rows);
        Assert.Equal(4, matrix.Columns);
    }

    [Fact]
    public void Constructor_WithInvalidDimensions_ThrowsException()
    {
        // Assert
        Assert.Throws<ArgumentException>(() => new SignatureMatrix(0, 5));
        Assert.Throws<ArgumentException>(() => new SignatureMatrix(5, 0));
        Assert.Throws<ArgumentException>(() => new SignatureMatrix(-1, 5));
    }

    [Fact]
    public void Constructor_WithArray_CreatesMatrix()
    {
        // Arrange
        var data = new double[,] { { 1, 2 }, { 3, 4 } };

        // Act
        var matrix = new SignatureMatrix(data);

        // Assert
        Assert.Equal(2, matrix.Rows);
        Assert.Equal(2, matrix.Columns);
        Assert.Equal(1, matrix[0, 0]);
        Assert.Equal(4, matrix[1, 1]);
    }

    [Fact]
    public void Multiply_WithCompatibleMatrix_ReturnsResult()
    {
        // Arrange
        var m1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
        var m2 = new SignatureMatrix(new double[,] { { 5, 6 }, { 7, 8 } });

        // Act
        var result = m1.Multiply(m2);

        // Assert
        Assert.Equal(2, result.Rows);
        Assert.Equal(2, result.Columns);
        Assert.Equal(19, result[0, 0]); // 1*5 + 2*7
        Assert.Equal(22, result[0, 1]); // 1*6 + 2*8
        Assert.Equal(43, result[1, 0]); // 3*5 + 4*7
        Assert.Equal(50, result[1, 1]); // 3*6 + 4*8
    }

    [Fact]
    public void Multiply_WithIncompatibleMatrix_ThrowsException()
    {
        // Arrange
        var m1 = new SignatureMatrix(2, 3);
        var m2 = new SignatureMatrix(4, 2);

        // Assert
        Assert.Throws<ArgumentException>(() => m1.Multiply(m2));
    }

    [Fact]
    public void Add_WithCompatibleMatrix_ReturnsResult()
    {
        // Arrange
        var m1 = new SignatureMatrix(new double[,] { { 1, 2 }, { 3, 4 } });
        var m2 = new SignatureMatrix(new double[,] { { 5, 6 }, { 7, 8 } });

        // Act
        var result = m1.Add(m2);

        // Assert
        Assert.Equal(2, result.Rows);
        Assert.Equal(2, result.Columns);
        Assert.Equal(6, result[0, 0]);
        Assert.Equal(8, result[0, 1]);
        Assert.Equal(10, result[1, 0]);
        Assert.Equal(12, result[1, 1]);
    }

    [Fact]
    public void Transpose_ReturnsTransposedMatrix()
    {
        // Arrange
        var matrix = new SignatureMatrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });

        // Act
        var result = matrix.Transpose();

        // Assert
        Assert.Equal(3, result.Rows);
        Assert.Equal(2, result.Columns);
        Assert.Equal(1, result[0, 0]);
        Assert.Equal(4, result[0, 1]);
        Assert.Equal(2, result[1, 0]);
        Assert.Equal(5, result[1, 1]);
        Assert.Equal(3, result[2, 0]);
        Assert.Equal(6, result[2, 1]);
    }

    [Fact]
    public void ToBytes_AndFromBytes_RoundTrip()
    {
        // Arrange
        var original = new SignatureMatrix(new double[,] { { 1.5, 2.7 }, { 3.9, 4.2 } });

        // Act
        var bytes = original.ToBytes();
        var restored = SignatureMatrix.FromBytes(bytes, 2, 2);

        // Assert
        Assert.Equal(original.Rows, restored.Rows);
        Assert.Equal(original.Columns, restored.Columns);
        Assert.Equal(original[0, 0], restored[0, 0]);
        Assert.Equal(original[0, 1], restored[0, 1]);
        Assert.Equal(original[1, 0], restored[1, 0]);
        Assert.Equal(original[1, 1], restored[1, 1]);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        // Arrange
        var matrix = new SignatureMatrix(new double[,] { { 1.5, 2.7 }, { 3.9, 4.2 } });

        // Act
        var str = matrix.ToString();

        // Assert
        Assert.Contains("SignatureMatrix", str);
        Assert.Contains("2x2", str);
    }
}
