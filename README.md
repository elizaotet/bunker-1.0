# BUNKER: Subject 07

A short, text-based psychological mystery about a person trapped in a bunker, receiving instructions they cannot fully trust. Explore the room, follow or question conflicting messages, solve an access-code puzzle, and decide how to face the truth.

The story is original and uses a branch-and-merge structure: three major decisions create eight possible decision histories, which converge into two endings.

## Features

- Four connected scenes: Awakening, The Signal, The Protocol, and The Threshold.
- Five objects to investigate in the opening room.
- A four-digit environmental puzzle with unlimited attempts and an optional hint.
- Three major decisions that affect discoveries and endings.
- Two endings: Awakening and Restart.
- Input validation, replay, and a status screen.
- No external libraries or game frameworks.

## Technology

- C#
- .NET 10 SDK
- .NET console application

## Requirements

Install the .NET 10 SDK. The VS Code C# extension is an editor tool and does not install the .NET SDK for you. Check the installed SDK with:

```text
dotnet --version
```

## Build and run

Open a terminal in this directory and run:

```text
dotnet restore
dotnet build
dotnet run
```

## Controls

- Enter the number for a menu choice.
- At the access keypad, enter four digits.
- Type `REVIEW` at the keypad to reread the clues.
- After two incorrect code attempts, type `HINT` for optional help.
- Use the status menu in the first room to review items and discoveries.

Invalid menu entries and keypad input are explained and can be retried.

## Project structure

```text
Bunker/
├── Bunker.csproj
├── Program.cs
├── Game.cs
├── GameState.cs
├── SceneManager.cs
├── ConsoleUI.cs
├── Puzzle.cs
├── README.md
└── .gitignore
```

`GameState` stores the run's decisions, inventory, discoveries, and puzzle progress. `SceneManager` advances the story and updates that state. `ConsoleUI` handles terminal output and validated menu input, while `Puzzle` checks the access code. `Game` starts new runs and handles replay.

The state and story flow are kept separate from most terminal rendering so they can be adapted later. A Godot version could replace `ConsoleUI` with game interfaces while reusing the narrative state and decision rules.

## Future development

- Add unit tests around puzzle and decision outcomes.
- Adapt the narrative and state model to a Godot interface.
- Add accessibility options such as adjustable text pacing and a transcript.
