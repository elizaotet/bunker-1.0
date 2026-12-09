namespace Bunker;

public class Puzzle
{
    private const string AccessCode = "0714";
    private readonly ConsoleUI ui;
    private readonly GameState state;

    public Puzzle(ConsoleUI ui, GameState state)
    {
        this.ui = ui;
        this.state = state;
    }

    public bool Run()
    {
        int incorrectAttempts = 0;

        ui.WriteLine("The keypad accepts a four-digit code.");
        ui.WriteLine("Its display reads: \"MONTH FIRST, THEN DAY. NO SEPARATOR.\"");
        ui.WriteLine("Enter the code, or type REVIEW to reread the clues.");
        ui.WriteLine("After two incorrect codes, you may type HINT for optional help.");
        ui.WriteLine();

        while (!ui.InputClosed && !state.IsCodeSolved)
        {
            string? input = ui.ReadLine("Access code: ");
            if (input == null)
            {
                return false;
            }

            input = input.Trim();

            if (input.Equals("REVIEW", StringComparison.OrdinalIgnoreCase))
            {
                ShowClues();
                continue;
            }

            if (input.Equals("HINT", StringComparison.OrdinalIgnoreCase))
            {
                if (incorrectAttempts >= 2)
                {
                    ui.WriteLine("Hint: the service date is 14 July. Put the month before the day.");
                }
                else
                {
                    ui.WriteLine("The hint becomes available after two incorrect code attempts.");
                }

                continue;
            }

            if (!IsFourDigitNumber(input))
            {
                ui.WriteLine("Enter exactly four digits. This does not count as a code attempt.");
                continue;
            }

            if (input == AccessCode)
            {
                state.MarkCodeSolved();
                ui.WriteLine();
                ui.WriteLine("The keypad turns green. The emergency control interface unlocks.");
                return true;
            }

            incorrectAttempts++;
            ui.WriteLine("The display flashes ACCESS DENIED. You may try again.");

            if (incorrectAttempts == 2)
            {
                ui.WriteLine("The keypad emits a soft tone. Type HINT if you want optional help.");
            }
        }

        return state.IsCodeSolved;
    }

    private static bool IsFourDigitNumber(string input)
    {
        if (input.Length != 4)
        {
            return false;
        }

        foreach (char character in input)
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return true;
    }

    private void ShowClues()
    {
        ui.WriteLine();
        ui.WriteLine("Clues:");
        ui.WriteLine("- The ventilation label says to use the wall clock's service date.");
        ui.WriteLine("- Inside the clock is the date 14 JUL.");
        ui.WriteLine("- The keypad requests the month first, then the day.");
        ui.WriteLine();
    }
}
