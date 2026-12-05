using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Sample.Config.Configuration;
using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.Plugin.Sample.Config.Tests;

public sealed class SampleConfigurationViewTests
{
    [AvaloniaFact]
    public async Task AcceptReturnsTheEditedGreetingFromThePage()
    {
        var capability = new SampleConfigurationPlugin();
        using var page = await capability.CreatePageAsync(new PluginConfigurationRequest
        {
            ConfigurationId = Assert.Single(capability.Configurations).ConfigurationId
        }, TestContext.Current.CancellationToken);

        var control = Assert.IsAssignableFrom<UserControl>(page.Content);
        control.FindControl<TextBox>("GreetingTextBox")!.Text = "Hello edited";
        var result = await page.AcceptAsync(TestContext.Current.CancellationToken);

        Assert.True(result.Success, result.Error);
        Assert.Equal("Hello edited", result.Settings["greeting"]);
    }
}
