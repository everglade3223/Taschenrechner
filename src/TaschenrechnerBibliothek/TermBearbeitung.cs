namespace TaschenrechnerBibliothek;

/// <summary>
/// Verarbeitet und berechnet vollständige Rechenterme.
/// Berücksichtigt Validierung, Klammern und die Reihenfolge der Rechenoperationen.
/// </summary>
public class TermBearbeitung()
{
    /// <summary>
    /// Validiert und berechnet einen vollständigen Rechenterm.
    /// Dabei werden Klammern und die unterstützten Rechenregeln berücksichtigt.
    /// </summary>
    /// <param name="term">Der zu berechnende Rechenterm.</param>
    /// <returns>Das berechnete Ergebnis.</returns>
    public double Berechnen(string term)
    {
        TermValidieren(term);
        term = KlammernAufloesen(term);

        return TermBerechnen(term);
    }
    #region Private Methoden
    /// <summary>
    /// Löst alle Klammern eines Rechenterms von innen nach außen auf
    /// und ersetzt sie durch ihr berechnetes Ergebnis.
    /// </summary>
    /// <param name="term">
    /// Der zu bearbeitende Rechenterm mit möglichen Klammern.
    /// </param>
    /// <returns>
    /// Den Rechenterm ohne Klammern. Die vollständige Berechnung
    /// des übrigen Terms erfolgt anschließend mit TermBerechnen().
    /// </returns>
    private string KlammernAufloesen(string term)
    {
        while (term.Contains('('))
        {
            // Die letzte öffnende Klammer gehört zur innersten Klammer
            int startKlammer = term.LastIndexOf('('); 
            int endeKlammer = term.IndexOf(')', startKlammer);
            string klammerTerm = term.Substring(startKlammer + 1, endeKlammer - startKlammer - 1);
            double zwischenergebnis = TermBerechnen(klammerTerm);
            string alteKlammer = term.Substring(startKlammer, endeKlammer - startKlammer + 1);
            term = term.Replace(alteKlammer, zwischenergebnis.ToString());
        }
        return term;
    }

    /// <summary>
    /// Berechnet einen Term ohne Klammern unter Berücksichtigung
    /// von Fakultät, Wurzel, Potenz sowie Punkt-vor-Strich.
    /// </summary>
    /// <param name="term">
    /// Ein bereits klammerfreier Rechenterm
    /// </param>
    /// <returns>
    /// Das vollständig berechnete Ergebnis des Terms.
    /// </returns>
    private double TermBerechnen(string term)
    {
        // Fakultät zuerst auflösen
        while (term.Contains('!'))
        {
            int fakultaetPosition = term.IndexOf('!');

            string zahlText = "";

            int i = fakultaetPosition - 1;

            while (i >= 0 &&
                (char.IsDigit(term[i]) || term[i] == ','))
            {
                zahlText = term[i] + zahlText;
                i--;
            }

            double zahl = Convert.ToDouble(zahlText);

            TaschenrechnerBerechnungen tr = new(zahl, 0);

            double fakultaetErgebnis = tr.Fakultaet();

            string alterAusdruck = zahlText + "!";

            term = term.Replace(
                alterAusdruck,
                fakultaetErgebnis.ToString()
            );
        }
        // Wurzeln auflösen
        while (term.Contains('√'))
        {
            int wurzelPosition = term.IndexOf('√');

            string zahlText = "";

            int i = wurzelPosition + 1;

            // Negatives Vorzeichen übernehmen
            if (i < term.Length && term[i] == '-')
            {
                zahlText += term[i];
                i++;
            }
            while (i < term.Length && (char.IsDigit(term[i]) || term[i] == ','))
            {
                zahlText += term[i];
                i++;
            }

            double zahl = Convert.ToDouble(zahlText);

            TaschenrechnerBerechnungen tr = new(zahl, 0);

            double wurzelErgebnis = tr.Wurzel();

            string alterAusdruck = "√" + zahlText;

            term = term.Replace(
                alterAusdruck,
                wurzelErgebnis.ToString()
            );
        }
        // Zahlen und Operatoren getrenn speichern
        List<double> zahlen = [];
        List<char> operatoren = [];

        // Speichert mehrstellige Zahlen während der Zeichenanalyse
        string aktuelleZahl = "";
        foreach (char zeichen in term)
        {
            if (char.IsDigit(zeichen) || zeichen == ',')
            {
                aktuelleZahl += zeichen;
            }
            // Minus bei leerer Zahl als negatives Vorzeichen behandeln
            else if (zeichen == '-' && aktuelleZahl == "")
            {
                aktuelleZahl += zeichen;
            }
            else if (zeichen == '+' || zeichen == '-' || zeichen == '*' || zeichen == '/' || zeichen == '^')
            {
                zahlen.Add(Convert.ToDouble(aktuelleZahl));
                aktuelleZahl = "";
                operatoren.Add(zeichen);
            }
            else
            {
                throw new FormatException($"Ungültige Zeichen im Term: {zeichen}");
            }
        }
        // Letzte Zahl hinzufügen, da danach kein Operator mehr folgt
        zahlen.Add(Convert.ToDouble(aktuelleZahl));

        // Potenzrechnung
        for(int i = operatoren.Count - 1; i >= 0; i--)
        {
            if(operatoren[i] == '^')
            {
                TaschenrechnerBerechnungen tr = new(zahlen[i], zahlen[i + 1]);
                double ergebnis = tr.Potenz();
                zahlen[i] = ergebnis;
                zahlen.RemoveAt(i + 1);
                operatoren.RemoveAt(i);
            }
            
        }

        // Punktrechnung
        for (int i = 0; i < operatoren.Count; i++)
        {
            if (operatoren[i] == '*' || operatoren[i] == '/')
            {
                TaschenrechnerBerechnungen tr = new (zahlen[i], zahlen[i + 1]);
                double ergebnis;
                if (operatoren[i] == '*')
                {
                    ergebnis = tr.Multiplikation();
                }
                else
                {
                    if(zahlen[i+1] == 0)
                    {
                        throw new FormatException("Teilung durch 0 ist nicht möglich!");
                    }
                    ergebnis = tr.Division();
                }
                zahlen[i] = ergebnis;
                zahlen.RemoveAt(i + 1);
                operatoren.RemoveAt(i);
                // Listen wurden verkleinert, deshalb denselben Index erneut prüfen
                i--;
            }
        }

        // Strichrechnung
        double endergebnis = zahlen[0];
        for (int i = 0; i < operatoren.Count; i++)
        {
            TaschenrechnerBerechnungen tr = new (endergebnis, zahlen[i + 1]);
            if (operatoren[i] == '+')
            {
                endergebnis = tr.Addition();
            }
            else if (operatoren[i] == '-')
            {
                endergebnis = tr.Subtraktion();
            }
        }
        return endergebnis;
    }   

