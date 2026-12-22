
using GuessingGame;

namespace GuessingGameAndGradeTracker.Tests;

public class GuessingGameServiceTests
{
    [Fact]
    public void MakeGuess_WhenGuessIsCorrect_ReturnsCorrect()
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        GuessResult result = service.MakeGuess(50);

        // Assert
        Assert.Equal(GuessResult.Correct, result);
        Assert.True(service.HasGuessedCorrectly);
        Assert.Equal(6, service.AttemptsRemaining);
    }

    [Fact]
    public void MakeGuess_WhenGuessIsTooLow_ReturnsTooLow()
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        GuessResult result = service.MakeGuess(30);

        // Assert
        Assert.Equal(GuessResult.TooLow, result);
    }

    [Fact]
    public void MakeGuess_WhenGuessIsTooHigh_ReturnsTooHigh()
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        GuessResult result = service.MakeGuess(70);

        // Assert
        Assert.Equal(GuessResult.TooHigh, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void MakeGuess_WhenGuessIsOutsideRange_ReturnsInvalidGuess(
        int guess)
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        GuessResult result = service.MakeGuess(guess);

        // Assert
        Assert.Equal(GuessResult.InvalidGuess, result);
        Assert.Equal(7, service.AttemptsRemaining);
    }

    [Fact]
    public void MakeGuess_WhenAttemptsAreExhausted_ReturnsNoAttemptsRemaining()
    {
        // Arrange
        GuessingGameService service = new(50, 2);

        // Act
        service.MakeGuess(30);
        service.MakeGuess(70);
        GuessResult result = service.MakeGuess(50);

        // Assert
        Assert.Equal(GuessResult.NoAttemptsRemaining, result);
        Assert.Equal(0, service.AttemptsRemaining);
    }

    [Fact]
    public void MakeGuess_WhenGuessIsIncorrect_ReducesAttemptsByOne()
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        service.MakeGuess(30);

        // Assert
        Assert.Equal(6, service.AttemptsRemaining);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Constructor_WithInvalidSecretNumber_ThrowsArgumentOutOfRangeException(
        int secretNumber)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GuessingGameService(secretNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidMaximumAttempts_ThrowsArgumentOutOfRangeException(
        int maxAttempts)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GuessingGameService(50, maxAttempts));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Constructor_WithBoundarySecretNumber_CreatesGameSuccessfully(
        int secretNumber)
    {
        // Act
        GuessingGameService service = new(secretNumber);

        // Assert
        Assert.Equal(7, service.AttemptsRemaining);
        Assert.False(service.HasGuessedCorrectly);
    }

    [Fact]
    public void MakeGuess_WhenCorrectGuessIsMadeOnFinalAttempt_WinsGame()
    {
        // Arrange
        GuessingGameService service = new(50, 2);

        // Act
        service.MakeGuess(30);
        GuessResult result = service.MakeGuess(50);

        // Assert
        Assert.Equal(GuessResult.Correct, result);
        Assert.True(service.HasGuessedCorrectly);
        Assert.Equal(0, service.AttemptsRemaining);
    }

    [Fact]
    public void MakeGuess_AfterCorrectGuess_ReturnsNoAttemptsRemaining()
    {
        // Arrange
        GuessingGameService service = new(50);
        service.MakeGuess(50);

        // Act
        GuessResult result = service.MakeGuess(30);

        // Assert
        Assert.Equal(GuessResult.NoAttemptsRemaining, result);
        Assert.True(service.HasGuessedCorrectly);
    }

    [Fact]
    public void MakeGuess_WhenNoAttemptsRemain_DoesNotChangeAttemptCount()
    {
        // Arrange
        GuessingGameService service = new(50, 1);
        service.MakeGuess(30);

        // Act
        GuessResult result = service.MakeGuess(70);

        // Assert
        Assert.Equal(GuessResult.NoAttemptsRemaining, result);
        Assert.Equal(0, service.AttemptsRemaining);
    }

    [Fact]
    public void MakeGuess_WhenGuessIsInvalid_DoesNotChangeGameState()
    {
        // Arrange
        GuessingGameService service = new(50);

        // Act
        service.MakeGuess(150);

        // Assert
        Assert.False(service.HasGuessedCorrectly);
        Assert.Equal(7, service.AttemptsRemaining);
    }
}
