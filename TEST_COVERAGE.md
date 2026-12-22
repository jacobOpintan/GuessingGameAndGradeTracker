
# Test Coverage

## Overview

This project uses xUnit to test the core business logic of the Guessing Game and Grade Tracker applications. The tests are designed to verify expected behaviour, validate input handling, and check how the applications respond to invalid conditions and boundary values.

## What Is Tested

### Grade Calculator

The GradeCalculator tests cover:

- Calculating the average of student scores.
- Identifying the highest and lowest scores.
- Assigning the correct grades based on score ranges.
- Testing grade boundary values, including 0, 50, 60, 70, 80, and 100.
- Handling empty and null score arrays.
- Rejecting scores outside the valid range of 0 to 100.

### Grade Tracker Service

The GradeTrackerService tests cover:

- Adding students with valid details.
- Trimming unnecessary whitespace from student names.
- Rejecting empty and null student names.
- Rejecting scores outside the valid range.
- Accepting boundary scores of 0 and 100.
- Enforcing the maximum student capacity of 100.
- Calculating class averages.
- Identifying the highest and lowest student scores.
- Handling requests for class averages when no students exist.

### Guessing Game Service

The GuessingGameService tests cover:

- Creating games with valid secret numbers and attempt limits.
- Rejecting invalid secret numbers and attempt limits.
- Handling the minimum and maximum valid secret numbers.
- Correct guesses, guesses that are too high, and guesses that are too low.
- Rejecting guesses outside the valid range.
- Ensuring invalid guesses do not consume attempts.
- Reducing the remaining attempts after incorrect guesses.
- Handling exhausted attempts.
- Winning on the final available attempt.
- Preventing further guesses after the game has been won.

## What Is Not Tested

The following areas are not directly covered by the current automated unit tests:

- Console input and output interactions.
- Full end-to-end execution of the applications through their menus.
- Random number generation in the Guessing Game.
- User experience and console formatting.
- Performance and load testing.

These areas were not included because the primary focus of this assignment was testing the core application logic and improving its testability.

## Testing Tools

- .NET 9
- xUnit
- .NET test runner

## Running the Tests

From the project root directory, run:

```powershell
dotnet test
```

To build the solution, run:

```powershell
dotnet build
```

The latest successful test run completed with 59 passing tests and zero failures.
