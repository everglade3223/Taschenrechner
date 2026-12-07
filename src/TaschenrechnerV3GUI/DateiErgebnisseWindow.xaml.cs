using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace TaschenrechnerV3GUI
{
    /// <summary>
    /// Zeigt die Ergebnisse einer Dateiberechnung an
    /// und ermöglicht das Speichern der Ergebnisse als Textdatei.
    /// </summary>
    public partial class DateiErgebnisseWindow : Window
    {
        private readonly List<DateiErgebnis> ergebnisse;
        
        /// <summary>
        /// Erstellt das Ergebnissfenster mit den zuvor berechneten Dateiergebnissen.
        /// </summary>
        /// <param name="ergebnisse">Die anzuzeigenden Ergebnisse der Dateiberechnung.</param>
        public DateiErgebnisseWindow(List<DateiErgebnis> ergebnisse)
        {
            InitializeComponent();
            this.ergebnisse = ergebnisse;
            ErgebnisseDataGrid.ItemsSource = ergebnisse;
        }

        private void Speichern_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new()
            {
                Title = "Ergebnisse speichern",
                Filter = "Textdateien (*.txt)|*.txt",
                FileName = "Ergebnisse.txt"
            };

            

            if (dialog.ShowDialog() == true)
            {
                List<string> zeilen = [];
                foreach (DateiErgebnis ergebnis in ergebnisse)
                {
                    if (ergebnis.Status == "OK")
                    {
                        zeilen.Add($"{ergebnis.Term}={ergebnis.Ergebnis}");
                    }
                    else
                    {
                        zeilen.Add($"{ergebnis.Term}=Fehler: {ergebnis.Ergebnis}");
                    }
                }
                File.WriteAllLines(dialog.FileName, zeilen);
                MessageBox.Show("Die Ergebnisse wurden gespeichert.", "Speichern", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Schliessen_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
