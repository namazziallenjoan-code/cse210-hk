using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random;

    // Constructor
    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();
        _random = new Random();

        string[] wordArray = text.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in wordArray)
        {
            _words.Add(new Word(word));
        }
    }

    // Display the complete scripture
    public string GetDisplayText()
    {
        string display = _reference.GetDisplayText() + " ";

        foreach (Word word in _words)
        {
            display += word.GetDisplayText() + " ";
        }

        return display.Trim();
    }

    // Hide a few random words
    public void HideRandomWords(int numberToHide)
    {
        List<int> visibleIndexes = new List<int>();

        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                visibleIndexes.Add(i);
            }
        }

        int wordsToHide = Math.Min(numberToHide, visibleIndexes.Count);

        for (int i = 0; i < wordsToHide; i++)
        {
            int randomPosition = _random.Next(visibleIndexes.Count);
            int wordIndex = visibleIndexes[randomPosition];

            _words[wordIndex].Hide();
            visibleIndexes.RemoveAt(randomPosition);
        }
    }

    // Check whether all words are hidden
    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }

    // EXTRA FEATURE: Count hidden words
    public int GetHiddenWordCount()
    {
        int hiddenCount = 0;

        foreach (Word word in _words)
        {
            if (word.IsHidden())
            {
                hiddenCount++;
            }
        }

        return hiddenCount;
    }

    // EXTRA FEATURE: Count total words
    public int GetTotalWordCount()
    {
        return _words.Count;
    }
}