namespace module5hw;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("part 1");

        ConfigurationManager manager = ConfigurationManager.GetInstance();
        manager.LoadSettings("D:/documents/MCMods/JennyMod.jar");
        manager.ChangeSettings("resolution", "1920x1080");

        Console.WriteLine("part 2");

        Report report = ReportDirector.Build(new TextReportBuilder());
        Console.WriteLine(report);

        Console.WriteLine("part 3");

        Order order = new(1000, new Discount(), "paypal");
        Order order1 = (Order)order.Clone();
    }
}
