using TaschenrechnerBibliothek;
using TaschenrechnerV1;

/// <summary>
/// Stellt die erste Konsolenversion des Taschenrechners bereit.
/// Verarbeitet die Menüauswahl, Zahleneingabe, Ausgabe und Historie.
/// </summary>
class MainVersion1
{
    /// <summary>
    /// Startet das Hauptmenü des Taschenrechners und verabeitet
    /// die Benutzereingaben bis zum Beenden des Programms.
    /// </summary>
    public void Start()
    {
        #region main
   
        while(true)     
        {
            #region Hauptmenü 

            Console.WriteLine("=== Taschenrechner ===");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraktion");
            Console.WriteLine("3. Division");
            Console.WriteLine("4. Multiplikation");
            Console.WriteLine("5. Potenzberechnung");
            Console.WriteLine("6. Wurzelberechnung");
            Console.WriteLine("7. Fakultätsberechnung");
            Console.WriteLine("H oder ? für Hilfe");
            Console.WriteLine("0. Beenden");
            
            
            #endregion
            
            #region Funktionsauswahl
                
            Console.WriteLine();
            
            Console.Write("Auswahl: ");
            string auswahl = Console.ReadLine()?.ToLower() ?? "";

            switch (auswahl)
            {
                case "0":
                    Console.WriteLine("Beendet!");
                    return;
                case "1":
                    Console.WriteLine("Addition ausgewählt");
                    break;

                case "2":
                    Console.WriteLine("Subtraktion ausgewählt");
                    break;
                    
                case "3":
                    Console.WriteLine("Division ausgewählt");
                    break;

                case "4": 
                    Console.WriteLine("Multiplikation ausgewählt");
                    break;
                    
                case "5":
                    Console.WriteLine("Potenzrechnung ausgewählt");
                    break;

                case "6":
                    Console.WriteLine("Wurzelberechnung ausgewählt");
                    break;
                    
                case "7":
                    Console.WriteLine("Fakultaetsberechnung ausgewählt");
                    break;
                
                 case "h": case "?":
                    Console.WriteLine();
                    Console.WriteLine("=== Hilfe ===");
                    Console.WriteLine("1-7: sind Berechnungen");
                    Console.WriteLine("0: ist Beenden!");
                    Console.WriteLine("I: für Programminfo!");
                    Console.WriteLine("R: für eine Random Zahl!");
                    Console.WriteLine("T: für die Selbstdiagnose!");
                    Console.WriteLine();
                    continue;
                
                case "i":
                    Console.WriteLine();
                    Console.WriteLine("=== Programminfo ===");
                    Console.WriteLine("Taschenrechner V1.0");
                    Console.WriteLine("Autor: Sebastian Große");
                    Console.WriteLine();
                    continue;

                case "r":
                    Console.WriteLine();
                    Console.Write("Gib den Maximalwert für den Bereich in dem sie eine Zufallszahl ausgeben lassen möchten an! ");
                    if(!int.TryParse(Console.ReadLine(), out int Maximalwert) || Maximalwert < 0)
                    {
                        Console.WriteLine("Ungültiger Maximalwert!");
                        continue;
                    }
                    Random zahl = new Random();
                    Console.WriteLine(zahl.Next(0, Maximalwert + 1));
                    Console.WriteLine();
                    continue;

                case "t":
                    Console.WriteLine();
                    SelbstdiagnoseV1 diagnose = new();
                    diagnose.Selbstdiagnose();
                    Console.WriteLine();
                    continue; 
                
                default:
                    Console.WriteLine();
                    Console.WriteLine("Kein Gültiges Parameter!");
                    Console.WriteLine();
                    continue;
                
            }
            #endregion

            #region Rechnungszahlen Eingabe

            Console.WriteLine();
            Console.Write("Erste Zahl: ");
            if(!double.TryParse(Console.ReadLine(), out double zahl1))
            {
                Console.WriteLine("Die erste Zahl muss eine gültige Zahl sein!");
                Console.WriteLine();
                continue;
            }
            double zahl2 = 0;
            if(auswahl != "6" && auswahl != "7")
            {
                Console.Write("Zweite Zahl: ");
                if(!double.TryParse(Console.ReadLine(), out zahl2))
                {
                    Console.WriteLine("Die zweite Zahl muss eine gültige Zahl sein!");
                    Console.WriteLine();
                    continue;
                }
            }
            
            Console.WriteLine();

            #endregion

            #region Ausgabe

            TaschenrechnerBerechnungen tr = new (zahl1, zahl2);
            
            switch(auswahl)
            {
                case "1":
                {
                    double ergebnis = tr.Addition();
                    Console.WriteLine($"Das Ergebnis lautet: {ergebnis}");
                    Historie($"{zahl1} + {zahl2} = {ergebnis}");
                    break;
                }

                case "2":
                {
                    double ergebnis = tr.Subtraktion();
                    Console.WriteLine($"Das Ergebnis lautet: {ergebnis}");
                    Historie($"{zahl1} - {zahl2} = {ergebnis}");
                    break;
                }

                case "3":
                    double c = tr.Division();
                    if(double.IsNaN(c))
                    {
                        Console.WriteLine("Division ist durch 0 nicht möglich!");
                        Historie($"{zahl1} / {zahl2} = nicht definiert");
                    }
                    else
                    {
                        Console.WriteLine($"Das Ergebnis lautet: {c}");
                        Historie($"{zahl1} / {zahl2} = {c}");
                    }
                    break;    

                case "4":
                {
                    double ergebnis = tr.Multiplikation();
                    Console.WriteLine($"Das Ergebnis lautet: {ergebnis}");
                    Historie($"{zahl1} * {zahl2} = {ergebnis}");
                    break;    
                }
                case "5":
                {
                    double ergebnis = tr.Potenz();
                    Console.WriteLine($"Das Ergebnis lautet: {ergebnis}");
                    Historie($"{zahl1} ^ {zahl2} = {ergebnis}");
                    break;
                }

                case "6":
                    double x = tr.Wurzel();
                    if(double.IsNaN(x))
                    {
                        Console.WriteLine("Wurzel einer negativen Zahl ist nicht definiert!");
                        Historie($"Wurzel {zahl1} Zahl muss positiv sein");
                    }
                    else
                    {
                        Console.WriteLine($"Das Ergebnis lautet: {x}");
                        Historie($"Wurzel {zahl1}  = {x}");
                    }
                    break;
            
                case "7":
                    double z = tr.Fakultaet();
                    if(double.IsNaN(z))
                    {
                        Console.WriteLine("Fakultät nur für nicht negative ganze Zahlen!");
                        Historie($"! {zahl1} Zahl muss eine positive und ganze Zahl sein");
                    }
                    else
                    {
                        Console.WriteLine($"Das Ergebnis lautet: {z}");
                        Historie($"! {zahl1}  = {z}");
                    }
                    break;
            }
            #endregion
        }
    
    #endregion
    }

    /// <summary>
    /// Speichert eine durchgeführte Berechnung in der 
    /// Historiendatei des aktuellen Tages.
    /// </summary>
    /// <param name="text">Der zu speichernde Historieneintrag.</param>
    private void Historie(string text)
    {
        string ordner = Path.Combine(AppContext.BaseDirectory, "Historie");
        Directory.CreateDirectory(ordner);
        string dateiname = $"Historie_{DateTime.Now:dd-MM-yyyy}.txt";
        string pfad = Path.Combine(ordner, dateiname);
        File.AppendAllText(pfad, text + Environment.NewLine);
    }
}


