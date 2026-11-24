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
            string givenVoc;
            string answerVoc;
            List<VocabularyCard> openVocCards = vocabularyCards
                .Where(c => c.CorrectCount < MaxCorrectCount)
                .ToList();
            
            AnsiConsole.WriteLine(vocabularyCards.Count);
            AnsiConsole.WriteLine(openVocCards.Count);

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

            var answer = AnsiConsole.Ask<string>("Wie lautet die [green]Übersetzung[/]?");
            if (answer == answerVoc)
            {
                randomCard.CorrectCount++;
                if (randomCard.CorrectCount == MaxCorrectCount)
                {
                    finishedVocs++;
                }

                AnsiConsole.Clear();
                AnsiConsole.Write(
                    new Rule(
                            $"[bold]Deck lernen ({finishedVocs}/{vocabularyCards.Count})[/]")
                        .LeftJustified()
                );
            }
        }
    }
}