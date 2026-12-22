
namespace GradeTracker;

public class GradeTrackerService
{
    private const int MaximumStudents = 100;

    private readonly List<Student> _students = [];

    private readonly GradeCalculator _calculator ;

    public IReadOnlyList<Student> Students => _students.AsReadOnly();

    public GradeTrackerService (GradeCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public void AddStudent(string name, decimal score)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Student name cannot be empty.",
                nameof(name));
        }

        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score),
                "Score must be between 0 and 100.");
        }

        if (_students.Count >= MaximumStudents)
        {
            throw new InvalidOperationException(
                "Student capacity has been reached.");
        }

        _students.Add(new Student(name.Trim(), score));
    }

    public decimal GetClassAverage()
    {
        return _calculator.CalculateAverage(
            _students.Select(student => student.Score).ToArray());
    }

    public decimal GetHighestScore()
    {
        return _calculator.GetHighestScore(
            _students.Select(student => student.Score).ToArray());
    }

    public decimal GetLowestScore()
    {
        return _calculator.GetLowestScore(
            _students.Select(student => student.Score).ToArray());
    }
}

public record Student(string Name, decimal Score);
