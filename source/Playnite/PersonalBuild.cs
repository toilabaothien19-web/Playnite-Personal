using System;
using System.Reflection;

namespace Playnite
{
    /// <summary>
    /// [Personal build] Everything that keeps this Desktop-only build separate from an official
    /// Playnite installation lives here: names of the instance mutex, the command pipe and data folders.
    /// The official build uses "PlayniteInstaceMutex", "net.pipe://localhost/PlaynitePipe" and "Playnite".
    /// </summary>
    public static class PersonalBuild
    {
        private const string DefaultProductName = "Playnite Personal";
        private const string DesktopAssemblyName = "Playnite.DesktopApp";

        /// <summary>
        /// Display name of this build. Comes from the PersonalProductName property in Playnite.DesktopApp.csproj
        /// (compiled into AssemblyProduct of the executable), so the name only needs to be changed in one place.
        /// </summary>
        public static string ProductName { get; } = GetProductName();

        /// <summary>
        /// Named mutex used to detect an already running instance of this build.
        /// </summary>
        public const string InstanceMutexName = "PlaynitePersonalInstanceMutex";

        /// <summary>
        /// WCF named pipe used to pass command line requests to an already running instance of this build.
        /// Hardcoded on purpose (not read from Common.config) so that copying the official Common.config
        /// next to this build can't make it talk to an official instance.
        /// </summary>
        public const string PipeEndpoint = "net.pipe://localhost/PlaynitePersonalPipe";

        /// <summary>
        /// Folder name used under %AppData% (non-portable mode) and %TEMP%.
        /// </summary>
        public const string DataDirName = "PlaynitePersonal";

        private static string GetProductName()
        {
            try
            {
                var entry = Assembly.GetEntryAssembly();
                if (entry?.GetName().Name != DesktopAssemblyName)
                {
                    return DefaultProductName;
                }

                var product = entry.GetCustomAttribute<AssemblyProductAttribute>()?.Product;
                return string.IsNullOrWhiteSpace(product) ? DefaultProductName : product.Trim();
            }
            catch
            {
                return DefaultProductName;
            }
        }
    }
}
