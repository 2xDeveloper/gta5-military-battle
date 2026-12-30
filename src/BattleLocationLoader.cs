using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using GTA.Math;

namespace MilitaryBattle
{
    /// <summary>
    /// Adds custom battle locations from XML files in the "Locations" folder next to the mod.
    /// The format is shown in Locations/ExampleMap.xml.
    /// </summary>
    internal static class BattleLocationLoader
    {
        private const float DefaultRadius = 150f;

        /// <summary>Returns the built-in locations followed by the custom ones. A broken file is skipped.</summary>
        public static List<BattleLocation> LoadAll()
        {
            var locations = new List<BattleLocation>(BattleLocation.BuiltIn);
            foreach (string path in FindLocationFiles())
            {
                try
                {
                    BattleLocation location = Load(path);
                    if (location != null) locations.Add(location);
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("MilitaryBattle: could not load " + path + ": " + ex.Message);
                }
            }
            return locations;
        }

        private static string[] FindLocationFiles()
        {
            // ScriptHookVDotNet runs a copy of the DLL from a cache folder, so Assembly.Location is the wrong place to look.
            // The code base is still the file in the scripts folder.
            string modFile = new Uri(Assembly.GetExecutingAssembly().EscapedCodeBase).LocalPath;
            string folder = Path.Combine(Path.GetDirectoryName(modFile), "Locations");
            return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.xml") : new string[0];
        }

        private static BattleLocation Load(string path)
        {
            XElement root = XDocument.Load(path).Root;
            XElement center = root.Element("Center");
            if (root.Name != "BattleMap" || center == null) return null;

            float radius = (float?)root.Element("BoundaryRadius") ?? DefaultRadius;
            var location = new BattleLocation
            {
                Name = ((string)root.Element("Name") ?? Path.GetFileNameWithoutExtension(path)).Trim(),
                Center = ParsePoint(center),
                BoundaryRadius = radius > 0 ? radius : DefaultRadius,
                EnemySpawnPoints = ParsePoints(root.Element("EnemySpawnPoints")),
                FriendlySpawnPoints = ParsePoints(root.Element("FriendlySpawnPoints"))
            };

            if (location.FriendlySpawnPoints.Count == 0)
                location.FriendlySpawnPoints.Add(location.Center);
            return location;
        }

        private static List<Vector3> ParsePoints(XElement container)
        {
            return container == null
                ? new List<Vector3>()
                : container.Elements("Point").Select(ParsePoint).ToList();
        }

        private static Vector3 ParsePoint(XElement point)
        {
            return new Vector3(
                (float?)point.Attribute("X") ?? 0f,
                (float?)point.Attribute("Y") ?? 0f,
                (float?)point.Attribute("Z") ?? 0f);
        }
    }
}
