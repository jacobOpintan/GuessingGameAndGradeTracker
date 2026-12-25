# Guessing Game and Grade Tracker

A C# console application solution containing two beginner-friendly programs: a Guessing Game and a Grade Tracker.

Both applications demonstrate fundamental C# programming concepts, including variables, collections, loops, conditional statements, methods, input validation, exception handling, separation of concerns, and automated unit testing.

## Applications

### 1. Guessing Game

A number guessing game in which the user tries to guess a randomly generated number between 1 and 100.

**Features**
- Generates a random number between 1 and 100.
- Gives the user a maximum of 7 attempts.
- Provides hints indicating whether a guess is too high or too low.
- Validates user input.
- Displays a success message when the correct number is guessed.
- Reveals the secret number when the user runs out of attempts.
- Provides a repeating menu that allows users to play multiple rounds or quit.

### 2. Grade Tracker

A console application for recording student names and scores and displaying their academic results.

**Features**
- Adds student names and scores.
- Stores student names and scores in arrays during the application session.
- Validates student names and scores.
- Displays each student's score and corresponding grade.
- Calculates the class average.
- Identifies the highest and lowest scores.
- Enforces a maximum capacity of 100 students.
- Provides a repeating menu until the user chooses to exit.


**Grading scale**

| Score | Grade |
|---|---|
| 80–100 | A |
| 70–79 | B |
| 60–69 | C |
| 50–59 | D |
| 0–49 | F |

## Technologies

- C#
- .NET 9
- xUnit
- Visual Studio Code

## Project Structure

```text
GuessingGameAndGradeTracker/
├── src/
│   ├── GuessingGame/
│   │   ├── Game.cs
│   │   ├── GuessingGameService.cs
│   │   ├── Program.cs
│   │   └── GuessingGame.csproj
│   │
│   └── GradeTracker/
│       ├── GradeCalculator.cs
│       ├── GradeTrackerService.cs
│       ├── GradeTrackerApp.cs
│       ├── Program.cs
│       └── GradeTracker.csproj
│
├── Tests/
│   └── GuessingGameAndGradeTracker.Tests/
│       ├── GuessingGameServiceTests.cs
│       ├── GradeCalculatorTests.cs
│       ├── GradeTrackerServiceTests.cs
│       └── GuessingGameAndGradeTracker.Tests.csproj
│
├── GuessingGameAndGradeTracker.sln
├── README.md
└── TEST_COVERAGE.md
```

## Getting Started

### Prerequisites

- .NET 9 SDK or later.
- Git.
- A code editor such as Visual Studio Code.

### Clone the repository

```bash
git clone https://github.com/jacobOpintan/GuessingGameAndGradeTracker.git
```

Navigate into the project directory:

```bash
cd GuessingGameAndGradeTracker
```

### Build the solution

```bash
dotnet build GuessingGameAndGradeTracker.sln
```

### Run the Guessing Game

```bash
dotnet run --project src/GuessingGame
```

### Run the Grade Tracker

```bash
dotnet run --project src/GradeTracker
```

## Running Automated Tests

The solution uses xUnit to test the application's business logic independently of the console interface.

Run the complete test suite from the repository root:

```bash
dotnet test GuessingGameAndGradeTracker.sln
```

To run tests with detailed output:

```bash
dotnet test GuessingGameAndGradeTracker.sln --verbosity normal
```

The automated tests cover:

- Guessing game behaviour, including correct, incorrect, and invalid guesses.
- Game attempt limits and completion states.
- Grade calculation and grading boundaries.
- Average, highest, and lowest score calculations.
- Student registration and validation.
- Student capacity restrictions.
- Class statistics.
- Invalid, empty, and null input handling.

The latest successful test run completed with 62 passing tests and zero failures.

For a detailed breakdown of tested and untested areas, see [TEST_COVERAGE.md](TEST_COVERAGE.md).

## Design and Architecture

The solution separates console interaction from application logic to improve maintainability and testability.

### Guessing Game

- `Game.cs` handles console interaction and the game flow.
- `GuessingGameService.cs` contains the guessing rules, attempt management, and game state.
- `GuessingGameServiceTests.cs` tests the game service independently of console input.

### Grade Tracker

- `GradeTrackerApp.cs` manages the menu and console interaction.
- `GradeTrackerService.cs` manages student records, validates student details, and provides class statistics.
- `GradeCalculator.cs` handles grade assignment and score calculations.
- `GradeTrackerServiceTests.cs` tests student management and class statistics.
- `GradeCalculatorTests.cs` tests the calculation and grading logic.

The Grade Tracker uses constructor dependency injection to provide the `GradeCalculator` to the `GradeTrackerService`. This makes dependencies explicit and improves testability.

## Assumptions and Limitations

- The Guessing Game generates numbers between 1 and 100 and allows a maximum of 7 attempts.
- The Grade Tracker supports a maximum of 100 students per application session.
- Student records are stored in memory and are lost when the application closes.
- The grading scale follows the ranges documented above.
- Automated tests focus primarily on application logic rather than interactive console behaviour.
- Decimal scores use invariant culture, so a period (.) is required as the decimal separator.
- The applications detect end-of-file (EOF) during score and guess input and stop the current operation gracefully.

## Future Improvements

- Persist student records using a file or database.
- Allow users to edit and delete student records.
- Introduce more detailed student performance reports.
- Add configurable difficulty levels to the Guessing Game.
- Introduce integration and end-to-end tests for console interactions.