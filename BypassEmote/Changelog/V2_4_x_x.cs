using Dalamud.Interface;
using NoireLib.Changelog;
using NoireLib.UI;
using System.Collections.Generic;

namespace BypassEmote.Changelog.Versions;

public class V2_4_x_x : BaseChangelogVersion
{
    private static readonly NoireMotion MalouMotion = NoireMotion.Create()
        .Scaling(0.97f, 1.04f, 0.45f)
        .Rocking(2.5f, 0.35f);

    public override List<ChangelogVersion> GetVersions() => new()
    {
        CreateV2_4_0_1(),
        CreateV2_4_0_3(),
        CreateV2_4_0_4(),
    };

    private static ChangelogVersion CreateV2_4_0_1()
        => new ChangelogVersion
        {
            Version = new(2, 4, 0, 1),
            Date = "26-09-2026",
            Title = "New interface & translations",
            TitleColor = Blue,
            Description = "Adds a brand new interface, translations, shows your locked emotes in the game's own emote window and fix some issues with modded animations.",
            Entries = new List<ChangelogEntry>
            {
                Header("New Features", Orange, 0, FontAwesomeIcon.Star),
                Entry("Added a brand new interface, which is now the default one.\n" +
                    "Every window has been redesigned: the main UI, the settings, \"Create a mod\", the hotbar assignment, the changelog and the logs.\n" +
                    "If you prefer the old look, you can switch back to the classic interface at any time in the settings.", Orange, 1, FontAwesomeIcon.PaintBrush, White),
                EntryBullet("Added a preview popup next to the main UI. Click an emote to make it appear. In Emote Swap mode, it will show you which of your emotes " +
                    "it will play through, offer you to play it, add it to your favorites, block it, assign it to a hotbar or play it on your minion, pet or chocobo.\n" +
                    "Double click an emote to play it right away. You can turn the popup off in the settings.", White, 1),
                EntryBullet("The new interface has its own window settings, click the Window Options button next to the close button. " +
                    "It allows you to adjust opacity, text size, make the plugin always on top, click through, lock its position, its width and/or height, " +
                    "and make the windows stay visible in gpose, when the UI is hidden, during cutscenes, or when the game hides its own UI.", White, 1),
                EntryBullet("Added a \"Compact rows\" option to make the emote list smaller. On by default.", White, 1),
                Separator(),
                Entry("Added translations.\nThe plugin is now available in French, German, Japanese, Korean and Simplified Chinese." +
                    "You can pick your language in the settings.", Green, 1, FontAwesomeIcon.Language, White),
                EntryBullet("Added a translation editor, accessible from the settings. You can translate the plugin in game, see your changes live and save them.\n" +
                    "Translations or improvements are very much welcome. Please open an issue or a pull request on the plugin's GitHub if you'd like to contribute.", Orange, 1),
                Separator(),
                Entry("Locked emotes are now listed in the game's own emote window.\n" +
                    "You can search locked emotes and use them from there. Also added an option to grey or un-grey them from your hotbars, " +
                    "and this applies to the Emote game window as well.", Orange, 1, FontAwesomeIcon.List, White),
                EntryBullet("/be sync now also restarts the sounds and VFXs of your emotes in Emote Swap mode as well, try it!", Orange, 1),
                EntryBullet("/belogs now exports more information, to help figuring out what went wrong.", White, 1),
                Separator(),
                EffectEntryBullet("Added Malou. Please take good care of him.", NoireGradient.Rainbow, MalouMotion, 1),
                Separator(),
                Header("Bug fixes", LightRed, 0, FontAwesomeIcon.Bug),
                EntryBullet("Fixed mods that replace an emote's timeline (.tmb) files not being taken into account by Emote Swap.", LightRed, 1),
                EntryBullet("Fixed swapped animations parsing in VFXEditor.", White, 1),
                EntryBullet("Fixed bypassing emotes from your hotbars on the Chinese client.", White, 1),
                EntryBullet("Fixed Japanese, Korean and Chinese characters showing as \"?\" in emote names and translations.", White, 1),
                EntryBullet("Fixed blurry text in the new interface.", White, 1),
                EntryBullet("Fixed the window options (visible in gpose, when the UI is hidden, during cutscenes...) " +
                    "not applying to windows that had not been opened yet.", White, 1),
                EntryBullet("Fixed the preview popup filling the log with the same line every second.", White, 1),
                EntryBullet("Fixed an error when the list of swapped emotes was read while being saved.", White, 1),
                EntryBullet("Various bug fixes over the versions.", White, 1),
                Separator(),
                Header("Technical Changes", Blue, 0, FontAwesomeIcon.Wrench),
                EntryBullet("Both interfaces are now built on NoireLib's new interface system.", Blue, 1),
                EntryBullet("Updated to the latest Penumbra API.", White, 1),
                EntryBullet("Swapping an emote is now slightly faster.", White, 1),
                EntryBullet("Changing the language, the text size or the interface is now instant.", White, 1),
                EntryBullet("Fonts are now prepared in the background when the plugin loads and cached on disk, so windows open right away.", White, 1),
                EntryBullet("The new interface uses less video memory while the classic interface is active.", White, 1),
                EntryBullet("Reduced the stutter when opening a window for the first time, and the new interface takes less time to draw.", White, 1),
                EntryBullet("The plugin's help in the plugin installer now follows the plugin's language.", White, 1),
                EntryBullet("Removed the outdated mod writer.", White, 1),
                EntryBullet("Various technical enhancements.", White, 1),
            }
        };

