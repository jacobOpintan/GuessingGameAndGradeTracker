
using GradeTracker;

namespace GuessingGameAndGradeTracker.Tests;

public class GradeTrackerServiceTests
{
    [Fact]
    public void AddStudent_WithValidDetails_AddsStudentSuccessfully()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act
        service.AddStudent("Jacob", 85);

        // Assert
        Assert.Single(service.Students);
        Assert.Equal("Jacob", service.Students[0].Name);
        Assert.Equal(85, service.Students[0].Score);
    }

    [Fact]
    public void AddStudent_WithWhitespaceAroundName_TrimsName()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act
        service.AddStudent("  Jacob  ", 85);

        // Assert
        Assert.Equal("Jacob", service.Students[0].Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddStudent_WithEmptyName_ThrowsArgumentException(string name)
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => service.AddStudent(name, 85));
    }

    [Fact]
    public void AddStudent_WithNullName_ThrowsArgumentException()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => service.AddStudent(null!, 85));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void AddStudent_WithOutOfRangeScore_ThrowsArgumentOutOfRangeException(
        decimal score)
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.AddStudent("Jacob", score));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void AddStudent_WithBoundaryScore_AddsStudentSuccessfully(
        decimal score)
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act
        service.AddStudent("Jacob", score);

        // Assert
        Assert.Equal(score, service.Students[0].Score);
    }

    [Fact]
    public void AddStudent_WhenCapacityIsReached_ThrowsInvalidOperationException()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        for (int i = 1; i <= 100; i++)
        {
            service.AddStudent($"Student {i}", 75);
        }

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => service.AddStudent("Extra Student", 80));

        Assert.Equal(100, service.Students.Count);
    }

    [Fact]
    public void GetClassAverage_WithMultipleStudents_ReturnsCorrectAverage()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Jacob", 80);
        service.AddStudent("John", 70);
        service.AddStudent("Mary", 90);

        // Act
        decimal result = service.GetClassAverage();

        // Assert
        Assert.Equal(80m, result);
    }

    [Fact]
    public void GetHighestScore_WithMultipleStudents_ReturnsHighestScore()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Jacob", 80);
        service.AddStudent("John", 70);
        service.AddStudent("Mary", 95);

        // Act
        decimal result = service.GetHighestScore();

        // Assert
        Assert.Equal(95m, result);
    }

    [Fact]
    public void GetLowestScore_WithMultipleStudents_ReturnsLowestScore()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Jacob", 80);
        service.AddStudent("John", 45);
        service.AddStudent("Mary", 95);

        // Act
        decimal result = service.GetLowestScore();

        // Assert
        Assert.Equal(45m, result);
    }

    [Fact]
    public void GetClassAverage_WhenNoStudentsExist_ThrowsArgumentException()
    {
        // Arrange
        GradeTrackerService service = new(new GradeCalculator());

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => service.GetClassAverage());
    }

    [Fact]
    public void GetClassAverage_WithPartiallyFilledArray_IgnoresUnusedPositions()
    {
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Student One", 60);
        service.AddStudent("Student Two", 90);

        decimal result = service.GetClassAverage();

        Assert.Equal(75, result);
    }
    [Fact]
    public void GetClassAverage_WithRegisteredZeroScore_IncludesZero()
    {
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Student One", 0);
        service.AddStudent("Student Two", 80);

        decimal result = service.GetClassAverage();

        Assert.Equal(40, result);
    }
    [Fact]
    public void Students_WithMultipleStudents_PreservesNamesAndScores()
    {
        GradeTrackerService service = new(new GradeCalculator());

        service.AddStudent("Alice", 85);
        service.AddStudent("John", 72);

        Assert.Collection(
            service.Students,
            student =>
            {
                Assert.Equal("Alice", student.Name);
                Assert.Equal(85, student.Score);
            },
            student =>
            {
                Assert.Equal("John", student.Name);
                Assert.Equal(72, student.Score);
            });
    }
}
