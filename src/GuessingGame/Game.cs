
using System;

namespace GuessingGame;

public class Game
{
    private readonly Random _random = new();

    private const int MaximumAttempts = 7;

    public void Start()
    {
        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();

            Console.Write("Select an option: ");
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("\nInput stream closed. Goodbye!");
                break;
            }

            if (!int.TryParse(input, out int option))
            {
                Console.WriteLine("Invalid input. Enter 1 or 2.");
                continue;
            }

            switch (option)
            {
                case 1:
                    PlayRound();
                    break;

                case 2:
                    isRunning = false;
                    Console.WriteLine("Thank you for playing!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Select 1 or 2.");
                    break;
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("       NUMBER GUESSING GAME");
        Console.WriteLine("================================");
        Console.WriteLine("1. Play Game");
        Console.WriteLine("2. Quit");
        Console.WriteLine("================================");
    }

    private void PlayRound()
    {
        int secretNumber = _random.Next(
            GuessingGameService.MinimumNumber,
            GuessingGameService.MaximumNumber + 1
        );

        GuessingGameService gameService = new(
            secretNumber,
            MaximumAttempts
        );

        DisplayWelcomeMessage();

        while (gameService.AttemptsRemaining > 0 &&
               !gameService.HasGuessedCorrectly)
        {
            if (!TryGetValidGuess(out int guess))
            {
                return;
            }

            GuessResult result = gameService.MakeGuess(guess);

            DisplayGuessResult(result, gameService.AttemptsRemaining);
        }

        DisplayFinalResult(gameService, secretNumber);
    }

    private void DisplayWelcomeMessage()
    {
        Console.WriteLine("\nGuess a number between " +
            $"{GuessingGameService.MinimumNumber} and " +
            $"{GuessingGameService.MaximumNumber}.");

        Console.WriteLine($"You have {MaximumAttempts} attempts.");
    }

    private bool TryGetValidGuess(out int guess)
    {
        guess = 0;

        while (true)
        {
            Console.Write($"Enter your guess ({GuessingGameService.MinimumNumber}-" + $"{GuessingGameService.MaximumNumber}): ");

            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("\nInput stream closed.");
                return false;
            }

            if (!int.TryParse(input, out guess))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            if (guess < GuessingGameService.MinimumNumber ||
                guess > GuessingGameService.MaximumNumber)
            {
                Console.WriteLine("Guess must be between " +
                    $"{GuessingGameService.MinimumNumber} and " +
                    $"{GuessingGameService.MaximumNumber}.");

                continue;
            }

            return true;
        }
    }

    private void DisplayGuessResult(
        GuessResult result,
        int attemptsRemaining)
    {
        switch (result)
        {
            case GuessResult.Correct:
                Console.WriteLine(
                    "Congratulations! You guessed correctly!");
                break;

            case GuessResult.TooLow:
                Console.WriteLine("Too low!");
                break;

            case GuessResult.TooHigh:
                Console.WriteLine("Too high!");
                break;

            case GuessResult.InvalidGuess:
                Console.WriteLine("Invalid guess.");
                break;

            case GuessResult.NoAttemptsRemaining:
                Console.WriteLine("No attempts remaining.");
                break;
        }

        if (result != GuessResult.Correct &&
            result != GuessResult.NoAttemptsRemaining)
        {
            Console.WriteLine($"Attempts remaining: {attemptsRemaining}");
        }
    }

    private void DisplayFinalResult(
        GuessingGameService gameService,
        int secretNumber)
    {
        if (!gameService.HasGuessedCorrectly)
        {
            Console.WriteLine(
                $"Game over! The secret number was {secretNumber}.");
        }
    }
}
