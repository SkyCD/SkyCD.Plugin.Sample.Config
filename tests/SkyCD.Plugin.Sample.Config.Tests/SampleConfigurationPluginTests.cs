using System.Reflection;
using System.Threading.Tasks;
using SkyCD.Plugin.Sample.Config.Configuration;
using SkyCD.Plugin.Sample.Config.Models;
using SkyCD.SDK.Attributes;
using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.Plugin.Sample.Config.Tests;

public sealed class SampleConfigurationPluginTests
{
    [Fact]
    public void AssemblyDeclaresConfigurationCapability()
    {
        var pluginId = typeof(SampleConfigurationPlugin).Assembly.GetCustomAttribute<PluginIdAttribute>();
        Assert.Equal("SkyCD.Plugin.Sample.Configuration", pluginId?.Id);
        Assert.True(typeof(IPluginConfigurationCapability).IsAssignableFrom(typeof(SampleConfigurationPlugin)));
        Assert.Single(typeof(SampleConfigurationPlugin).GetConstructors());
    }

    [Fact]
    public void ProvidesGeneralConfigurationPage()
    {
        var descriptor = Assert.Single(new SampleConfigurationPlugin(new SampleSettingsDatabase()).ConfigurationPages);
        Assert.Equal("sample.configuration.general", descriptor.Key);
        Assert.Equal("Sample Configuration", descriptor.Value.Title);
    }

    [Fact]
    public async Task ValidatesAndCommitsWithoutCreatingTheView()
    {
        var database = new SampleSettingsDatabase();
        var stored = new SampleSettings { Greeting = "Custom greeting", Signature = "Custom signature" };
        database.Settings.Save(stored);
        var capability = new SampleConfigurationPlugin(database);
        using var page = await Assert.Single(capability.ConfigurationPages).Value.CreatePageAsync(TestContext.Current.CancellationToken);
        Assert.False(page.IsChanged);
        Assert.True(await page.ValidateAsync(TestContext.Current.CancellationToken));
        await page.CommitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(stored, database.Settings.Get());
        Assert.False(page.IsChanged);
    }
}
