namespace Bunker;

public class GameState
{
    public int Evidence { get; private set; }
    public int Compliance { get; private set; }
    public bool HasFlashlight { get; private set; }
    public HashSet<string> InvestigatedObjects { get; }
    public bool IsCodeSolved { get; private set; }
    public Decision1Choice Decision1 { get; private set; }
    public Decision2Choice Decision2 { get; private set; }
    public Decision3Choice Decision3 { get; private set; }
    public string CurrentScene { get; set; }

    public GameState()
    {
        Evidence = 0;
        Compliance = 0;
        HasFlashlight = false;
        InvestigatedObjects = new HashSet<string>();
        IsCodeSolved = false;
        Decision1 = Decision1Choice.NotChosen;
        Decision2 = Decision2Choice.NotChosen;
        Decision3 = Decision3Choice.NotChosen;
        CurrentScene = "AWAKENING";
    }

    public bool MarkObjectInvestigated(string objectName)
    {
        return InvestigatedObjects.Add(objectName);
    }

    public void CollectFlashlight()
    {
        HasFlashlight = true;
    }

    public void RecordDecision1(Decision1Choice choice)
    {
        Decision1 = choice;

        if (choice == Decision1Choice.FollowRadio)
        {
            Compliance++;
        }
        else if (choice == Decision1Choice.InvestigateSignal)
        {
            Evidence++;
        }
    }

    public void RecordDecision2(Decision2Choice choice)
    {
        Decision2 = choice;

        if (choice == Decision2Choice.OpenDoor)
        {
            Compliance++;
        }
        else if (choice == Decision2Choice.DisableEmergencySystem)
        {
            Evidence++;
        }
    }

    public void RecordDecision3(Decision3Choice choice)
    {
        Decision3 = choice;
    }

    public void MarkCodeSolved()
    {
        IsCodeSolved = true;
    }
}

public enum Decision1Choice
{
    NotChosen,
    FollowRadio,
    InvestigateSignal
}

public enum Decision2Choice
{
    NotChosen,
    OpenDoor,
    DisableEmergencySystem
}

public enum Decision3Choice
{
    NotChosen,
    ContinueEvacuation,
    InterruptConnection
}
