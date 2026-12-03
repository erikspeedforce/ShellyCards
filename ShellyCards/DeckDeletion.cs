using System.Text.Json;
using Spectre.Console;

namespace ShellyCards;

public class DeckDeletion
{
    public static void Run()
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        
        var warningPanel = new Panel(
                "[red]Gelöschte Decks können[/]\n" +
                "[red]nicht wiederhergestellt werden [/]" 
            )
            .Header("! Warnung !")
            .BorderStyle(Style.Parse("red"));

        AnsiConsole.Write(warningPanel);

        var response = AnsiConsole.Confirm("Weitermachen?");

        if (!response)
        {
            Menu.CallMenu();
            return;
        }
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                "[bold]Deck löschen[/]").LeftJustified()
        );
        
        string jsonPath = HelperFunction.JsonPath;
        if (File.Exists(jsonPath))
        {
            DeckList deckList;
            deckList = HelperFunction.GetDecklistByJson(jsonPath);
            
            var deckChoice = AnsiConsole.Prompt(
                new SelectionPrompt<Deck>()
                    .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                    .UseConverter(d => Markup.Escape(d.Name))
                    .AddChoices(deckList.Decks)
            );
            
            DeleteDeck(deckChoice, deckList, jsonPath);
        }
    }

    public static void DeleteDeck(Deck deck, DeckList deckList, string jsonPath)
    {
        var confirmDelete = AnsiConsole.Confirm($"Bist du dir sicher das du [lightskyblue1]'{deck.Name}'[/] löschen willst?");

        if (!confirmDelete)
        {
            Menu.CallMenu();
            return;
        }
            
        AnsiConsole.Clear();
            
        AnsiConsole.MarkupLine($"Das Deck [lightskyblue1]'{deck.Name}'[/] wurde erfolgreicht [red]gelöscht.[/]");
        
        deckList.Decks.Remove(deck);
            
        HelperFunction.saveJson(deckList, jsonPath);
        
        HelperFunction.GoBackToMenuLoading();
    }
}