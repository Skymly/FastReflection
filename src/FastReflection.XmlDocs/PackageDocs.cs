using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Versioning;
using NuGet.Versioning;

namespace FastReflection.XmlDocs
{
    internal static class PackageDocs
    {
        private readonly struct Asset
        {
            internal readonly NuGetVersion Version;
            internal readonly string Xml;
            internal readonly string Dll;
            internal readonly string Framework;

            internal Asset(NuGetVersion version, string xml, string dll, string framework)
            {
                Version = version;
                Xml = xml;
                Dll = dll;
                Framework = framework;
            }
        }

        private static readonly ConcurrentDictionary<string, Lazy<ILookup<string, Asset>>> Indexes = new(StringComparer.Ordinal);

        internal static string? Resolve(Assembly assembly, string fileName)
        {
            var root = Environment.GetEnvironmentVariable("NUGET_PACKAGES");
            if (string.IsNullOrEmpty(root))
                root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
            root = Path.GetFullPath(root);
            var identity = assembly.GetName();
            var framework = Framework(assembly);
            var package = Path.Combine(root, identity.Name!.ToLowerInvariant());
            var versions = Directories(package)
                .Select(path => (Path: path, Version: ParseVersion(path)))
                .Where(item => item.Version != null)
                .OrderByDescending(item => item.Version!, VersionComparer.VersionRelease)
                .ThenBy(item => item.Path, StringComparer.Ordinal);
            foreach (var version in versions)
            {
                var match = FindFiles(version.Path, fileName)
                    .OrderByDescending(path => MatchesFramework(Path.GetFileName(Path.GetDirectoryName(path)), framework))
                    .ThenBy(path => path, StringComparer.Ordinal)
                    .FirstOrDefault();
                if (match != null) return match;
            }

            var index = Indexes.GetOrAdd(root, path => new Lazy<ILookup<string, Asset>>(() => BuildIndex(path))).Value;
            foreach (var asset in index[identity.Name!]
                .OrderByDescending(item => item.Version, VersionComparer.VersionRelease)
                .ThenByDescending(item => MatchesFramework(item.Framework, framework))
                .ThenBy(item => item.Xml, StringComparer.Ordinal))
            {
                if (MatchesIdentity(asset.Dll, identity)) return asset.Xml;
            }
            return null;
        }

        private static ILookup<string, Asset> BuildIndex(string root)
        {
            var assets = new List<Asset>();
            foreach (var package in Directories(root))
            foreach (var versionDirectory in Directories(package))
            {
                var version = ParseVersion(versionDirectory);
                if (version == null) continue;
                foreach (var kind in new[] { "lib", "ref" })
                foreach (var framework in Directories(Path.Combine(versionDirectory, kind)))
                foreach (var xml in Files(framework, "*.xml"))
                {
                    var dll = Path.ChangeExtension(xml, ".dll");
                    if (File.Exists(dll))
                        assets.Add(new Asset(version, xml, dll, Path.GetFileName(framework)));
                }
            }
            return assets.ToLookup(asset => Path.GetFileNameWithoutExtension(asset.Xml), StringComparer.OrdinalIgnoreCase);
        }

        private static NuGetVersion? ParseVersion(string path)
            => NuGetVersion.TryParse(Path.GetFileName(path), out var version) ? version : null;

        private static bool MatchesFramework(string? candidate, string? framework)
            => framework != null && string.Equals(candidate, framework, StringComparison.OrdinalIgnoreCase);

        private static string? Framework(Assembly assembly)
        {
            var name = assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName;
            if (name == null) return null;
            FrameworkName framework;
            try { framework = new FrameworkName(name); }
            catch (ArgumentException) { return null; }
            var version = framework.Version;
            return framework.Identifier switch
            {
                ".NETFramework" => "net" + version.ToString().Replace(".", ""),
                ".NETStandard" => $"netstandard{version.Major}.{version.Minor}",
                ".NETCoreApp" when version.Major >= 5 => $"net{version.Major}.{version.Minor}",
                ".NETCoreApp" => $"netcoreapp{version.Major}.{version.Minor}",
                _ => null
            };
        }

        private static bool MatchesIdentity(string path, AssemblyName expected)
        {
            try
            {
                var actual = AssemblyName.GetAssemblyName(path);
                return string.Equals(actual.Name, expected.Name, StringComparison.OrdinalIgnoreCase)
                    && (actual.GetPublicKeyToken() ?? Array.Empty<byte>()).SequenceEqual(expected.GetPublicKeyToken() ?? Array.Empty<byte>());
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or BadImageFormatException or System.Security.SecurityException)
            {
                return false;
            }
        }

        private static IEnumerable<string> FindFiles(string directory, string name)
        {
            var pending = new Stack<string>();
            pending.Push(directory);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                foreach (var file in Files(current, name)) yield return file;
                foreach (var child in Directories(current))
                {
                    FileAttributes attributes;
                    try { attributes = File.GetAttributes(child); }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { continue; }
                    if ((attributes & FileAttributes.ReparsePoint) == 0) pending.Push(child);
                }
            }
        }

        private static string[] Directories(string path)
        {
            try { return Directory.GetDirectories(path); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { return Array.Empty<string>(); }
        }

        private static string[] Files(string path, string pattern)
        {
            try { return Directory.GetFiles(path, pattern); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { return Array.Empty<string>(); }
        }
    }
}
