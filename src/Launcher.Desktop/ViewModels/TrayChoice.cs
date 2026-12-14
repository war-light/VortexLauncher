using Launcher.Core;

namespace Launcher.Desktop.ViewModels;

/// <summary>"Keep running in the tray to tell me about updates" — answered from the first update
/// banner or from Settings, and applied the same way from both.
///
/// The tray and starting at login are one switch. A tray launcher that does not come back after a
/// reboot only hears about updates for as long as the session that opened it lasts, which is the
/// banner with extra steps.</summary>
public static class TrayChoice
{
    /// <summary>The settings with the choice applied, plus a sentence if the login entry could not
    /// be written. The entry is only touched when its state has to change.</summary>
    /// <param name="setAutostart">Seam for tests; defaults to <see cref="Autostart.Set"/>.</param>
    public static (LauncherSettings Settings, string? Problem) Apply(
        LauncherSettings current, bool keepInTray, Func<bool, string?>? setAutostart = null)
    {
        var registered = current.StartWithSystem && current.WantsTray;
        var problem = keepInTray != registered
            ? (setAutostart ?? Autostart.Set)(keepInTray)
            : null;

        return (current with
        {
            NotificationReach = keepInTray ? NotificationReaches.Background : NotificationReaches.InApp,
            // Never store true for an entry that was not written, or the next load would claim the
            // launcher starts at login when nothing registered it.
            StartWithSystem = keepInTray && problem is null,
        }, problem);
    }
}
