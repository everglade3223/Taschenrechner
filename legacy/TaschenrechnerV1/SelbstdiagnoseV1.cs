using System;
using TaschenrechnerBibliothek;

namespace TaschenrechnerV1
{
    /// <summary>
    /// Führt die Selbstdiagnose der ersten Taschenrechnerversion aus
    /// und überprüft die einzelnen mathematischen Berechnungsfunktionen.
    /// </summary>
    class SelbstdiagnoseV1
    {
        /// <summary>
        /// Führt eine Überprüfung der Berechnungsfunktionen aus
        /// </summary>
        public void Selbstdiagnose()
        {
            TaschenrechnerBerechnungen test = new TaschenrechnerBerechnungen(4, 2);
            Console.WriteLine("----- Selbstdiagnose -----");

            if (test.Addition() == 6)
            {
                Console.WriteLine("{0, -18} {1}", "-Addition:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Addition:", "[Funktioniert nicht]");
            }

            if (test.Subtraktion() == 2)
            {
                Console.WriteLine("{0, -18} {1}", "-Subtraktion:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Subtraktion:", "[Funktioniert nicht]");
            }

            if (test.Division() == 2)
            {
                Console.WriteLine("{0, -18} {1}", "-Division:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Division:", "[Funktioniert nicht]");
            }

            if (test.Multiplikation() == 8)
            {
                Console.WriteLine("{0, -18} {1}", "-Multiplikation:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Multiplikation:", "[Funktioniert nicht]");
            }

            if (test.Potenz() == 16)
            {
                Console.WriteLine("{0, -18} {1}", "-Potenz:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Potenz:", "[Funktioniert nicht]");
            }

            if (test.Wurzel() == 2)
            {
                Console.WriteLine("{0, -18} {1}", "-Wurzel:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Wurzel:", "[Funktioniert nicht]");
            }

            if (test.Fakultaet() == 24)
            {
                Console.WriteLine("{0, -18} {1}", "-Fakultät:", "Funktioniert");
            }
            else
            {
                Console.WriteLine("{0, -18} {1}", "-Fakultät:", "[Funktioniert nicht]");
            }
            Console.WriteLine("-------------------------------");
        }
    }
}
