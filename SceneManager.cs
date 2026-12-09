namespace Bunker;

public class SceneManager
{
    private readonly GameState state;
    private readonly ConsoleUI ui;

    public SceneManager(GameState state, ConsoleUI ui)
    {
        this.state = state;
        this.ui = ui;
    }

    public void Play()
    {
        RunAwakening();
        if (ui.InputClosed)
        {
            return;
        }

        RunSignal();
        if (ui.InputClosed)
        {
            return;
        }

        RunProtocol();
        if (ui.InputClosed)
        {
            return;
        }

        RunThreshold();
    }

    private void RunAwakening()
    {
        state.CurrentScene = "AWAKENING";
        ShowSceneHeading("SCENE 1 — AWAKENING");

        ui.WriteLine("Cold concrete presses against your cheek. When you open your eyes, a fluorescent tube flickers above a room with no windows.");
        ui.WriteLine();
        ui.WriteLine("Your head aches. You remember neither arriving nor the journey that brought you here. The air smells faintly of dust and something sharply metallic.");
        ui.WriteLine();
        ui.WriteLine("A heavy door occupies one wall. An old desk stands beneath a radio. Across the room, a ventilation grille sits just above the floor. A clock ticks over the door, though its second hand seems to hesitate between each click.");
        ui.WriteLine();
        ui.WriteLine("The room is small enough to understand at a glance and unfamiliar enough to distrust. You try to summon a name, a face, any detail from before the concrete. Nothing comes.");
        ui.WriteLine();
        ui.WriteLine("A seam in the floor is filled with pale dust. Your palms bear gray marks, but there is no pain beyond the dull pressure behind your eyes.");
        ui.WriteLine();
        ui.WriteLine("The light flickers again. For a fraction of a second, the room seems to hold its breath.");
        ui.Pause();

        while (!ui.InputClosed && state.InvestigatedObjects.Count < 2)
        {
            int choice = ui.ReadMenuChoice(
                "What do you investigate?",
                "Metal door",
                "Desk",
                "Radio",
                "Ventilation opening",
                "Wall clock",
                "Check status");

            if (choice == 1)
            {
                InspectDoor();
            }
            else if (choice == 2)
            {
                InspectDesk();
            }
            else if (choice == 3)
            {
                InspectRadio();
            }
            else if (choice == 4)
            {
                InspectVent();
            }
            else if (choice == 5)
            {
                InspectClock();
            }
            else if (choice == 6)
            {
                ui.ShowStatus(state);
            }

            if (!ui.InputClosed && state.InvestigatedObjects.Count >= 2)
            {
                ui.WriteLine();
                ui.WriteLine("A burst of static cuts through the room. The radio switches on by itself.");
                ui.WriteLine("\"Remain inside. The external environment is not safe.\"");
                ui.WriteLine("The transmission ends before you can answer.");
                ui.Pause();
            }
        }
    }

    private void InspectDoor()
    {
        bool firstVisit = state.MarkObjectInvestigated("metal door");
        ui.WriteLine();

        if (firstVisit)
        {
            ui.WriteLine("The heavy metal door has an electronic keypad and a small status display.");
            ui.WriteLine("The display reads: \"ACCESS DENIED — EMERGENCY PROTOCOL REQUIRED\"");
            ui.WriteLine("An emergency override sits behind a sealed panel. It will not open by hand.");
            ui.WriteLine("The keypad's instructions are incomplete: \"FOUR DIGITS. MONTH FIRST, THEN DAY.\"");
        }
        else
        {
            ui.WriteLine("The door remains locked. The display has not changed.");
        }
    }

    private void InspectDesk()
    {
        bool firstVisit = state.MarkObjectInvestigated("desk");
        ui.WriteLine();

        if (firstVisit)
        {
            ui.WriteLine("The desk drawer sticks, then slides open. Inside are a flashlight and a folded note.");
            ui.WriteLine("The note reads: \"Never trust the first instruction.\"");

            if (!state.HasFlashlight)
            {
                state.CollectFlashlight();
                ui.WriteLine("You take the flashlight. It is added to your inventory.");
            }
        }
        else
        {
            ui.WriteLine("The drawer is open. The note remains where you left it; the flashlight is already in your possession.");
        }
    }

    private void InspectRadio()
    {
        bool firstVisit = state.MarkObjectInvestigated("radio");
        ui.WriteLine();

        if (firstVisit)
        {
            ui.WriteLine("The radio gives you only a low wash of static. Beneath it, there may be a voice, but it never resolves into words.");
        }
        else
        {
            ui.WriteLine("The radio hisses softly. No complete message comes through.");
        }
    }

