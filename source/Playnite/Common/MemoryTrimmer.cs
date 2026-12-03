using Playnite.SDK;
using System;
using System.Diagnostics;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Playnite.Common
{
    /// <summary>
    /// [Personal build] Gives memory back to the system while Playnite isn't visible
    /// (minimized, in the tray, or while a game is running), so the game gets the RAM.
    /// </summary>
    public static class MemoryTrimmer
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private static int trimRunning = 0;

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

        /// <summary>
        /// Compacts the managed heap (including the large object heap, where bitmaps live) and trims the working set.
        /// Runs on a background thread; concurrent calls are ignored.
        /// </summary>
        public static void TrimInBackground()
        {
            if (System.Threading.Interlocked.Exchange(ref trimRunning, 1) == 1)
            {
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    var before = GetWorkingSet();
                    GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
                    GC.Collect(2, GCCollectionMode.Forced, true, true);
                    GC.WaitForPendingFinalizers();
                    GC.Collect(2, GCCollectionMode.Forced, true, true);

                    using (var process = Process.GetCurrentProcess())
                    {
                        EmptyWorkingSet(process.Handle);
                    }

                    logger.Info($"Trimmed memory while hidden: working set {before / 1024 / 1024} MB -> {GetWorkingSet() / 1024 / 1024} MB");
                }
                catch (Exception e)
                {
                    logger.Error(e, "Failed to trim memory.");
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref trimRunning, 0);
                }
            });
        }

        private static long GetWorkingSet()
        {
            using (var process = Process.GetCurrentProcess())
            {
                return process.WorkingSet64;
            }
        }
    }
}
