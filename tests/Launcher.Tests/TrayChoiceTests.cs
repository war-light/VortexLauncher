using Launcher.Core;
using Launcher.Desktop.ViewModels;
using Xunit;

namespace Launcher.Tests;

/// <summary>The banner's "keep me posted when closed?" answer and the Settings checkbox both go
/// through <see cref="TrayChoice"/>. A fake autostart stands in for the real one, which would write
/// a login entry on the machine running the tests.</summary>
public class TrayChoiceTests
{
    private sealed class FakeAutostart(string? problem = null)
    {
        public List<bool> Calls { get; } = new();

        public string? Set(bool enabled)
        {
            Calls.Add(enabled);
            return problem;
        }
    }

    [Fact]
    public void Yes_keeps_the_launcher_in_the_tray_and_starts_it_at_login()
    {
        var autostart = new FakeAutostart();

        var (settings, problem) = TrayChoice.Apply(new LauncherSettings(), keepInTray: true, autostart.Set);

        Assert.Null(problem);
        Assert.Equal(NotificationReaches.Background, settings.NotificationReach);
        Assert.True(settings.WantsTray);
        Assert.True(settings.StartWithSystem);
        Assert.Equal([true], autostart.Calls);
    }

    [Fact]
    public void No_thanks_is_remembered_and_touches_nothing()
    {
        var autostart = new FakeAutostart();

        var (settings, problem) = TrayChoice.Apply(new LauncherSettings(), keepInTray: false, autostart.Set);

        Assert.Null(problem);
        Assert.Equal(NotificationReaches.InApp, settings.NotificationReach);
        // Answered, so the banner does not ask again.
        Assert.True(settings.HasChosenNotificationReach);
        Assert.False(settings.StartWithSystem);
        Assert.Empty(autostart.Calls); // nothing was registered, so nothing to remove
    }

    [Fact]
    public void Turning_the_tray_off_removes_the_login_entry()
    {
        var autostart = new FakeAutostart();
        var current = new LauncherSettings
        {
            NotificationReach = NotificationReaches.Background,
            StartWithSystem = true,
        };

        var (settings, _) = TrayChoice.Apply(current, keepInTray: false, autostart.Set);

        Assert.False(settings.WantsTray);
        Assert.False(settings.StartWithSystem);
        Assert.Equal([false], autostart.Calls);
    }

    [Fact]
    public void A_login_entry_that_could_not_be_written_is_not_stored_as_written()
    {
        var autostart = new FakeAutostart("Start at login needs an installed launcher.");

        var (settings, problem) = TrayChoice.Apply(new LauncherSettings(), keepInTray: true, autostart.Set);

        // The tray still applies; only the login entry failed, and the file must not claim otherwise.
        Assert.True(settings.WantsTray);
        Assert.False(settings.StartWithSystem);
        Assert.NotNull(problem);
    }

    [Fact]
    public void An_already_registered_entry_is_not_rewritten()
    {
        var autostart = new FakeAutostart();
        var current = new LauncherSettings
        {
            NotificationReach = NotificationReaches.Background,
            StartWithSystem = true,
        };

        var (settings, _) = TrayChoice.Apply(current, keepInTray: true, autostart.Set);

        Assert.True(settings.StartWithSystem);
        Assert.Empty(autostart.Calls);
    }
}
