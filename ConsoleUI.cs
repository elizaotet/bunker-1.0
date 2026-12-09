namespace Bunker;

public class ConsoleUI
{
    public bool InputClosed { get; private set; }

    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }

    public void WriteLine()
    {
        Console.WriteLine();
    }

    public void Write(string message)
    {
        Console.Write(message);
    }

    public void ShowTitle()
    {
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("       BUNKER: SUBJECT 07");
        Console.WriteLine("================================");
        Console.WriteLine();
    }

    public int ReadMenuChoice(string heading, params string[] options)
    {
        Console.WriteLine(heading);

        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }

        while (!InputClosed)
        {
            Console.Write("Choose a number: ");
            string? input = ReadLine();

            if (input == null)
            {
                return -1;
            }

            if (int.TryParse(input, out int choice) &&
                choice >= 1 &&
                choice <= options.Length)
            {
                return choice;
            }

            Console.WriteLine($"Please enter a number from 1 to {options.Length}.");
        }

        return -1;
    }

    public string? ReadLine(string prompt)
    {
        Console.Write(prompt);
        return ReadLine();
    }

    public void ShowStatus(GameState state)
    {
        Console.WriteLine();
        Console.WriteLine("--- STATUS ---");
        Console.WriteLine($"Flashlight: {(state.HasFlashlight ? "Carried" : "Not collected")}");
        Console.WriteLine($"Code: {(state.IsCodeSolved ? "Solved" : "Unsolved")}");

        if (state.InvestigatedObjects.Count == 0)
        {
            Console.WriteLine("Investigated: nothing yet");
        }
        else
        {
            Console.WriteLine("Investigated: " + string.Join(", ", state.InvestigatedObjects));
        }

        Console.WriteLine();
    }

    public void Pause()
    {
        if (InputClosed)
        {
            return;
        }

        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        ReadLine();
        Console.WriteLine();
    }

    public void ShowEnding(string ending)
    {
        Console.WriteLine();
        Console.WriteLine(ending);
        Console.WriteLine();
    }

    private string? ReadLine()
    {
        string? input = Console.ReadLine();
        if (input == null)
        {
            InputClosed = true;
        }

        return input;
    }
}
