namespace TaschenrechnerBibliothek;

/// <summary>
/// Stellt die grundlegenden mathematischen Rechenoperationen
/// für zwei übergebene Zahlen bereit.
/// </summary>
/// <param name="zahl1">Die erste Zahl der Berechnung.</param>
/// <param name="zahl2">Die zweite Zahl der Berechnung.</param>
public class TaschenrechnerBerechnungen(double zahl1, double zahl2)
    {
        double ersteZahl = zahl1;
        double zweiteZahl = zahl2;

        #region Funktion Addition

        /// <summary>
        /// Addiert die beiden übergebenen Zahlen.
        /// </summary>
        /// <returns>Das Ergebnis der Addition.</returns>
        public double Addition() => ersteZahl + zweiteZahl;
        #endregion

        #region Funktion Subtraktion

        /// <summary>
        /// Subtrahiert die zweite Zahl von der ersten Zahl.
        /// </summary>
        /// <returns>Das Ergebnis der Subtraktion.</returns>
        public double Subtraktion() => ersteZahl - zweiteZahl;
        
        #endregion
        
        #region Funktion Division

        /// <summary>
        /// Dividiert die erste Zahl durch die zweite Zahl.
        /// </summary>
        /// <returns>Das Ergebnis der Division.</returns>
        public double  Division()
        {
            if(zweiteZahl != 0)
            {
                return ersteZahl / zweiteZahl;
            }
            else
            {
                return double.NaN;
            }
        }
        #endregion

        #region Funktion Multiplikation

        /// <summary>
        /// Multipliziert die beiden übergebenen Zahlen.
        /// </summary>
        /// <returns>Das Ergebnis der Multiplikation.</returns>
        public double Multiplikation() => ersteZahl * zweiteZahl;

        #endregion

        #region Funktion Potenz

        /// <summary>
        /// Potenziert die erste Zahl mit der zweiten Zahl als Exponenten.
        /// </summary>
        /// <returns>Das Ergebnis der Potenzberechnung</returns>
        public double Potenz() => Math.Pow(ersteZahl, zweiteZahl);
       
        #endregion
        
        #region Funktion Wurzel
        /// <summary>
        /// Berechnet die Quadratwurzel der ersten Zahl.
        /// </summary>
        /// <returns>Die Quadratwurzel oder NaN bei einer negativen Zahl.</returns>
        public double Wurzel()
        {
            if(ersteZahl < 0)
            {
                return double.NaN;
            }
            return Math.Sqrt(ersteZahl);
            
        }
        #endregion

        #region Funktion Fakultät
        /// <summary>
        /// Berechnet die Fakultät der ersten Zahl.
        /// </summary>
        /// <returns>Die Fakultät oder NaN, wenn die Zahl negativ oder keine ganze Zahl ist.</returns>
        public double Fakultaet()
        {
            if(ersteZahl < 0 || ersteZahl % 1 != 0)
            {
                return double.NaN;
            }
            double Ergebnis = 1;
            for(int i = 1; i <= ersteZahl; i++)
            {
                Ergebnis *= i;
            }
            return Ergebnis;
        } 
        #endregion     
    }