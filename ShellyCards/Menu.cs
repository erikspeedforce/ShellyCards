using System.Runtime.CompilerServices;
using Spectre.Console;

namespace ShellyCards;

public static class Menu
{
    public const string NewDeck = "Neues Deck erstellen";
    public const string ChooseDeck = "Deck auswählen";
    public const string EditDeck = "Deck bearbeiten";
    public const string DeleteDeck = "Deck löschen";
    public static void CallMenu()
    {
        var font = FigletFont.Load("smslant.flf");

        AnsiConsole.Clear();
        AnsiConsole.Write(
            new FigletText(font, "ShellyCards")
                .Color(Color.LightSkyBlue1)
        );

        var menuChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .AddChoices(
                    NewDeck,
                    ChooseDeck,
                    EditDeck,
                    DeleteDeck
                )
        );

        if (menuChoice == NewDeck)
        {
            DeckCreation.Run();
        }

        if (menuChoice == ChooseDeck)
        {
            DeckChoice.Run();
        }
    }
}