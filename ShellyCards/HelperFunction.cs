namespace ShellyCards;
using Spectre.Console;

public static class HelperFunction
{
    public static void ErrorMessage()
    {
        AnsiConsole.MarkupLine("[red]Es ist ein Fehler aufgetreten. Programm wird geschlossen. [/]");
    }
}