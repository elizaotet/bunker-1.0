namespace Bunker;

public class Game
{
    private readonly ConsoleUI ui;
    private bool exitRequested;

    public Game()
    {
        ui = new ConsoleUI();
    }

    public void Run()
    {
        bool returnToTitle = true;

        while (returnToTitle && !ui.InputClosed && !exitRequested)
        {
            ui.ShowTitle();
            int choice = ui.ReadMenuChoice(
                "Main Menu",
                "Start Game",
                "How to Play",
                "Exit");

            if (choice == 1)
            {
                PlaySession();
            }
            else if (choice == 2)
            {
                ShowInstructions();
            }
            else
            {
                returnToTitle = false;
            }
        }

        ui.WriteLine("The terminal falls silent.");
    }

    private void PlaySession()
    {
        bool playAgain = true;

        while (playAgain && !ui.InputClosed)
        {
            GameState state = new GameState();
            SceneManager scenes = new SceneManager(state, ui);
            scenes.Play();

            if (ui.InputClosed)
            {
                return;
            }

            int choice = ui.ReadMenuChoice(
                "What would you like to do?",
                "Play Again",
                "Return to Main Menu",
                "Exit");

            playAgain = choice == 1;

            if (choice == 3)
            {
                exitRequested = true;
            }
        }
    }

    private void ShowInstructions()
    {
        ui.WriteLine();
        ui.WriteLine("HOW TO PLAY");
        ui.WriteLine("Choose a numbered option and read each scene carefully.");
        ui.WriteLine("Explore at least two objects to advance from the first room.");
        ui.WriteLine("The keypad accepts four digits. Type REVIEW to revisit its clues.");
        ui.WriteLine("After two incorrect codes, type HINT if you want help.");
        ui.WriteLine("Your choices affect what you learn and which ending you reach.");
        ui.WriteLine("The status screen shows discoveries, but not your hidden evidence score.");
        ui.Pause();
    }
}
