using TaschenrechnerBibliothek;

/// <summary>
/// Überprüft die Verarbeitung vollständiger Rechenterme
/// anhand festgelegter Testfälle und protokolliert die Ergebnisse.
/// </summary>
class Selbstdiagnose
{
    /// <summary>
    /// Speichert einen Eintrag in der Historiendatei der Selbstdiagnose.
    /// </summary>
    /// <param name="text">Der zu speichernde Diagnoseeintrag.</param>
    private void SelbstdiagnoseHistorie(string text)
    {
        string ordner = Path.Combine(AppContext.BaseDirectory, "Selbstdiagnose");
        Directory.CreateDirectory(ordner);
        string dateiname = $"Selbstdiagnose_Historie_{DateTime.Now:dd-MM-yyyy}.txt";
        string pfad = Path.Combine(ordner, dateiname);
        File.AppendAllText(pfad, text + Environment.NewLine);
    }

    /// <summary>
    /// Führt alle definierten Testfälle aus und vergleicht
    /// die berechneten mit den erwarteten Ergebnissen.
    /// </summary>
    public void SelbstdiagnoseBearbeiten()
    {
        SelbstdiagnoseHistorie($"Uhrzeit: {DateTime.Now:HH:mm:ss}\n--------------------------------");
        (string term, double erwartet)[] tests =
        {
            ("2+2", 4),
            ("10+5-3", 12),
            ("20/5*2", 8),
            ("2+3*4", 14),
            ("10/2+3*4", 17),
            ("5*(2+(3*4))", 70),
            ("(2+3)*(4+5)", 45),
            ("2*-3", -6),
            ("2--3", 5),
            ("-2*-3", 6),
            ("2*(-3+5)", 4),
            ("2,5*4", 10),
            ("2^3", 8),
            ("2^3^2", 512),
            ("√16", 4),
            ("√(9+7)", 4),
            ("0!", 1),
            ("5!", 120),
            ("3!^2", 36)
        };
        
        int bestanden = 0;
        int fehlgeschlagen = 0;
        TermBearbeitung rechner = new();
        foreach(var test in tests)
        {
            
            try
            {
                double ergebnis = rechner.Berechnen(test.term);
                

                if(test.erwartet == ergebnis)
                {
                    SelbstdiagnoseHistorie($"{test.term, -15}= {ergebnis, -5} || Funktioniert");
                    bestanden++;
                }
                else
                {
                    SelbstdiagnoseHistorie($"{test.term, -15}= {ergebnis, -5} || Erwartet: {test.erwartet} || Funktioniert nicht");
                    fehlgeschlagen++;
                }
            }
            catch(FormatException e)
            {
                SelbstdiagnoseHistorie($"{test.term} || Funktioniert nicht|| Fehler : {e.Message}");
                fehlgeschlagen++;
            }
        }
        SelbstdiagnoseHistorie("--------------------------------");
        SelbstdiagnoseHistorie($"Bestanden: {bestanden}/{tests.Length}");
        SelbstdiagnoseHistorie($"Fehlgeschlagen: {fehlgeschlagen}/{tests.Length}");
        SelbstdiagnoseHistorie("--------------------------------");
    }    
}