    /// <summary>
    /// Prüft den Term auf ungültige Klammern,
    /// Operatorpositionen und nicht unterstützte Schreibweisen.
    /// </summary>
    /// <param name="term">
    /// Der vollständige Originalterm, der überprüft werden soll.
    /// </param>
    private void TermValidieren(string term)
    {
        if(string.IsNullOrWhiteSpace(term))
        {
            throw new FormatException("Es muss ein Term eingegeben werden");
        }
        if (term.Contains("()"))
        {
            throw new FormatException("Klammern dürfen nicht leer sein!");
        }
        // Prüft, ob jede öffnende Klammer wieder geschlossen wird
        int klammernZaehler = 0;
        foreach(char zeichen in term)
        {
            if(zeichen == '(')
            {
                klammernZaehler++;
            }
            else if(zeichen == ')')
            {
                klammernZaehler--;
            }
            if(klammernZaehler < 0)
            {
                throw new FormatException("Eine schließende Klammer ist zu viel!");
            }
        }
        if(klammernZaehler > 0)
        {
            throw new FormatException("Eine öffnende Klammer ist zu viel");
        }
        for(int i = 0; i < term.Length; i++)
        {
            char zeichen = term[i];
            if(zeichen == '!')
            {
                // Vor ! muss eine Zahl oder eine schließende Klammer stehen
                if (i == 0 || (!char.IsDigit(term[i - 1]) && term[i - 1] != ')'))
                {
                    throw new FormatException("Vor ! muss eine Zahl oder eine schließende Klammer stehen!");
                }
                if (i < term.Length - 1)
                {
                    char naechstesZeichen = term[i + 1];
                    if (char.IsDigit(naechstesZeichen) || naechstesZeichen == '(' || naechstesZeichen == '√')
                    {
                        throw new FormatException("Nach ! muss ein Operator stehen!");
                    }
                }
            }
            if (zeichen == '√')
            {
                // Nach √ muss eine Zahl, ein negatives  Vorzeichen oder eine Klammer folgen 
                if (i == term.Length - 1)
                {
                    throw new FormatException( "Nach √ muss eine Zahl oder Klammer folgen!");
                }
                char naechstesZeichen = term[i + 1];

                if (!char.IsDigit(naechstesZeichen) && naechstesZeichen != '(' && naechstesZeichen != '-')
                {
                    throw new FormatException("Nach √ muss eine Zahl oder Klammer folgen!");
                }

                // Vor √ darf keine Zahl, schließende Klammer oder Fakultät stehen
                if (i > 0)
                {
                    char vorherigesZeichen = term[i - 1];
                    if (char.IsDigit(vorherigesZeichen) || vorherigesZeichen == ')' || vorherigesZeichen == '!')
                    {
                        throw new FormatException("Vor √ muss ein Operator stehen!");
                    }
                }
            }
            // Minus ist am Anfang als negatives Vorzeichen erlaubt
            if(i == 0 && (zeichen == '*' || zeichen == '+' || zeichen == '/' || zeichen == '^'))
            {
                throw new FormatException($"Operator {zeichen} darf nicht an erster Stelle stehen!");
            }
                
            if(i == term.Length - 1 && (zeichen == '*' || zeichen == '+' || zeichen == '/' || zeichen == '-' || zeichen == '^'))
            {
                throw new FormatException($"Operator {zeichen} darf nicht an letzter Stelle stehen!");
                
            }
            if(i < term.Length - 1 && (zeichen == '*' && term[i+1] == '*' || zeichen == '/' && term[i+1] == '/' || zeichen == '+' && term[i+1] == '+' || zeichen == '^' && term[i+1] == '^'))
            {
                throw new FormatException($"Zwei Operatoren {zeichen} hintereinander sind nicht zulässig!");
            }
            // Implizite Multiplikation wie 2(3+4) wird nicht unterstützt
            if(i > 0 && zeichen == '(' && char.IsDigit(term[i-1]))
            {
                throw new FormatException("Vor einer Klammer muss ein Operator stehen");
            }
            // Auch (2+3)4 und (2+3)(4+5) benötigen einen Operator
            if(i < term.Length - 1 && zeichen == ')' && (char.IsDigit(term[i + 1]) || term[i+1] == '('))
            {
                throw new FormatException("Nach einer Klammer muss wenn der Term noch nicht zu Ende ist ein Operator stehen");
            }
        }
    } 
    #endregion 
}