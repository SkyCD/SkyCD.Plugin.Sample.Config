using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Sample.Config.Models;
using SkyCD.SDK.UI.Configuration;
using SkyCD.SDK.Database.PluginData;
using SkyCD.SDK.Localization;
using SkyCD.SDK.UI;

namespace SkyCD.Plugin.Sample.Config.Configuration;

internal sealed class SampleOptionsPage(IPluginSettingsCollection<SampleSettings, string> settings,
    IUserInterfaceService? userInterface, ITranslationService? translations) : IPluginConfigurationPage
{
    internal const string PageId = "sample.configuration.general";
    public string Title
    {
        get
        {
            const string key = "configuration.title";
            return translations?.Format(key) is { } title && title != key ? title : "Sample Configuration";
        }
    }

    public Task OpenAsync(CancellationToken cancellationToken = default) =>
        userInterface?.AvailableConfigurationPages.TryGetValue($"plugin:SkyCD.Plugin.Sample.Configuration/{PageId}", out var page) == true
            ? page.OpenAsync(cancellationToken)
            : Task.CompletedTask;

    public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IPluginConfigurationPageInstance>(new Instance(settings));
    }

    private sealed class Instance : IPluginConfigurationPageInstance
    {
        private readonly IPluginSettingsCollection<SampleSettings, string> settings;
        private readonly SampleConfigurationEditor editor;
        private SampleSettings saved;
        private SampleConfigurationPage? view;

        internal Instance(IPluginSettingsCollection<SampleSettings, string> settings)
        {
            this.settings = settings;
            editor = new SampleConfigurationEditor(settings.Get());
            saved = editor.BuildSettings();
        }

        public object Content => view ??= new SampleConfigurationPage(editor);
        public bool IsChanged => saved != ReadSettings();

        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // The sample imposes no validation constraints.
            return Task.FromResult(true);
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var current = ReadSettings();
            if (saved != current)
            {
                settings.Save(current);
                saved = current;
            }
            return Task.CompletedTask;
        }

        private SampleSettings ReadSettings()
        {
            view?.UpdateDraft();
            return editor.BuildSettings();
        }
    }
}
