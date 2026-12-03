using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Playnite
{
    /// <summary>
    /// [Personal build] Finds overlay / capture hooks that other programs injected into the Playnite process.
    /// Overlays hooking WPF rendering are the most common cause of stutter, mouse lag and glitches in Playnite.
    /// </summary>
    public static class OverlayDetector
    {
        private class KnownHook
        {
            public string ModulePrefix { get; }
            public string Name { get; }

            public KnownHook(string modulePrefix, string name)
            {
                ModulePrefix = modulePrefix;
                Name = name;
            }
        }

        // Steam overlay (GameOverlayRenderer) is intentionally not listed: it is expected when
        // Playnite is started from Steam (Proton / Steam Deck). Nahimic has its own service check.
        private static readonly KnownHook[] knownHooks = new[]
        {
            new KnownHook("RTSSHooks", "RivaTuner Statistics Server (MSI Afterburner / EVGA Precision OSD)"),
            new KnownHook("DiscordHook", "Discord overlay"),
            new KnownHook("nvspcap", "NVIDIA overlay (ShadowPlay / Instant Replay)"),
            new KnownHook("graphics-hook", "OBS Game Capture"),
        };

        public static List<string> GetInjectedOverlays()
        {
            var result = new List<string>();
            using (var process = Process.GetCurrentProcess())
            {
                foreach (ProcessModule module in process.Modules)
                {
                    var moduleName = module.ModuleName ?? string.Empty;
                    foreach (var hook in knownHooks)
                    {
                        if (moduleName.StartsWith(hook.ModulePrefix, StringComparison.OrdinalIgnoreCase) &&
                            !result.Contains(hook.Name))
                        {
                            result.Add(hook.Name);
                        }
                    }

                    module.Dispose();
                }
            }

            return result;
        }
    }
}
