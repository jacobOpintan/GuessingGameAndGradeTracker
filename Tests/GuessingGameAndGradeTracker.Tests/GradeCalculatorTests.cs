
using GradeTracker;

namespace GuessingGameAndGradeTracker.Tests;

public class GradeCalculatorTests
{
    private readonly GradeCalculator _calculator = new();

    [Fact]
    public void CalculateAverage_ReturnsCorrectAverage()
    {
        // Arrange
        decimal[] scores = { 75, 80, 65, 90, 55 };

        // Act
        decimal result = _calculator.CalculateAverage(scores);

        // Assert
        Assert.Equal(73m, result);
    }

    [Fact]
    public void GetHighestScore_ReturnsHighestValue()
    {
        // Arrange
        decimal[] scores = { 75, 80, 65, 90, 55 };

        // Act
        decimal result = _calculator.GetHighestScore(scores);

        // Assert
        Assert.Equal(90m, result);
    }

    [Fact]
    public void GetLowestScore_ReturnsLowestValue()
    {
        // Arrange
        decimal[] scores = { 75, 80, 65, 90, 55 };

        // Act
        decimal result = _calculator.GetLowestScore(scores);

        // Assert
        Assert.Equal(55m, result);
    }

    [Theory]
    [InlineData(85, "A")]
    [InlineData(75, "B")]
    [InlineData(65, "C")]
    [InlineData(55, "D")]
    [InlineData(45, "F")]
    public void GetGrade_ReturnsCorrectGrade(
        decimal score,
        string expectedGrade)
    {
        // Act
        string result = _calculator.GetGrade(score);

        // Assert
        Assert.Equal(expectedGrade, result);
    }

    [Theory]
    [InlineData(100, "A")]
    [InlineData(80, "A")]
    [InlineData(79.99, "B")]
    [InlineData(70, "B")]
    [InlineData(69.99, "C")]
    [InlineData(60, "C")]
    [InlineData(59.99, "D")]
    [InlineData(50, "D")]
    [InlineData(49.99, "F")]
    [InlineData(0, "F")]
    public void GetGrade_WithBoundaryScores_ReturnsCorrectGrade(
        decimal score,
        string expectedGrade)
    {
        // Act
        string result = _calculator.GetGrade(score);

        // Assert
        Assert.Equal(expectedGrade, result);
    }

    [Fact]
    public void CalculateAverage_WithEmptyArray_ThrowsArgumentException()
    {
        // Arrange
        decimal[] scores = [];

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateAverage(scores));
    }

    [Fact]
    public void GetHighestScore_WithEmptyArray_ThrowsArgumentException()
    {
        // Arrange
        decimal[] scores = [];

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _calculator.GetHighestScore(scores));
    }

    [Fact]
    public void GetLowestScore_WithEmptyArray_ThrowsArgumentException()
    {
        // Arrange
        decimal[] scores = [];

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _calculator.GetLowestScore(scores));
    }

    [Fact]
    public void CalculateAverage_WithNullArray_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => _calculator.CalculateAverage(null!));
    }

    [Fact]
    public void GetHighestScore_WithNullArray_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => _calculator.GetHighestScore(null!));
    }

    [Fact]
    public void GetLowestScore_WithNullArray_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => _calculator.GetLowestScore(null!));
    }

    [Fact]
    public void CalculateAverage_WithOutOfRangeScore_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        decimal[] scores = { 75, 105, 65 };

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateAverage(scores));
    }

    [Fact]
    public void GetGrade_WithOutOfRangeScore_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.GetGrade(110));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void GetGrade_WithInvalidScore_ThrowsArgumentOutOfRangeException(
        decimal score)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.GetGrade(score));
    }
}