    private void InspectVent()
    {
        bool firstVisit = state.MarkObjectInvestigated("ventilation opening");
        ui.WriteLine();

        if (firstVisit)
        {
            ui.WriteLine("The grille is secured with old screws. Scratched into its edge is a maintenance label:");
            ui.WriteLine("\"ACCESS SEQUENCE SOURCE: WALL CLOCK SERVICE DATE.\"");
            ui.WriteLine("The metal around the screws looks newer than the surrounding concrete.");
        }
        else
        {
            ui.WriteLine("The maintenance label is still there. Its lettering looks too clean for the dusty grille.");
        }
    }

    private void InspectClock()
    {
        bool firstVisit = state.MarkObjectInvestigated("wall clock");
        ui.WriteLine();

        if (firstVisit)
        {
            ui.WriteLine("The second hand moves forward, stops, then slips backward by one mark.");
            ui.WriteLine("Through the glass, a service sticker reads: \"14 JUL\". There is no year.");
        }
        else
        {
            ui.WriteLine("The second hand clicks twice, then pauses. The service sticker still reads \"14 JUL\".");
        }
    }

    private void RunSignal()
    {
        state.CurrentScene = "THE SIGNAL";
        ShowSceneHeading("SCENE 2 — THE SIGNAL");

        ui.WriteLine("The radio crackles into a clear, measured voice.");
        ui.WriteLine("\"Emergency protocol is available. Activate it and remain in place. Rescue personnel will reach you.\"");
        ui.WriteLine();
        ui.WriteLine("A thin burst of interference interrupts the voice. Another transmission pushes through, quieter and hurried:");
        ui.WriteLine("\"Do not let it record the response. Check the system before you obey.\"");
        ui.WriteLine();
        ui.WriteLine("The calm voice returns as if nothing happened. The radio's indicator light is steady now.");
        ui.Pause();

        int choice = ui.ReadMenuChoice(
            "DECISION 1 — TRUST OR INVESTIGATE",
            "Follow the radio instructions and activate the emergency protocol",
            "Investigate the suspicious message");

        if (ui.InputClosed)
        {
            return;
        }

        if (choice == 1)
        {
            state.RecordDecision1(Decision1Choice.FollowRadio);
            ui.WriteLine();
            ui.WriteLine("You activate the protocol. A green light answers, and the radio thanks you by number rather than name.");
            ui.WriteLine("\"Response received. Please remain calm.\"");
            ui.WriteLine("For a moment, the fluorescent light stops flickering. Then it blinks three times, exactly one second apart.");
        }
        else if (choice == 2)
        {
            state.RecordDecision1(Decision1Choice.InvestigateSignal);
            ui.WriteLine();
            ui.WriteLine("You tune past the main channel and find a fragment buried in the static:");
            ui.WriteLine("\"...evaluation channel active. Response capture begins after protocol confirmation...\"");
            ui.WriteLine("The message cuts out before it can explain who is evaluating whom.");
        }

        ui.Pause();
    }

    private void RunProtocol()
    {
        state.CurrentScene = "THE PROTOCOL";
        ShowSceneHeading("SCENE 3 — THE PROTOCOL");

        ui.WriteLine("An alarm begins, then repeats the same three notes with exactly the same pause between them.");
        ui.WriteLine("A computerized announcement says: \"Oxygen supply decreasing. Emergency access required.\"");
        ui.WriteLine();
        ui.WriteLine("The emergency override panel unlocks with a click. A keypad waits beneath a layer of dust.");
        ui.WriteLine("The maintenance label, clock, and keypad each hold part of the code. You can inspect them now before attempting to open the interface.");
        ui.WriteLine();
        ui.Pause();

        if (!InvestigateProtocolClues() || ui.InputClosed)
        {
            return;
        }

        Puzzle puzzle = new Puzzle(ui, state);
        if (!puzzle.Run() || ui.InputClosed)
        {
            return;
        }

        ui.WriteLine();
        ui.WriteLine("The control interface displays two lines:");
        ui.WriteLine("\"SUBJECT 07\"");
        ui.WriteLine("\"COGNITIVE RESPONSE: RECORDED\"");
        ui.WriteLine("A second panel offers an evacuation route and a system shutdown.");
        ui.Pause();

        int choice = ui.ReadMenuChoice(
            "DECISION 2 — ESCAPE OR DISABLE",
            "Open the metal door and proceed with evacuation",
            "Disable the emergency system");

        if (ui.InputClosed)
        {
            return;
        }

        if (choice == 1)
        {
            state.RecordDecision2(Decision2Choice.OpenDoor);
            ui.WriteLine();
            ui.WriteLine("The metal door opens. Beyond it, a dark corridor stretches away.");
            ui.WriteLine("The corridor feels familiar in the way a sentence can feel familiar before you know where you heard it.");
        }
        else if (choice == 2)
        {
            state.RecordDecision2(Decision2Choice.DisableEmergencySystem);
            ui.WriteLine();
            ui.WriteLine("You disable the emergency system. A hidden diagnostic display wakes:");
            ui.WriteLine("\"COGNITIVE RESPONSE MONITORING — SUBJECT 07 — SESSION ACTIVE\"");
            ui.WriteLine("The alarm stops, but the lights begin to flicker in a pattern you almost recognize.");
        }

        ui.WriteLine();
        ui.WriteLine("The control panel goes dark. A low mechanical vibration travels through the floor, and the room seems to shift around you.");
        ui.Pause();
    }

