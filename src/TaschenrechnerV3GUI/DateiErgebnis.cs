namespace TaschenrechnerV3GUI
{
    /// <summary>
    /// Repräsentiert das Ergebnis eines einzelnen Rechenterms
    /// aus einer eingelesen Textdatei.
    /// </summary>
    public class DateiErgebnis
    {
        public string Term { get; set; } = "";
        public string Ergebnis { get; set; } = "";
        public string Status { get; set; } = "";
    }
}