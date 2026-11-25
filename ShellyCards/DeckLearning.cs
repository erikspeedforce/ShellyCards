using Spectre.Console;

namespace ShellyCards;

public static class DeckLearning
{
    private const int MaxCorrectCount = 3;
    public static void Run(Deck deck)
    {
        AnsiConsole.Clear();
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new Rule(
                "[bold]Deck lernen[/]").LeftJustified()
        );
        
        List<VocabularyCard> vocabularyCards = deck.VocabularyCards.ToList();

        string targetLanguageOption = 
            $"Mit Zielsprache [[{deck.TargetLangauge}]] antworten";
        
        string sourceLanguageOption =
            $"Mit Quellsprache [[{deck.SourceLangauge}]] antworten";
        
        var languageChoice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Mit welcher [green]Sprache[/] willst du antworten?[/]")
                .HighlightStyle(new Style(foreground: Color.LightSkyBlue1))
                .AddChoices(
                    deck.TargetLangauge,
                    deck.SourceLangauge,
                    DeckCreation.GoBackToMenu
                )
                .UseConverter(l =>
                {
                    if (l == deck.TargetLangauge)
                    {
                        return targetLanguageOption;
                    } else if (l == deck.SourceLangauge)
                    {
                        return sourceLanguageOption;
                    }
                    else
                    {
                        return DeckCreation.GoBackToMenu;
                    }
                })
        );

        if (languageChoice == DeckCreation.GoBackToMenu)
        {
            Menu.CallMenu();
            return;
        }
        
        int finishedVocs = 0;
        while (vocabularyCards.Any(c => c.CorrectCount < MaxCorrectCount))
        {
            AnsiConsole.Clear();
            string givenVoc;
            string answerVoc;
            List<VocabularyCard> openVocCards = vocabularyCards
                .Where(c => c.CorrectCount < MaxCorrectCount)
                .ToList();

            int newVocsCount = vocabularyCards.Count(c => c.CorrectCount < MaxCorrectCount);
            int finishedVocsCount = vocabularyCards.Count(c => c.CorrectCount == MaxCorrectCount);

            AnsiConsole.Write(
                new Rule(
                        "[bold]Deck lernen [/]")
                    .LeftJustified()
            );

            SaveProgress(newVocsCount, finishedVocsCount);

            var randomCard = openVocCards[new Random().Next(0, openVocCards.Count)];

            if (languageChoice == deck.TargetLangauge)
            {
                givenVoc = randomCard.SourceLanguageVoc;
                answerVoc = randomCard.TargetLanguageVoc;
            }
            else
            {
                givenVoc = randomCard.TargetLanguageVoc;
                answerVoc = randomCard.SourceLanguageVoc;
            }

            var showVocCard = new Panel(
                   givenVoc 
                )
                .Header(languageChoice)
                .Padding(8, 1)
                .BorderStyle(Style.Parse("lightskyblue1"));

            AnsiConsole.Write(showVocCard);

            var answer = AnsiConsole.Ask<string>("Übersetzung: [lightgreen]> [/]");
            if (answer == answerVoc)
            {
                randomCard.CorrectCount++;
                if (randomCard.CorrectCount == MaxCorrectCount)
                {
                    finishedVocs++;
                }
            }
        }
    }

    private static void SaveProgress(int newCount, int finishedCount)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(
            new BreakdownChart()
                .Width(50)
                .AddItem("Fertig", finishedCount, Color.LightGreen)
                .AddItem("Neu", newCount, Color.Grey27)
        );
        AnsiConsole.WriteLine();
    }
}