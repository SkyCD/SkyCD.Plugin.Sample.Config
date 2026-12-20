using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Sample.Config.Configuration;
using SkyCD.Plugin.Sample.Config.Models;
using Xunit;

namespace SkyCD.Plugin.Sample.Config.Tests;

public sealed class SampleConfigurationViewTests
{
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EditsArePersistedOnlyWhenCommitted(bool commit)
    {
        var database = new SampleSettingsDatabase();
        var original = new SampleSettings { Greeting = "Saved greeting", Signature = "Saved signature" };
        database.Settings.Save(original);
        var capability = new SampleConfigurationPlugin(database);
        var configuration = Assert.Single(capability.ConfigurationPages).Value;
        using (var page = await configuration.CreatePageAsync(TestContext.Current.CancellationToken))
        {
            var control = Assert.IsAssignableFrom<UserControl>(page.Content);
            Assert.Same(control, page.Content);
            var greeting = control.FindControl<TextBox>("GreetingTextBox")!;
            Assert.Equal(original.Greeting, greeting.Text);
            Assert.False(page.IsChanged);
            greeting.Text = "Hello edited";
            Assert.True(page.IsChanged);
            Assert.True(await page.ValidateAsync(TestContext.Current.CancellationToken));
            Assert.Equal(original, database.Settings.Get());
            if (commit)
            {
                await page.CommitAsync(TestContext.Current.CancellationToken);
                Assert.False(page.IsChanged);
            }
        }
        Assert.Equal(commit ? "Hello edited" : original.Greeting, database.Settings.Get().Greeting);
        using var reopened = await configuration.CreatePageAsync(TestContext.Current.CancellationToken);
        var reopenedControl = Assert.IsAssignableFrom<UserControl>(reopened.Content);
        Assert.Equal(database.Settings.Get().Greeting, reopenedControl.FindControl<TextBox>("GreetingTextBox")!.Text);
    }
}
