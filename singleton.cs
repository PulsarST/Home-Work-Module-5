namespace module5hw;

public class ConfigurationManager
{
    private static ConfigurationManager? configurationManager;
    public Dictionary<string, string> Settings { get; private set; }

    private ConfigurationManager()
    {
        Settings = [];
    }

    public static ConfigurationManager GetInstance()
    {
        configurationManager ??= new();
        return configurationManager;
    }

    public void LoadSettings(string path)
    {
        Console.WriteLine($"Loading settings: {path}");
    }

    public void ChangeSettings(string key, string value)
    {
        Settings[key] = value;
    }
}
