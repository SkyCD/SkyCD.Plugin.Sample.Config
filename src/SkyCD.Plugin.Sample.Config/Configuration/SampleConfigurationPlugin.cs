using System.Collections.Generic;
using SkyCD.Plugin.Sample.Config.Models;
using SkyCD.SDK.UI.Configuration;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.PluginData;
using SkyCD.SDK.UI;

namespace SkyCD.Plugin.Sample.Config.Configuration;

/// <summary>Demonstrates a plugin-owned typed settings collection and an embedded Options page.</summary>
public sealed class SampleConfigurationPlugin : IPluginConfigurationCapability
{
    public SampleConfigurationPlugin(IPluginDatabaseService database, IUserInterfaceService? userInterface = null,
        ITranslationService? translations = null)
    {
        translations?.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(SampleConfigurationPlugin).Assembly,
            "SkyCD.Plugin.Sample.Config.Translations."));
        ConfigurationPages = new Dictionary<string, IPluginConfigurationPage>
        {
            [SampleOptionsPage.PageId] = new SampleOptionsPage(database.GetSettingsCollection<SampleSettings, string>(), userInterface, translations)
        };
    }

    public IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; }
}
