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
    AnsiConsole.Clear();
    AnsiConsole.WriteLine();
    AnsiConsole.Write(
        new Rule(
                "[bold]Neues Deck erstellen[/]").LeftJustified()
        );
    
    AnsiConsole.WriteLine();
    
    var name = AnsiConsole.Ask<string>("Name des [green]neuen[/] Decks:");

    if (string.IsNullOrWhiteSpace(name))
    {
        AnsiConsole.MarkupLine("[red]Es ist ein Fehler aufgetreten. Programm wird geschlossen. [/]");
    }
    
    var informationenPanel = new Panel(
            "[lightskyblue1]1.[/] Quellsprache & Zielsprache wählen\n" +
            "[lightskyblue1]2.[/] Vokabel in Sprache 1 eingeben\n" +
            "[lightskyblue1]3.[/] Übersetzung in Sprache 2 eintragen"
        )
        .Header("Ablauf")
        .BorderStyle(Style.Parse("lightskyblue1"));

    AnsiConsole.Write(informationenPanel);
    
    var language1 = AnsiConsole.Ask<string>("[green]Quellsprache[/] (Sprache 1) eingeben: ");
    if (string.IsNullOrWhiteSpace(language1))
    {
        errorMessage();
    }
    
    var language2 = AnsiConsole.Ask<string>("[green]Zielsprache[/] (Sprache 2) eingeben: ");
    if (string.IsNullOrWhiteSpace(language2))
    {
        errorMessage();
    }

}

void errorMessage()
{
    AnsiConsole.MarkupLine("[red]Es ist ein Fehler aufgetreten. Programm wird geschlossen. [/]");
    return;
}
  