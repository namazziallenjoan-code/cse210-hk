using System;

public class Entry
{
  public string _date;
  public string _prompt;
  public string _response;

  public void Display()
  {
      Console.WriteLine($"Date: {_date}");
      Console.WriteLine($"Prompt: {_prompt}");
      Console.WriteLine($"Response: {_response}");
      Console.WriteLine();
  }

    // Extra feature: Count the words in this journal entry.
    public int GetWordCount()
    {
        if (string.IsNullOrWhiteSpace(_response))
        {
            return 0;
        }

        string[] words = _response.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        );

        return words.Length;
    }

}