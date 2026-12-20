using SkyCD.Plugin.Sample.Config.Models;

namespace SkyCD.Plugin.Sample.Config.Configuration;

/// <summary>Editable state of the sample configuration surface.</summary>
public sealed class SampleConfigurationEditor
{
    public SampleConfigurationEditor(SampleSettings? settings = null)
    {
        var defaults = new SampleSettings();
        Greeting = string.IsNullOrWhiteSpace(settings?.Greeting) ? defaults.Greeting : settings.Greeting;
        Signature = string.IsNullOrWhiteSpace(settings?.Signature) ? defaults.Signature : settings.Signature;
    }

    public string Greeting { get; set; }
    public string Signature { get; set; }

    public SampleSettings BuildSettings() => new() { Greeting = Greeting, Signature = Signature };
}
