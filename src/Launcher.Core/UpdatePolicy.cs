namespace Launcher.Core;

/// <summary>What the launcher does when a new GAME version appears.
///
/// Three settings and not a checkbox, because the two things a player trades off here pull in
/// opposite directions: a download that happens before Play is pressed is the only way Play stays
/// instant, and a download that happens without being asked is the wrong answer on a metered
/// connection. Neither is right for everyone, so both are reachable.</summary>
public static class GameUpdateModes
{
    /// <summary>Say so, download nothing. The whole wait lands on the player at the moment they
    /// wanted to play, which is the point: nothing touches the network until they ask.</summary>
    public const string Notify = "notify";

    /// <summary>The default. Fetch in the background as soon as an update is seen, then ask before
    /// swapping the install. Play stays instant on the old build while it downloads, and the swap —
    /// the part that changes what happens next time the player joins a server — is still a decision.</summary>
    public const string Download = "download";

    /// <summary>Download and install without asking. Steam-shaped, and the reason it is not the
    /// default is that the swap can land in the seconds between reading "ready to play" and
    /// pressing Play.</summary>
    public const string Install = "install";

    /// <summary>Anything unrecognised reads as the shipped default rather than as the most eager
    /// option. A settings file written by a newer launcher, or hand-edited, must never be able to
    /// escalate what this one does behind the player's back.</summary>
    public static string Normalize(string? mode) => mode?.Trim().ToLowerInvariant() switch
    {
        Notify => Notify,
        Install => Install,
        _ => Download,
    };
}

/// <summary>What the launcher does about updates to ITSELF.
///
/// Fully controllable at the player's request, including off. That carries a real hazard and the
/// UI says so: <c>latest.json</c> is a cross-repo contract (README, "The contract with the game
/// repo"), so a launcher pinned far enough behind can end up unable to read the manifest and
/// therefore unable to install the game at all. <see cref="Off"/> still checks and still reports,
/// because a launcher that has silently stopped being able to do its job should at least say so.</summary>
public static class LauncherUpdateModes
{
    /// <summary>The default: fetch and stage a new launcher, then restart into it at a moment that
    /// is not mid-download. Never mid-install — see the restart gate in SelfUpdateService.</summary>
    public const string Automatic = "automatic";

    /// <summary>Check and say so; apply on a button press.</summary>
    public const string Notify = "notify";

    /// <summary>Do not download or apply. Still checks, so the version gap is visible.</summary>
    public const string Off = "off";

    public static string Normalize(string? mode) => mode?.Trim().ToLowerInvariant() switch
    {
        Notify => Notify,
        Off => Off,
        _ => Automatic,
    };
}

/// <summary>How far an update notice is allowed to travel: the banner only, or the tray as well.
///
/// Not asked up front. A player who has just opened the launcher wants to play, and "how should we
/// tell you about updates" means nothing before they have seen one. So the launcher starts with the
/// banner, and the first banner it shows carries a one-line "keep me posted when closed?" question.
/// The answer is what moves the reach off <see cref="Unset"/>.</summary>
public static class NotificationReaches
{
    /// <summary>Not yet chosen. Behaves exactly like <see cref="InApp"/>, and additionally means the
    /// next update banner asks. A schema-1 settings file has no value here and lands on this too.</summary>
    public const string Unset = "unset";

    /// <summary>A banner in the launcher window. No new process, no OS integration, and the player
    /// finds out when they open the launcher — which is when they were going to play anyway.</summary>
    public const string InApp = "in-app";

    /// <summary>The launcher stays in the tray when its window is closed, starts at login, and keeps
    /// checking, so a native notification arrives without the launcher being open. The only reach
    /// that costs a resident process, which is exactly why it is never a default.</summary>
    public const string Background = "background";

    /// <summary>Unrecognised reads as <see cref="InApp"/> — the least reach, never a silent
    /// promotion to a resident process. That includes <c>"system"</c>, a retired reach (desktop
    /// notifications only while the window was open) whose players keep their "answered" state.
    /// Missing/blank stays <see cref="Unset"/> so the banner still asks.</summary>
    public static string Normalize(string? reach) => reach?.Trim().ToLowerInvariant() switch
    {
        null or "" or Unset => Unset,
        Background => Background,
        _ => InApp,
    };

    /// <summary>True once the player has answered the banner's question.</summary>
    public static bool IsChosen(string? reach) => Normalize(reach) != Unset;

    /// <summary>Whether this reach wants an OS-level notification. Only the tray one does: with the
    /// window open, the banner has already said it.</summary>
    public static bool WantsSystemNotifications(string? reach) => Normalize(reach) == Background;

    /// <summary>Whether closing the window should leave the launcher resident.</summary>
    public static bool WantsTray(string? reach) => Normalize(reach) == Background;
}
