namespace ShellyCards;
using Spectre.Console;
using System.IO;
using System.Text.Json;

public static class DeckCreation
{
    public const string StartLearning = "Mit Lernen beginnen";
    public const string GoBackToMenu = "Zurück zum Startbildschirm";
    public static void Run()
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
            HelperFunction.ErrorMessage();
            return;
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
            HelperFunction.ErrorMessage();
            return;
        }

        var language2 = AnsiConsole.Ask<string>("[green]Zielsprache[/] (Sprache 2) eingeben: ");
        if (string.IsNullOrWhiteSpace(language2))
        {
            HelperFunction.ErrorMessage();
            return;
        }

        string jsonPath = HelperFunction.JsonPath;
        DeckList deckList = new();

        if (File.Exists(jsonPath))
        {
            string json = File.ReadAllText(jsonPath);
            
            if (!string.IsNullOrWhiteSpace(json))
            {
                deckList = JsonSerializer.Deserialize<DeckList>(json) ?? new();
            }
        }

        Deck deck = new();
        deck.Name = name.Trim();
        deck.SourceLangauge = language1.Trim();
        deck.TargetLangauge = language2.Trim();

        bool stopDeckCreation = false;

        int cardCounter = 1;
        while (!stopDeckCreation)
        {
            VocabularyCard vocabularyCard = new();
            var sourceLanguageVoc = AnsiConsole.Ask<string>(
                $"[[[green]{cardCounter}[/]]] Vokabel für Quellsprache [[[green]{deck.SourceLangauge}[/]]] eingeben: ");
            vocabularyCard.SourceLanguageVoc = sourceLanguageVoc.Trim();

            var targetLanguageVoc = AnsiConsole.Ask<string>(
                $"[[[green]{cardCounter}[/]]] Vokabel für Zielsprache [[[green]{deck.TargetLangauge}[/]]] eingeben: ");
            vocabularyCard.TargetLanguageVoc = targetLanguageVoc.Trim();

            deck.VocabularyCards.Add(vocabularyCard);

            var continueDeckCreation = AnsiConsole.Confirm("Weitere [green]Vokabel[/] hinzufügen?");
            if (!continueDeckCreation)
            {
                stopDeckCreation = true;
            }

            cardCounter++;
        }

        foreach (var card in deck.VocabularyCards)
        {
            AnsiConsole.WriteLine(card.SourceLanguageVoc);
            AnsiConsole.WriteLine(card.TargetLanguageVoc);
        }

        deckList.Decks.Add(deck);
        
        HelperFunction.saveJson(deckList, jsonPath);
        
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                $"[bold]Dein Deck [[[green]{deck.Name}[/]]] ist fertig![/]").LeftJustified()
        );
    
        AnsiConsole.WriteLine();
        var table = new Table()
            .RoundedBorder()
            .BorderColor(Color.Green);
        table.AddColumn(deck.SourceLangauge, col => col.Width(20).Centered());
        table.AddColumn(deck.TargetLangauge, col => col.Width(20).Centered());

        foreach (var card in deck.VocabularyCards)
        {
            table.AddRow(card.SourceLanguageVoc, card.TargetLanguageVoc);
        }
    
        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    
        var deckCreationFinishedChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .AddChoices(
                    StartLearning,
                    GoBackToMenu,
                    Menu.EditDeck,
                    Menu.DeleteDeck
                )
        );

        switch (deckCreationFinishedChoice)
        {
            case StartLearning:
                DeckLearning.Run(deck);
                break;
            case GoBackToMenu:
                Menu.CallMenu();
                break;
            case Menu.EditDeck:
                DeckEdit.Run();
                break;
            case Menu.DeleteDeck:
                DeckDeletion.DeleteDeck(deck, deckList, jsonPath);
                break;
        }
        
        if (deckCreationFinishedChoice == GoBackToMenu)
        {
            Menu.CallMenu();
        }
    }
}