using System.Collections.Generic;
using GTA.Math;

namespace MilitaryBattle
{
    /// <summary>
    /// A battle arena: center, size and the points where both sides appear.
    /// </summary>
    internal sealed class BattleLocation
    {
        public string Name { get; set; }
        public Vector3 Center { get; set; }

        /// <summary>Soldiers who go further than this from the center are moved back.</summary>
        public float BoundaryRadius { get; set; }

        public List<Vector3> EnemySpawnPoints { get; set; }

        /// <summary>The player starts at the first point, the teammates at the next ones.</summary>
        public List<Vector3> FriendlySpawnPoints { get; set; }

        public static readonly BattleLocation[] BuiltIn =
        {
            new BattleLocation
            {
                Name = "Fort Zancudo (Runway)",
                Center = new Vector3(-2047f, 3132f, 32f),
                BoundaryRadius = 180f,
                EnemySpawnPoints = new List<Vector3>
                {
                    new Vector3(-2150f, 3220f, 32f),
                    new Vector3(-2140f, 3180f, 32f),
                    new Vector3(-2120f, 3140f, 32f),
                    new Vector3(-2080f, 3160f, 32f),
                    new Vector3(-2050f, 3200f, 32f),
                    new Vector3(-1980f, 3180f, 32f),
                    new Vector3(-2000f, 3080f, 32f),
                    new Vector3(-2100f, 3060f, 32f),
                },
                FriendlySpawnPoints = new List<Vector3>
                {
                    new Vector3(-2047f, 3132f, 32f),
                    new Vector3(-2035f, 3140f, 32f),
                    new Vector3(-2055f, 3125f, 32f),
                    new Vector3(-2040f, 3118f, 32f),
                    new Vector3(-2060f, 3145f, 32f),
                }
            },
            new BattleLocation
            {
                Name = "Sandy Shores Airfield",
                Center = new Vector3(1737f, 3299f, 41f),
                BoundaryRadius = 150f,
                EnemySpawnPoints = new List<Vector3>
                {
                    new Vector3(1820f, 3320f, 41f),
                    new Vector3(1800f, 3280f, 41f),
                    new Vector3(1780f, 3250f, 41f),
                    new Vector3(1700f, 3260f, 41f),
                    new Vector3(1680f, 3310f, 41f),
                    new Vector3(1720f, 3340f, 41f),
                },
                FriendlySpawnPoints = new List<Vector3>
                {
                    new Vector3(1737f, 3299f, 41f),
                    new Vector3(1725f, 3305f, 41f),
                    new Vector3(1745f, 3295f, 41f),
                    new Vector3(1732f, 3288f, 41f),
                    new Vector3(1742f, 3310f, 41f),
                }
            },
            new BattleLocation
            {
                Name = "LSIA (Airport)",
                Center = new Vector3(-1037f, -2737f, 20f),
                BoundaryRadius = 200f,
                EnemySpawnPoints = new List<Vector3>
                {
                    new Vector3(-950f, -2700f, 20f),
                    new Vector3(-980f, -2680f, 20f),
                    new Vector3(-1100f, -2720f, 20f),
                    new Vector3(-1080f, -2780f, 20f),
                    new Vector3(-1000f, -2760f, 20f),
                    new Vector3(-1020f, -2710f, 20f),
                    new Vector3(-1060f, -2750f, 20f),
                },
                FriendlySpawnPoints = new List<Vector3>
                {
                    new Vector3(-1037f, -2737f, 20f),
                    new Vector3(-1025f, -2745f, 20f),
                    new Vector3(-1045f, -2730f, 20f),
                    new Vector3(-1032f, -2725f, 20f),
                    new Vector3(-1042f, -2748f, 20f),
                }
            },
            new BattleLocation
            {
                Name = "Vinewood Hills (Ranch)",
                Center = new Vector3(500f, 560f, 115f),
                BoundaryRadius = 120f,
                EnemySpawnPoints = new List<Vector3>
                {
                    new Vector3(560f, 600f, 115f),
                    new Vector3(540f, 530f, 115f),
                    new Vector3(460f, 540f, 115f),
                    new Vector3(480f, 590f, 115f),
                    new Vector3(520f, 520f, 115f),
                    new Vector3(450f, 570f, 115f),
                },
                FriendlySpawnPoints = new List<Vector3>
                {
                    new Vector3(500f, 560f, 115f),
                    new Vector3(490f, 568f, 115f),
                    new Vector3(508f, 555f, 115f),
                    new Vector3(495f, 550f, 115f),
                    new Vector3(505f, 572f, 115f),
                }
            },
        };
    }
}
