using SkyCD.SDK.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SkyCD.Plugin.Sample.Config.Configuration;
using SkyCD.SDK.Capabilities.Configuration;
using System.Reflection;
using SkyCD.SDK.Attributes;
using SkyCD.SDK.Localization;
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
    public void ProvidesGeneralConfigurationDescriptor()
    {
        var descriptor = Assert.Single(new SampleConfigurationPlugin().Configurations);

        Assert.Equal("sample.configuration.general", descriptor.ConfigurationId);
        Assert.Equal("Sample Configuration", descriptor.Title);
    }

    [Theory]
    [InlineData(null, null, SampleConfigurationEditor.DefaultGreeting, SampleConfigurationEditor.DefaultSignature)]
    [InlineData("Custom greeting", "Custom signature", "Custom greeting", "Custom signature")]
    public async Task AcceptReturnsSettingsWithoutCreatingTheView(
        string? greeting, string? signature, string expectedGreeting, string expectedSignature)
    {
        var plugin = new SampleConfigurationPlugin();
        using var page = await plugin.CreatePageAsync(new PluginConfigurationRequest
        {
            ConfigurationId = "sample.configuration.general",
            CurrentSettings = new Dictionary<string, string?>
            {
                [SampleConfigurationEditor.GreetingKey] = greeting,
                [SampleConfigurationEditor.SignatureKey] = signature
            }
        }, TestContext.Current.CancellationToken);

        var result = await page.AcceptAsync(TestContext.Current.CancellationToken);

        Assert.True(result.Success, result.Error);
        Assert.Equal(expectedGreeting, result.Settings![SampleConfigurationEditor.GreetingKey]);
        Assert.Equal(expectedSignature, result.Settings[SampleConfigurationEditor.SignatureKey]);
    }

    [Fact]
    public async Task DisposedPageRejectsAcceptanceWithoutCreatingTheView()
    {
        var plugin = new SampleConfigurationPlugin();
        using var page = await plugin.CreatePageAsync(new PluginConfigurationRequest
        {
            ConfigurationId = "sample.configuration.general"
        }, TestContext.Current.CancellationToken);
        page.Dispose();

        Assert.Throws<ObjectDisposedException>(() => { _ = page.AcceptAsync(TestContext.Current.CancellationToken); });
    }

    [Fact]
    public async Task UnsupportedRequestUsesThePluginCatalogAndKeepsTheId()
    {
        const string id = "sample.unknown";
        var translations = new LithuanianTranslations();
        var plugin = new SampleConfigurationPlugin(translations);
        using var page = await plugin.CreatePageAsync(new PluginConfigurationRequest { ConfigurationId = id },
            TestContext.Current.CancellationToken);
        var result = await page.AcceptAsync(TestContext.Current.CancellationToken);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(translations.Catalog);
        Assert.Contains("unsupported_configuration:", catalog.GetCatalog("en"));
        Assert.Contains("unsupported_configuration:", catalog.GetCatalog("lt"));
        Assert.False(result.Success);
        Assert.Equal($"Nepalaikoma konfigūracija „{id}“.", result.Error);
    }

    private sealed class LithuanianTranslations : ITranslationService
    {
        public EmbeddedTranslationCatalog? Catalog { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Catalog = catalog;

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();

        public IReadOnlyDictionary<string, string> GetTranslations() => new Dictionary<string, string>();

        public string Format(string key, params object[] arguments) => key == "errors.unsupported_configuration"
            ? $"Nepalaikoma konfigūracija „{arguments[0]}“."
            : key;
    }
}
