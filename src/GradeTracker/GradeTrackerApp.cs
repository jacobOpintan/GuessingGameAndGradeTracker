
using System.Globalization;

namespace GradeTracker;

public class GradeTrackerApp
{
    private readonly GradeTrackerService _service = new(new GradeCalculator());

    public void Start()
    {
        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();

            int? option = GetMenuOption();
            if (option is null)
            {
                Console.WriteLine("\nInput stream closed. Goodbye!");
                break;
            }

            switch (option)
            {
                case 1:
                    if (!AddStudent())
                    {
                        isRunning=false;
                        Console.WriteLine("Input stream closed. Goodbye!");
                    }
                    break;

                case 2:
                    DisplayStudentResults();
                    break;

                case 3:
                    DisplayClassStatistics();
                    break;

                case 4:
                    isRunning = false;
                    Console.WriteLine("Thank you for using Grade Tracker!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Select 1, 2, 3 or 4.");
                    break;
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("          GRADE TRACKER");
        Console.WriteLine("================================");

        Console.WriteLine("1. Add Student");
        Console.WriteLine("2. Display Student Results");
        Console.WriteLine("3. Display Class Statistics");
        Console.WriteLine("4. Exit");

        Console.WriteLine("================================");
    }

    private int? GetMenuOption()
    {
        Console.Write("Select an option: ");

        string? input = Console.ReadLine();

        if(input is null)
        {
            return null;
        }

        if (int.TryParse(input, out int option))
        {
            return option;
        }

        return -1;
    }

    private bool AddStudent()
    {
        Console.Write("Enter student name: ");

        string? name = Console.ReadLine();
        if (name is null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Student name cannot be empty.");
            return true;
        }

        if (!TryGetValidScore(out decimal score))
        {
            return false;
        }

        try
        {
            _service.AddStudent(name, score);
            Console.WriteLine("Student added successfully!");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
        }
        return true;
    }

    private bool TryGetValidScore(out decimal score)
    {
        score = 0;

        while (true)
        {
            Console.Write("Enter student score (0-100): ");

            string? input = Console.ReadLine();

            if (input is null)
            {
                return false;
            }

            if (!decimal.TryParse(
                input,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite,
                CultureInfo.InvariantCulture,
                out score))
            {
                Console.WriteLine("Invalid input. Enter a valid score.");
                continue;
            }

            if (score < 0 || score > 100)
            {
                Console.WriteLine("Score must be between 0 and 100.");
                continue;
            }

            return true;
        }
    }

    private void DisplayStudentResults()
    {
        if (_service.Students.Count == 0)
        {
            Console.WriteLine("No students have been registered yet.");
            return;
        }

        Console.WriteLine("\n================================");
        Console.WriteLine("         STUDENT RESULTS");
        Console.WriteLine("================================");

        Console.WriteLine("{0,-20} {1,-10} {2,-10}",
            "Name", "Score", "Grade");

        Console.WriteLine("--------------------------------");

        foreach (Student student in _service.Students)
        {
            string grade = new GradeCalculator().GetGrade(student.Score);

            Console.WriteLine("{0,-20} {1,-10:F2} {2,-10}",
                student.Name,
                student.Score,
                grade);
        }

        Console.WriteLine("--------------------------------");
    }

    private void DisplayClassStatistics()
    {
        if (_service.Students.Count == 0)
        {
            Console.WriteLine("No student records available.");
            return;
        }

        decimal average = _service.GetClassAverage();
        decimal highest = _service.GetHighestScore();
        decimal lowest = _service.GetLowestScore();

        Console.WriteLine("\n================================");
        Console.WriteLine("         CLASS STATISTICS");
        Console.WriteLine("================================");

        Console.WriteLine($"Number of students: {_service.Students.Count}");
        Console.WriteLine($"Class average: {average:F2}");
        Console.WriteLine($"Highest score: {highest:F2}");
        Console.WriteLine($"Lowest score: {lowest:F2}");
    }
}
