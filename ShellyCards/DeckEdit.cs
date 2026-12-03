using Spectre.Console;

namespace ShellyCards;

public class DeckEdit
{
    public const string RenameDeck = "Deck umbenennen";
    public const string RenameSourceLanguage = "Quellsprache umbenennen";
    public const string RenameTargetLanguage = "Zielsprache umbenennen";
    public const string RenameVocs = "Vokabeln umbenennen";
    public const string DeleteVocs = "Vokabeln löschen";
    public static void Run()
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                "[bold]Deck bearbeiten[/]").LeftJustified()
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
                    RenameVocs,
                    DeleteVocs,
                    DeckCreation.GoBackToMenu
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
            case RenameTargetLanguage:
                TargetLanguageRename(deck, deckList, jsonPath);
                break;
            case RenameVocs:
                VocsRename(deck, deckList, jsonPath);
                break;
            case DeleteVocs:
                VocsDeletion(deck, deckList, jsonPath);
                break;
            case DeckCreation.GoBackToMenu:
                Menu.CallMenu();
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
    
    private static void TargetLanguageRename(Deck deck, DeckList deckList, string jsonPath)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameTargetLanguage}[/]").LeftJustified()
        );
        
        AnsiConsole.MarkupLine($"Aktuelle Zielsprache: [lightskyblue1]{deck.TargetLangauge}[/]");
        var newTargetLanguage = AnsiConsole.Ask<string>("Neue [green]Zielsprache[/] für Deck eingeben: ");

        if (string.IsNullOrWhiteSpace(newTargetLanguage))
        {
            HelperFunction.ErrorMessage();
            return;
        }
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameTargetLanguage}[/]").LeftJustified()
        );

        var oldTargetLanguage = deck.TargetLangauge;
        deck.TargetLangauge = newTargetLanguage;
        HelperFunction.saveJson(deckList, jsonPath);
        
        AnsiConsole.MarkupLine("Die Quellsprache wurde erfolgreich [green]umbenannt.[/]");
        AnsiConsole.MarkupLine($"[bold][gray]{oldTargetLanguage}[/]  [green]->[/]  {newTargetLanguage}[/]");

        HelperFunction.GoBackToMenuLoading();
    }

    private static void VocsRename(Deck deck, DeckList deckList, string jsonPath)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameVocs}[/]").LeftJustified()
        );

        var vocChoice = AnsiConsole.Prompt(
            new SelectionPrompt<VocabularyCard>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .UseConverter(v => $"{v.SourceLanguageVoc} || {v.TargetLanguageVoc}")
                .AddChoices(deck.VocabularyCards)
        );

        AnsiConsole.MarkupLine("[grey]Drücke Enter zum überspringen[/]");
        
        var newSourceVoc = AnsiConsole.Prompt(
            new TextPrompt<string>($"{deck.SourceLangauge}:")
                .DefaultValue(vocChoice.SourceLanguageVoc)
        );
        
        var newTargetVoc = AnsiConsole.Prompt(
            new TextPrompt<string>($"{deck.TargetLangauge}:")
                .DefaultValue(vocChoice.TargetLanguageVoc)
        );

        var oldSourceVoc = vocChoice.SourceLanguageVoc;
        var oldTargetVoc = vocChoice.TargetLanguageVoc;

        vocChoice.SourceLanguageVoc = newSourceVoc;
        vocChoice.TargetLanguageVoc = newTargetVoc;
        
        HelperFunction.saveJson(deckList, jsonPath);
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{RenameVocs}[/]").LeftJustified()
        );

        var sourceChanged = oldSourceVoc != newSourceVoc;
        var targetChanged = oldTargetVoc != newTargetVoc;

        if (!sourceChanged && !targetChanged)
        {
            AnsiConsole.MarkupLine("[bold]Es wurde nichts verändert.[/]");
        }
        else
        {
            HelperFunction.saveJson(deckList, jsonPath);
            AnsiConsole.MarkupLine("Vokabel erfolgreich [green]umbenannt.[/]");

            if (sourceChanged)
                AnsiConsole.MarkupLine($"[bold][gray]{Markup.Escape(oldSourceVoc)}[/]  [green]->[/]  {Markup.Escape(newSourceVoc)}[/]");

            if (targetChanged)
                AnsiConsole.MarkupLine($"[bold][gray]{Markup.Escape(oldTargetVoc)}[/]  [green]->[/]  {Markup.Escape(newTargetVoc)}[/]");
        }

        HelperFunction.GoBackToMenuLoading();
    }
    
    private static void VocsDeletion(Deck deck, DeckList deckList, string jsonPath)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]{DeleteVocs}[/]").LeftJustified()
        );
        
        var warningPanel = new Panel(
                "[red]Gelöschte Vokabeln können[/]\n" +
                "[red]nicht wiederhergestellt werden [/]" 
            )
            .Header("! Warnung !")
            .BorderStyle(Style.Parse("red"));

        AnsiConsole.Write(warningPanel);
        
        var response = AnsiConsole.Confirm("Weitermachen?");

        var vocChoice = AnsiConsole.Prompt(
            new SelectionPrompt<VocabularyCard>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .UseConverter(v => $"{v.SourceLanguageVoc} || {v.TargetLanguageVoc}")
                .AddChoices(deck.VocabularyCards)
        );

        deck.VocabularyCards.Remove(vocChoice);
        HelperFunction.saveJson(deckList, jsonPath);

        AnsiConsole.MarkupLine("Vokabel erfolgreich [red]gelöscht.[/]");
        
        HelperFunction.GoBackToMenuLoading();
    }

}