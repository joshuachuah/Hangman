// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;


class Program
{
    static void Main(string[] args)
    {
        Hangman game = new Hangman();
        game.Play();
    }
}

public class Hangman
{

    public void Play()
    {

        List<string> chosenWordList = new List<string>()
        {
            "Apple",
            "Cardinals",
        };

        string chosenWord = chosenWordList[GenerateRandomNumber(chosenWordList.Count)];

        List<string> guessesList = new List<string>();

        Console.WriteLine("Secret word has been chosen!");

        int lives = 6;

        while (lives > 0)
        {
            Console.WriteLine("Guess a Letter:");
            string input = Console.ReadLine().ToLower();

            if (guessesList.Contains(input)) {
                Console.WriteLine("Already guessed " + input + "! Try another letter.");
                continue;
            }

            guessesList.Add(input);

            if (chosenWord.ToLower().Contains(input))
            {
                // correct guess
                Console.WriteLine("Correct Guess!");
            }
            else
            {

                lives--;
                Console.WriteLine("Wrong Guess! Lives left: " + lives);
            }

            bool guessedWord = true;
            foreach (char c in chosenWord)
            {
                if (c == ' ')
                {
                    // ignore spaces since those don't get guessed, just print and skip
                    continue;
                }
                if (guessesList.Contains(c.ToString().ToLower()))
                {
                    // correct guess
                    continue;
                }
                else
                {
                    // missing guess
                    guessedWord = false;
                    break;
                }
            }

            if (guessedWord)
            {
                Console.WriteLine("You Win!");
                Console.WriteLine("The word was: " + chosenWord);
                break;
            }

            string printString = "";
            foreach (char c in chosenWord)
            {
                if (c == ' ')
                {
                    // ignore spaces since those don't get guessed, just print and skip
                    printString += "";
                }
                if (guessesList.Contains(c.ToString().ToLower()))
                {
                    // correct guess
                    printString += c + "";
                }
                else
                {
                    printString += "_";
                }
            }

            Console.WriteLine(printString);

            string guessesString = "";
            foreach (string guess in guessesList)
            {
                guessesString += guess + " ";
            }
            Console.WriteLine("Guesses: " + guessesString);

            Console.WriteLine("Lives: " + lives);
            switch (lives)
            {
                case 6:
                    PrintGallows0();
                    break;
                case 5:
                    PrintGallows1();
                    break;
                case 4:
                    PrintGallows2();
                    break;
                case 3:
                    PrintGallows3();
                    break;
                case 2:
                    PrintGallows4();
                    break;
                case 1:
                    PrintGallows5();
                    break;
                case 0:
                    PrintGallows6();
                    Console.WriteLine("Game Over! The word was: " + chosenWord);
                    break;
            }
        }

        if (lives < 0)
        {
            Console.WriteLine("You lose!");
            Console.WriteLine("The word was: " + chosenWord);

        }

    }

    private int GenerateRandomNumber(int maxExclusive)
    {
        // generate a random number between 0 (inclusive) and maxExclusive (exclusive)
        return new System.Random().Next(maxExclusive);
    }

    // ascii art for hangman stages
    private void PrintGallows0()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

    private void PrintGallows1()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

    private void PrintGallows2()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine(" |   |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

    private void PrintGallows3()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine("/|   |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

    private void PrintGallows4()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine("/|\\ |");
        Console.WriteLine("     |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

    private void PrintGallows5()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine("/|\\ |");
        Console.WriteLine("/    |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }


    private void PrintGallows6()
    {
        Console.WriteLine(" +---+");
        Console.WriteLine(" |   |");
        Console.WriteLine(" O   |");
        Console.WriteLine("/|\\ |");
        Console.WriteLine("/ \\ |");
        Console.WriteLine("     |");
        Console.WriteLine("========");
    }

}