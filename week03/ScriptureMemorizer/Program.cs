// To go beyond the core requirements, I added a small library of scriptures.
// Instead of always showing the same verse, the program picks one of five
// scriptures at random each time it runs (John 3:16, Proverbs 3:5-6,
// Philippians 4:13, Joshua 1:9, and Psalm 46:1), so the user can practice
// different passages. The library is in its own class, ScriptureLibrary.
// I also did the stretch challenge: words are only picked from the ones
// that are not already hidden, so every round hides new words.

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the ScriptureMemorizer Project.");


        ScriptureLibrary library = new ScriptureLibrary();
        Scripture scripture = library.GetRandomScripture();

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Press enter to continue or type 'quit' to finish: ");
            string input = Console.ReadLine();

            if (input == "quit")
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}