    private static ChangelogVersion CreateV2_4_0_3()
        => new ChangelogVersion
        {
            Version = new(2, 4, 0, 3),
            Date = "06-11-2026",
            Title = "Sync fixes",
            TitleColor = Blue,
            Description = "Fixes /be sync, keeps the generated mod when you log out and simplifies \"Loops on idle poses\".",
            Entries = new List<ChangelogEntry>
            {
                Header("New Features", Orange, 0, FontAwesomeIcon.Star),
                EntryBullet("Added \"Disable the mod on logout and unload\" to the settings.\n" +
                    "With it on, the generated Penumbra mod is disabled when you log out or unload the plugin.\n" +
                    "It is off by default, the generated mod now stays enabled when you log out or unload the plugin.", Orange, 1),
                Entry("Reworked /be sync.\n" +
                    "Every character now syncs the same way, and VFXs and sounds sync should now be fixed.", Orange, 1, FontAwesomeIcon.SyncAlt, White),
                EntryBullet("Syncing during an emote's intro now restarts the intro instead of skipping to the loop.", White, 1),
                Separator(),
                Header("Bug fixes", LightRed, 0, FontAwesomeIcon.Bug),
                EntryBullet("Fixed /be sync not restarting the sounds of loop emotes when the loop has completed once.", LightRed, 1),
                Separator(),
                Header("Technical Changes", Blue, 0, FontAwesomeIcon.Wrench),
                EntryBullet("Removed \"Only when nothing else fits\" from \"Loops on idle poses\". " +
                    "It is now either \"Never\" or \"Allowed\", and \"Allowed\" is the default.", Blue, 1),
                EntryBullet("Rewrote some of the settings descriptions to make them clearer.", White, 1),
                EntryBullet("Various technical enhancements.", White, 1),
            }
        };

    private static ChangelogVersion CreateV2_4_0_4()
        => new ChangelogVersion
        {
            Version = new(2, 4, 0, 4),
            Date = "28-12-2026",
            Title = "Cache break fixes",
            TitleColor = Blue,
            Description = "Fixes \"Always cache-break\" not working every time.",
            Entries = new List<ChangelogEntry>
            {
                Header("Bug fixes", LightRed, 0, FontAwesomeIcon.Bug),
                EntryBullet("Fixed \"Always cache-break\" sometimes playing the old loop of an emote with an intro after a mod change.", LightRed, 1),
                EntryBullet("Fixed swapped emotes sometimes playing the old loop for the same reason.", White, 1),
            }
        };
}
