using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaschenrechnerBibliothek;

namespace TaschenrechnerV3GUI
{
    /// <summary>
    /// Stellt die grafische Oberfläche des Taschenrechners bereit.
    /// Verarbeitet Benutzereingaben, Berechnungen und das Einlesen von Textdateien.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EingabeButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            TermTextBox.Text += button.Content.ToString();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            TermTextBox.Clear();
            ErgebnisTextBlock.Text = "";
        }

        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (TermTextBox.Text.Length > 0)
            {
                TermTextBox.Text = TermTextBox.Text.Remove(TermTextBox.Text.Length - 1);
            }
        }

        private void SpezialButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            TermTextBox.Text += button.Tag.ToString();
        }

        /// <summary>
        /// Berechnet den aktuell eingegebenen Term über die Taschenrechnerbibliothek 
        /// und zeigt das Ergebnis an.
        /// </summary>
        private void Berechnen()
        {
            try
            {
                TermBearbeitung tb = new();
                ErgebnisTextBlock.Text = tb.Berechnen(TermTextBox.Text).ToString();
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Fehler: {ex.Message}");
            }
        }

        private void Berechnen_Button(object sender, RoutedEventArgs e)
        {
            Berechnen();
        }

        private void Berechnen_KeyEnter(object sender, KeyEventArgs e)
        {                 
            if (e.Key == Key.Enter)
            {
                Berechnen();
                e.Handled = true;
            }
        }

        private void DateiOeffnen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new ();
            dialog.Title = "Rechenterme öffnen";
            dialog.Filter = "Textdateien (*.txt)|*.txt";

            if (dialog.ShowDialog() == true)
            {
                DateiBerechnen(dialog.FileName);
            }
        }

        /// <summary>
        /// Liest alle Rechenterme einer Textdatei ein, berechnet diese 
        /// und öffnet das Ergebnisfenster.
        /// </summary>
        /// <param name="filename">Pfad zur ausgewählten Textdatei.</param>
        private void DateiBerechnen(string filename)
        {
            string[] terme = File.ReadAllLines(filename);
            TermBearbeitung tb = new();
            List<DateiErgebnis> ergebnisse = [];

            foreach (string s in terme)
            {
                if (string.IsNullOrWhiteSpace(s))
                {
                    continue;
                }
                try
                {
                    double ergebnis = tb.Berechnen(s);
                    ergebnisse.Add(new DateiErgebnis{Term = s, Ergebnis = ergebnis.ToString(), Status = "OK"});
                }
                catch (FormatException ex)
                {
                    ergebnisse.Add(new DateiErgebnis{Term = s, Ergebnis = ex.Message, Status = "Fehler"});
                }
            }
            DateiErgebnisseWindow fenster = new (ergebnisse);
            fenster.Owner = this;
            fenster.ShowDialog();
        }
        

        private void Beenden_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}