using TaschenrechnerBibliothek;

/// <summary>
/// Stellt die zweite Konsolenversion des Taschenrechners bereit.
/// Verarbeitet vollständige Rechenterme über die gemeinsame Taschenrechnerbibliothek.
/// </summary>
class MainVersion2
{
    /// <summary>
    /// Startet die Konsolenversion des Taschenrechners und verarbeitet
    /// Rechenterme mithilfe der gemeinsamen Taschenrechnerbibliothek.
    /// </summary>
    public void Start()
    {
        TermBearbeitung rechner = new();

        Console.WriteLine("Hallo, dies ist ein einfacher Taschenrechner, womit du Terme ausrechnen lassen kannst!");
        Console.WriteLine("Um den Taschenrechner zu beenden drücke bitte ESC!");
        
        while(true)
        {
            Console.WriteLine("Gib jetzt bitte einen Term ein, welchen du berechnen möchtest!");
            try
            {
                string? term = TermEingeben();

                // Originalterm behalten, da term bei der Berechnung verändert wird
                string? anfangsterm = term;
                if(term == null)
                {
                    break;
                }
                double ergebnis = rechner.Berechnen(term);
                Console.WriteLine($"{anfangsterm}={ergebnis}");
                Historie($"{anfangsterm}={ergebnis}");
            }
            catch (FormatException e)
            {
                Console.WriteLine($"Fehler: {e.Message}\nDu musst einen gültigen Term eingeben oder ESC drücken!\n");
            }
        }
    }

    /// <summary>
    /// Liest den Term zeichenweise ein.
    /// ESC beendet den Rechner, Enter bestätigt die Eingabe
    /// und Backspace löscht das letzte Zeichen.
    /// </summary>
    /// <returns>
    /// Den eingegebenen Rechenterm.
    /// Bei ESC wird null zurückgegeben, damit Start()
    /// die Hauptschleife beenden kann.
    /// </returns>
    private string? TermEingeben()
    {
        string term = "";
        while (true)
        {
            ConsoleKeyInfo taste = Console.ReadKey(true);
            // ESC wurde gedrückt
            if (taste.Key == ConsoleKey.Escape)
            {
                return null;
            }
            // ENTER beendet die Eingabe
            if (taste.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return term;
            }
            // BACKSPACE
            if (taste.Key == ConsoleKey.Backspace)
            {
                if (term.Length > 0)
                {
                    term = term.Remove(term.Length - 1);
                    // Letztes sichtbares Zeichen aus der Konsole entfernen
                    Console.Write("\b \b");
                }
                continue;
            }
            // Normales Zeichen
            term += taste.KeyChar;
            Console.Write(taste.KeyChar);
        }
    }  

    /// <summary>
    /// Speichert eine erfolgreiche Berechnung in der
    /// Historiendatei des aktuellen Tages.
    /// </summary>
    /// <param name="text">
    /// Der Text, der als neue Zeile gespeichert werden soll,
    /// beispielsweise "5*(2+3)=25".
    /// </param>
    private void Historie(string text)
    {
        string ordner = Path.Combine(AppContext.BaseDirectory, "Historie");
        Directory.CreateDirectory(ordner);
        string dateiname = $"Historie_{DateTime.Now:dd-MM-yyyy}.txt";
        string pfad = Path.Combine(ordner, dateiname);
        File.AppendAllText(pfad, text + Environment.NewLine);
    }
}