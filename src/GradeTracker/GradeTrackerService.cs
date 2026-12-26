namespace GradeTracker;

public class GradeTrackerService
{
    private const int MaximumStudents = 100;

    private readonly string[] _names = new string[MaximumStudents];
    private readonly decimal[] _scores = new decimal[MaximumStudents];

    private readonly GradeCalculator _calculator;

    private int _studentCount;

    public IReadOnlyList<Student> Students
    {
        get
        {
            Student[] students = new Student[_studentCount];

            for (int i = 0; i < _studentCount; i++)
            {
                students[i] = new Student(_names[i], _scores[i]);
            }

            return Array.AsReadOnly(students);
        }
    }

    public GradeTrackerService(GradeCalculator calculator)
    {
        _calculator = calculator
            ?? throw new ArgumentNullException(nameof(calculator));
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

        if (_studentCount >= MaximumStudents)
        {
            throw new InvalidOperationException(
                "Student capacity has been reached.");
        }

        _names[_studentCount] = name.Trim();
        _scores[_studentCount] = score;

        _studentCount++;
    }

    public decimal GetClassAverage()
    {
        return _calculator.CalculateAverage(GetActiveScores());
    }

    public decimal GetHighestScore()
    {
        return _calculator.GetHighestScore(GetActiveScores());
    }

    public decimal GetLowestScore()
    {
        return _calculator.GetLowestScore(GetActiveScores());
    }

    private decimal[] GetActiveScores()
    {
        decimal[] activeScores = new decimal[_studentCount];

        Array.Copy(_scores, activeScores, _studentCount);

        return activeScores;
    }
}

public record Student(string Name, decimal Score);