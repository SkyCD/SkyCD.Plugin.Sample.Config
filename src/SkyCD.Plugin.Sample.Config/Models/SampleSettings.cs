using SkyCD.SDK.Database.Collections;

namespace SkyCD.Plugin.Sample.Config.Models;

public sealed record SampleSettings : IModel<string>
{
    public string Id => "settings";
    public string Greeting { get; init; } = "Hello from SkyCD";
    public string Signature { get; init; } = "Sample configuration plugin";
}
