class Config
{
    private static Config instance;
    public string Setting;
    private Config() { }
    public static Config Get()
    {
        //паттерн "Одиночка"
        if (instance == null)
            instance = new Config();
        return instance;
    }
}
//паттерн "Строитель"
class Report
{
    public string Header;
    public string Text;
    public string Footer;
    public void Show()
    {
        Console.WriteLine(Header);
        Console.WriteLine(Text);
        Console.WriteLine(Footer);
    }
}
class TextReportBuilder
{
    Report r = new Report();
    public void Build()
    {
        r.Header = "TEXT REPORT";
        r.Text = "Some data...";
        r.Footer = "END";
    }
    public Report Get() => r;
}
// Строитель HTML отчёта
class HtmlReportBuilder
{
    Report r = new Report();
    public void Build()
    {
        r.Header = "<h1>HTML REPORT</h1>";
        r.Text = "<p>Some data...</p>";
        r.Footer = "<footer>END</footer>";
    }

    public Report Get() => r;
}
// MAIN
class Program
{
    static void Main()
    {
        var c1 = Config.Get();
        var c2 = Config.Get();
        c1.Setting = "Dark Theme";
        Console.WriteLine(c2.Setting);
        Console.WriteLine(c1 == c2);
        TextReportBuilder tb = new TextReportBuilder();
        tb.Build();
        Report text = tb.Get();
        text.Show();
        Console.WriteLine();
        // Создаём HTML отчёт
        HtmlReportBuilder hb = new HtmlReportBuilder();
        hb.Build();
        Report html = hb.Get();
        html.Show();
    }
}