    private bool InvestigateProtocolClues()
    {
        while (!ui.InputClosed)
        {
            int choice = ui.ReadMenuChoice(
                "Inspect the three clues before entering the code.",
                "Read the ventilation maintenance label",
                "Read the wall clock service date",
                "Read the door keypad instructions",
                "Use the keypad");

            if (choice == 1)
            {
                InspectVent();
            }
            else if (choice == 2)
            {
                InspectClock();
            }
            else if (choice == 3)
            {
                InspectDoor();
            }
            else if (choice == 4)
            {
                bool hasVentClue = state.InvestigatedObjects.Contains("ventilation opening");
                bool hasClockClue = state.InvestigatedObjects.Contains("wall clock");
                bool hasDoorClue = state.InvestigatedObjects.Contains("metal door");

                if (hasVentClue && hasClockClue && hasDoorClue)
                {
                    return true;
                }

                ui.WriteLine("You need to inspect the ventilation label, the clock, and the keypad instructions before the code can be worked out.");
            }
        }

        return false;
    }

    private void RunThreshold()
    {
        state.CurrentScene = "THE THRESHOLD";
        ShowSceneHeading("SCENE 4 — THE THRESHOLD");

        ui.WriteLine("The light flickers in a pattern that seems to repeat before it has finished. A ventilation fan turns, stops, then makes the same sound again.");
        ui.WriteLine("The wall clock's hands point in two directions at once. For an instant, the concrete seems to peel away and reconstruct itself.");
        ui.WriteLine();

        if (state.Decision1 == Decision1Choice.InvestigateSignal ||
            state.Decision2 == Decision2Choice.DisableEmergencySystem)
        {
            ui.WriteLine("The hidden channel returns, clearer now. The phrase \"response recorded\" is buried beneath the overlapping voices.");
        }
        else
        {
            ui.WriteLine("The radio repeats its promise of rescue, but each repetition arrives a fraction of a second sooner.");
        }

        if (state.HasFlashlight)
        {
            ui.WriteLine("Your flashlight is in your hand. Its beam falls across the floor, though the shadow it casts points toward the ceiling.");
        }

        ui.WriteLine();
        ui.WriteLine("A voice unlike the radio's comes from somewhere near the door:");
        ui.WriteLine("\"Everything you see is part of something else.\"");
        ui.WriteLine("The voice sounds tired. It may be speaking to you. It may be speaking from inside you.");
        ui.Pause();

        int choice = ui.ReadMenuChoice(
            "DECISION 3 — THE FINAL CHOICE",
            "Continue the evacuation procedure",
            "Interrupt the connection");

        if (ui.InputClosed)
        {
            return;
        }

        if (choice == 1)
        {
            state.RecordDecision3(Decision3Choice.ContinueEvacuation);
            EndWithRestart();
            return;
        }

        state.RecordDecision3(Decision3Choice.InterruptConnection);

        if (state.Evidence >= 1)
        {
            EndWithAwakening();
        }
        else
        {
            ui.WriteLine();
            ui.WriteLine("You search for a point where the connection can be broken, but every control returns to the evacuation display.");
            ui.WriteLine("You have no reliable trace to follow. The interruption fails, and the system draws the corridor back into focus.");
            EndWithRestart();
        }
    }

    private void EndWithAwakening()
    {
        ui.WriteLine();
        ui.WriteLine("The bunker folds inward without sound. The radio's voice stretches into a single, distant note.");
        ui.WriteLine("You lose consciousness.");
        ui.WriteLine();
        ui.WriteLine("You wake in a sterile hospital room. Medical equipment surrounds the bed. Two people speak nearby.");
        ui.WriteLine();
        ui.WriteLine("\"Subject 07 is conscious. Do we tell them why they're here?\"");
        ui.WriteLine("\"No. Not yet.\"");
        ui.ShowEnding("ENDING A — AWAKENING");
    }

    private void EndWithRestart()
    {
        ui.WriteLine();
        ui.WriteLine("The corridor ends at a heavy door. It opens onto the same concrete room where you woke.");
        ui.WriteLine("The protagonist wakes on the cold concrete floor once again.");
        ui.WriteLine();
        ui.WriteLine("The radio activates.");
        ui.WriteLine("\"Response recorded. Beginning next evaluation.\"");
        ui.WriteLine("The screen fades to black.");
        ui.ShowEnding("ENDING B — RESTART");
    }

    private void ShowSceneHeading(string heading)
    {
        ui.WriteLine();
        ui.WriteLine("================================");
        ui.WriteLine(heading);
        ui.WriteLine("================================");
        ui.WriteLine();
    }
}
