using ShellyCards;
using Spectre.Console;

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
            "Neues Deck erstellen",
            "Deck auswählen",
            "Deck bearbeiten",
            "Deck löschen"
            )
    );

if (menuChoice == "Neues Deck erstellen")
{
    DeckCreation.DeckCreationLogic();
}