using System.Text.Json;
using Spectre.Console;

namespace ShellyCards;

public static class DeckChoice
{
    public const string CloseProgram = "Programm schließen";
    public static void Run()
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                "[bold]Deck auswählen[/]").LeftJustified()
        );
        
        string jsonPath = "decks.json";
        DeckList deckList = new();
        
        if (File.Exists(jsonPath))
        {
            string json = File.ReadAllText(jsonPath);

            if (!string.IsNullOrWhiteSpace(json))
            {
                deckList = JsonSerializer.Deserialize<DeckList>(json) ?? new();
            }

            if (deckList.Decks.Count == 0)
            {
                NoDecksFound();
            }
            
            var deckChoice = AnsiConsole.Prompt(
                new SelectionPrompt<Deck>()
                    .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                    .UseConverter(d => Markup.Escape(d.Name))
                    .AddChoices(deckList.Decks)
            );
            
            DeckLearning.Run(deckChoice);
            
        }
    }

    private static void NoDecksFound()
    {
        var noDecksPanel = new Panel(
                "[red]Keine Decks gefunden.[/]"
            )
            .Padding(1, 0)
            .BorderStyle(Style.Parse("red"));
                
                
        AnsiConsole.Write(noDecksPanel);
        AnsiConsole.WriteLine();
        var noDecksFoundChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .AddChoices(
                    DeckCreation.GoBackToMenu,
                    Menu.NewDeck,
                    CloseProgram
                )
        );

        if (noDecksFoundChoice == DeckCreation.GoBackToMenu)
        {
            Menu.CallMenu();
        } else if (noDecksFoundChoice == Menu.NewDeck)
        {
            DeckCreation.Run();
        } else if (noDecksFoundChoice == CloseProgram)
        {
            return;
        }
    }
}