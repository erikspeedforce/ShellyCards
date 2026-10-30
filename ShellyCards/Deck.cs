namespace ShellyCards;

public class Deck
{
    public string Name  { get; set; } = String.Empty;
    public string SourceLangauge { get; set; } = String.Empty;
    public string TargetLangauge { get; set; } = String.Empty;
    public List<VocabularyCard> VocabularyCards { get; set; } = new ();
}