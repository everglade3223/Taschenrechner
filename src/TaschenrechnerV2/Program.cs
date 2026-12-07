namespace TaschenrechnerV2;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("1 - Taschenrechner starten");
        Console.WriteLine("2 - Selbstdiagnose starten");
        string? auswahl = Console.ReadLine();

        if (auswahl == "1")
        {
            MainVersion2 main = new();
            main.Start();
        }
        else if (auswahl == "2")
        {
            Selbstdiagnose diagnose = new();
            diagnose.SelbstdiagnoseBearbeiten();
            Console.WriteLine("Selbstdiagnose abgeschlossen.");
        }
    }
}