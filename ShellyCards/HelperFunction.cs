using System.Text.Json;

namespace ShellyCards;
using Spectre.Console;

public static class HelperFunction
{
    public static void ErrorMessage()
    {
        AnsiConsole.MarkupLine("[red]Es ist ein Fehler aufgetreten. Programm wird geschlossen. [/]");
    }

    public static DeckList GetDecklistByJson(string jsonPath)
    {
        DeckList deckList = new();

        string json = File.ReadAllText(jsonPath);

        if (!string.IsNullOrWhiteSpace(json))
        {
            deckList = JsonSerializer.Deserialize<DeckList>(json) ?? new();
        }

        if (deckList.Decks.Count == 0)
        {
            DeckChoice.NoDecksFound();
        }        
        
        return deckList;
    }

    public static void saveJson(DeckList deckList, string jsonPath)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string updatedJson = JsonSerializer.Serialize(deckList, options);
        File.WriteAllText(jsonPath, updatedJson);
    }

    public static void GoBackToMenuLoading()
    {
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .Start(DeckCreation.GoBackToMenu + "...", ctx =>
            {
                var i = 3;
                while (i > 0)
                {
                    ctx.Status(DeckCreation.GoBackToMenu + "in ... " + $"[lightskyblue1]{i}[/]");
                    Thread.Sleep(1000);
                    i--;
                }
            });
        
        Menu.CallMenu();
    }
}