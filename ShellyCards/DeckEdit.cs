using Spectre.Console;

namespace ShellyCards;

public class DeckEdit
{
    public const string RenameDeck = "Deck umbenennen";
    public const string RenameSourceLanguage = "Quellsprache umbenennen";
    public const string RenameTargetLanguage = "Zielsprache umbenennen";
    public const string RenameVocs = "Vokabeln umbenennen";
    public static void Run()
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                "[bold]Deck bearbeiten[/]").LeftJustified()
        );
        
        string jsonPath = "decks.json";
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
            
            EditDeck(deckChoice, deckList, jsonPath);
        }
    }

    private static void EditDeck(Deck deck, DeckList deckList, string jsonPath)
    {
        var editChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .AddChoices(
                    RenameDeck,
                    RenameSourceLanguage,
                    RenameTargetLanguage,
                    RenameVocs
                )
        );

        switch (editChoice)
        {
            case RenameDeck:
                DeckRename(deck, deckList, jsonPath);
                break;
            case RenameSourceLanguage:
                SourceLanguageRename(deck, deckList, jsonPath);
                break;
        }
    }

    private static void DeckRename(Deck deck, DeckList deckList, string jsonPath)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameDeck}[/]").LeftJustified()
        );

        var newName = AnsiConsole.Ask<string>("Neuen [green]Namen[/] für Deck eingeben: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            HelperFunction.ErrorMessage();
            return;
        }
        
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameDeck}[/]").LeftJustified()
        );
        
        var oldName = deck.Name;
        deck.Name = newName;
        HelperFunction.saveJson(deckList, jsonPath);
        
        AnsiConsole.MarkupLine("Das Deck wurde erfolgreich [green]umbenannt.[/]");
        AnsiConsole.MarkupLine($"[bold][gray]{oldName}[/]  [green]->[/]  {newName}[/]");
        
        HelperFunction.GoBackToMenuLoading();
    }

    private static void SourceLanguageRename(Deck deck, DeckList deckList, string jsonPath)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameSourceLanguage}[/]").LeftJustified()
        );
        
        AnsiConsole.MarkupLine($"Aktuelle Quellsprache: [lightskyblue1]{deck.SourceLangauge}[/]");
        var newSourceLanguage = AnsiConsole.Ask<string>("Neue [green]Quellsprache[/] für Deck eingeben: ");

        if (string.IsNullOrWhiteSpace(newSourceLanguage))
        {
            HelperFunction.ErrorMessage();
            return;
        }
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameSourceLanguage}[/]").LeftJustified()
        );

        var oldSourceLanguage = deck.SourceLangauge;
        deck.SourceLangauge = newSourceLanguage;
        HelperFunction.saveJson(deckList, jsonPath);
        
        AnsiConsole.MarkupLine("Die Quellsprache wurde erfolgreich [green]umbenannt.[/]");
        AnsiConsole.MarkupLine($"[bold][gray]{oldSourceLanguage}[/]  [green]->[/]  {newSourceLanguage}[/]");

        HelperFunction.GoBackToMenuLoading();
    }
}