using System;

class Program
{
    static void Main(string[] args)
    {
      // CREATIVITY FEATURE:
      // This program includes a memorization progress tracker.
      // It displays the percentage of words hidden, the number
      // of words hidden, and the words remaining.
      // A visual progress bar updates after every round.
      // This helps users monitor their scripture memorization.

      Reference reference = new Reference("Proverbs", 3, 5, 6);

      string scriptureText =
        "Trust in the Lord with all thine heart and lean not unto thine own understanding. " +
        "In all thy ways acknowledge him and he shall direct thy paths.";

      Scripture scripture = new Scripture(reference, scriptureText);

      while (!scripture.IsCompletelyHidden())
      {
        Console.Clear();

        Console.WriteLine("================================");
        Console.WriteLine("       SCRIPTURE MEMORIZER");
        Console.WriteLine("================================");

        Console.WriteLine();
        Console.WriteLine(scripture.GetDisplayText());
        Console.WriteLine();

        // Calculate memorization progress.
        int hidden = scripture.GetHiddenWordCount();
        int total = scripture.GetTotalWordCount();
        int remaining = total - hidden;

        int percentage = total == 0
            ? 100
            : hidden * 100 / total;

        // Display progress information.
        Console.WriteLine("MEMORIZATION PROGRESS");
        Console.WriteLine("---------------------");
        Console.WriteLine($"Progress: {percentage}%");
        Console.WriteLine($"Words hidden: {hidden}");
        Console.WriteLine($"Words remaining: {remaining}");

        // Display visual progress bar.
        int completedBars = percentage / 10;

        string progressBar =
            new string('#', completedBars) +
            new string('-', 10 - completedBars);

        Console.WriteLine($"[{progressBar}]");

        Console.WriteLine();
        Console.WriteLine("Press ENTER to hide 3 words.");
        Console.WriteLine("Type 'quit' to exit.");

        string input = Console.ReadLine() ?? "";

        if (input.Trim().Equals(
            "quit",
            StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        if (string.IsNullOrWhiteSpace(input))
        {
            scripture.HideRandomWords(3);
        }
       }

        // Display the final scripture and progress.
        Console.Clear();

        Console.WriteLine("================================");
        Console.WriteLine("       SCRIPTURE MEMORIZER");
        Console.WriteLine("================================");

        Console.WriteLine();
        Console.WriteLine(scripture.GetDisplayText());
        Console.WriteLine();

        int finalHidden = scripture.GetHiddenWordCount();
        int finalTotal = scripture.GetTotalWordCount();

        int finalPercentage = finalTotal == 0
            ? 100
            : finalHidden * 100 / finalTotal;

        Console.WriteLine($"Final Progress: {finalPercentage}%");
        Console.WriteLine($"Words hidden: {finalHidden}");
        Console.WriteLine($"Words remaining: {finalTotal - finalHidden}");

        int finalBars = finalPercentage / 10;

        string finalProgressBar =
            new string('#', finalBars) +
            new string('-', 10 - finalBars);

        Console.WriteLine($"[{finalProgressBar}]");

        Console.WriteLine();

        if (scripture.IsCompletelyHidden())
        {
            Console.WriteLine("CONGRATULATIONS!");
            Console.WriteLine("You have hidden all the scripture words!");
        }
        else
        {
            Console.WriteLine("You have exited the memorization program.");
        }

        Console.WriteLine();
        Console.WriteLine("Keep practicing. You can do it!");
    }
} 
     