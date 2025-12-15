using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace CharacterReroll;

public class Configuration(string path) : IConfiguration
{
    private readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile(path).Build();

    string? IConfiguration.this[string key] { get => _configuration[key]; set => _configuration[key] = value; }
    IEnumerable<IConfigurationSection> IConfiguration.GetChildren() => _configuration.GetChildren();
    IChangeToken IConfiguration.GetReloadToken() => _configuration.GetReloadToken();
    IConfigurationSection IConfiguration.GetSection(string key) => _configuration.GetSection(key);


    private IConfigurationSection? _general;
    public IConfigurationSection General => _general ??= _configuration.GetSection("General");

    public string GetGeneralValue(string key) => General[key] ?? string.Empty;
    public string System
    {
        get => GetGeneralValue("System");
        set => General["System"] = value;
    }
    public int ThreadNumber
    {
        get => int.TryParse(GetGeneralValue("ThreadNumber"), out int result) ? result : 1;
        set => General["ThreadNumber"] = value.ToString();
    }
    public int MaxRerollCount
    {
        get => int.TryParse(GetGeneralValue("MaxRerollCount"), out int result) ? result : 0;
        set => General["MaxRerollCount"] = value.ToString();
    }
    public bool ChainMode
    {
        get => bool.TryParse(GetGeneralValue("ChainMode"), out bool result) && result;
        set => General["ChainMode"] = value.ToString();
    }
    public int ZipCount
    {
        get => int.TryParse(GetGeneralValue("ZipCount"), out int result) ? result : 100;
        set => General["ZipCount"] = value.ToString();
    }


    private IConfigurationSection? _system_options;
    public IConfigurationSection SystemOptions => _system_options ??= _configuration.GetSection("SystemOptions");

    public IConfigurationSection CurrentSystemOption => SystemOptions.GetSection(System);
    public string GetCurrentSystemOptionValue(string key) => CurrentSystemOption[key] ?? string.Empty;
    public void SetCurrentSystemOptionValue(string key, string value) => CurrentSystemOption[key] = value;
}
