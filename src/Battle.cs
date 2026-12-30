using System;
using System.Collections.Generic;
using GTA;
using GTA.Math;
using GTA.Native;

namespace MilitaryBattle
{
    internal enum Team
    {
        Usa,
        Russia
    }

    /// <summary>
    /// One round: moves the player to the arena, spawns both sides, sends the waves and cleans up at the end.
    /// </summary>
    internal sealed class Battle
    {
        public const int Unlimited = -1;

        private const int FirstWaveEnemies = 30;
        private const int ExtraEnemiesPerWave = 10;
        private const int MaxTeammates = 4;
        private const int RifleAmmo = 500;

        // Enemies can die while they spawn. Without this pause an empty enemy list would start the next wave at once.
        private const int SpawnGraceMs = 2500;
        private const int NextWaveDelayMs = 4500;

        private const int ModelLoadMs = 500;
        private const int PlayerGroup = 0x6F0783F5; // hash of the game's own "PLAYER" relationship group

        private static readonly string[] VehicleModels = { "crusader", "insurgent", "barracks", "technical" };

        private static readonly string[] CoverModels =
        {
            "prop_barrier_work06a", "prop_mp_barrier_02", "prop_box_ammo01", "prop_barrier_work01a"
        };

        private static readonly Random Rng = new Random();

        private readonly List<Ped> _enemies = new List<Ped>();
        private readonly List<Ped> _teammates = new List<Ped>();
        private readonly List<Entity> _scenery = new List<Entity>();

        private BattleLocation _location;
        private int _enemyGroup;
        private int _teammateGroup;
        private int _wave;
        private int _waveSpawnTime;
        private int _nextWaveTime; // 0 while enemies are alive
        private int _endTime;      // Unlimited when the round has no time limit

        public bool IsActive { get; private set; }

        public void Start(BattleLocation location, Team team, int roundSeconds)
        {
            if (location.EnemySpawnPoints.Count == 0)
            {
                UI.ShowSubtitle("Invalid location (no enemy spawn points).");
                return;
            }

            _location = location;
            CreateRelationshipGroups();
            PreparePlayer(location.FriendlySpawnPoints[0]);

            _wave = 1;
            _endTime = roundSeconds == Unlimited ? Unlimited : Game.GameTime + roundSeconds * 1000;
            IsActive = true;

            SpawnTeammates(team);
            SpawnVehicles();
            SpawnCover();
            SpawnWave();
            UI.ShowSubtitle("Wave " + _wave + " - Defend! Enemies: " + _enemies.Count);
        }

        public void Stop()
        {
            End("Game stopped.");
        }

        /// <summary>Runs once per frame while a round is active and the menu is closed.</summary>
        public void Update()
        {
            Ped player = Game.Player.Character;
            if (player == null || !player.Exists()) return;

            if (player.IsDead)
            {
                End("~r~You died! Wave " + _wave);
                return;
            }

            if (_endTime != Unlimited && Game.GameTime >= _endTime)
            {
                End("~g~Time's up! You survived wave " + _wave);
                return;
            }

            ReleaseDead(_enemies);
            ReleaseDead(_teammates);
            KeepInArena(_enemies);
            KeepInArena(_teammates);

            if (_enemies.Count == 0) StartNextWaveWhenReady();
        }

        private void StartNextWaveWhenReady()
        {
            int now = Game.GameTime;
            if (now < _waveSpawnTime + SpawnGraceMs) return;

            if (_nextWaveTime == 0)
            {
                _nextWaveTime = now + NextWaveDelayMs;
            }
            else if (now >= _nextWaveTime)
            {
                _wave++;
                SpawnWave();
                UI.ShowSubtitle("Wave " + _wave + " - Enemies: " + _enemies.Count);
            }
        }

        private void End(string message)
        {
            DeleteAll(_enemies);
            DeleteAll(_teammates);
            DeleteAll(_scenery);
            IsActive = false;
            UI.ShowSubtitle(message);
        }

        private void CreateRelationshipGroups()
        {
            if (_enemyGroup != 0) return;

            _enemyGroup = World.AddRelationshipGroup("MILITARY_ENEMY");
            _teammateGroup = World.AddRelationshipGroup("MILITARY_FRIENDLY");
            World.SetRelationshipBetweenGroups(Relationship.Hate, _enemyGroup, PlayerGroup);
            World.SetRelationshipBetweenGroups(Relationship.Hate, _enemyGroup, _teammateGroup);
            World.SetRelationshipBetweenGroups(Relationship.Respect, _teammateGroup, PlayerGroup);
        }

        private static void PreparePlayer(Vector3 position)
        {
            Ped player = Game.Player.Character;
            player.Position = position;
            player.Heading = 0f;
            player.Health = player.MaxHealth;
            player.Armor = 100;
        }

        private void SpawnTeammates(Team team)
        {
            var model = new Model(team == Team.Usa ? PedHash.Marine01SMM : PedHash.Marine02SMM);
            if (!Load(model)) return;

            // The first point is where the player stands.
            int count = Math.Min(MaxTeammates, _location.FriendlySpawnPoints.Count - 1);
            for (int i = 1; i <= count; i++)
            {
                Ped ped = SpawnSoldier(model, _location.FriendlySpawnPoints[i], 0f, _teammateGroup, health: 200, armor: 80);
                if (ped != null) _teammates.Add(ped);
            }
            model.MarkAsNoLongerNeeded();
        }

        private void SpawnWave()
        {
            _waveSpawnTime = Game.GameTime;
            _nextWaveTime = 0;

            var model = new Model("s_m_y_blackops_01");
            if (!Load(model)) return;

            int count = FirstWaveEnemies + (_wave - 1) * ExtraEnemiesPerWave;
            for (int i = 0; i < count; i++)
            {
                Vector3 spawnPoint = Pick(_location.EnemySpawnPoints);
                Vector3 position = spawnPoint + RandomOffset(5f, 27f);
                position.Z = GroundHeight(position, spawnPoint.Z) + 0.5f;

                Ped ped = SpawnSoldier(model, position, RandomHeading(), _enemyGroup, health: 80, armor: 25);
                if (ped != null) _enemies.Add(ped);
            }
            model.MarkAsNoLongerNeeded();
        }

        private Ped SpawnSoldier(Model model, Vector3 position, float heading, int group, int health, int armor)
        {
            Ped ped = World.CreatePed(model, position, heading);
            if (ped == null || !ped.Exists()) return null;

            ped.RelationshipGroup = group;
            ped.Weapons.Give(WeaponHash.CarbineRifle, RifleAmmo, true, true);
            ped.Armor = armor;
            ped.Health = health;
            ped.CanRagdoll = false;
            ped.Task.FightAgainstHatedTargets(_location.BoundaryRadius);
            return ped;
        }

        private void SpawnVehicles()
        {
            int count = Rng.Next(2, 5);
            for (int i = 0; i < count; i++)
            {
                var model = new Model(Pick(VehicleModels));
                if (!Load(model)) continue;

                Vector3 position = _location.Center + RandomOffset(0f, _location.BoundaryRadius * 0.56f);
                position.Z = GroundHeight(position, _location.Center.Z) + 1f;
                AddScenery(World.CreateVehicle(model, position, RandomHeading()));
                model.MarkAsNoLongerNeeded();
            }
        }

        private void SpawnCover()
        {
            int count = Rng.Next(8, 13);
            for (int i = 0; i < count; i++)
            {
                var model = new Model(Pick(CoverModels));
                if (!Load(model)) continue;

                Vector3 position = _location.Center + RandomOffset(0f, _location.BoundaryRadius * 0.75f);
                position.Z = GroundHeight(position, _location.Center.Z);
                AddScenery(World.CreateProp(model, position, false, true));
                model.MarkAsNoLongerNeeded();
            }
        }

        private void AddScenery(Entity entity)
        {
            if (entity != null && entity.Exists()) _scenery.Add(entity);
        }

        /// <summary>
        /// Takes dead soldiers off the list and lets the game remove the bodies.
        /// Otherwise the bodies of every wave would stay in the world and use up the limited number of characters.
        /// </summary>
        private static void ReleaseDead(List<Ped> peds)
        {
            peds.RemoveAll(ped =>
            {
                if (!ped.Exists()) return true;
                if (!ped.IsDead) return false;
                ped.MarkAsNoLongerNeeded();
                return true;
            });
        }

        /// <summary>Moves soldiers who leave the arena back to a point just inside its border.</summary>
        private void KeepInArena(List<Ped> peds)
        {
            foreach (Ped ped in peds)
            {
                if (ped.Position.DistanceTo(_location.Center) <= _location.BoundaryRadius) continue;

                Vector3 direction = ped.Position - _location.Center;
                direction.Normalize();
                ped.Position = _location.Center + direction * (_location.BoundaryRadius - 5f);
            }
        }

        private static void DeleteAll<T>(List<T> entities) where T : Entity
        {
            foreach (T entity in entities)
                if (entity.Exists()) entity.Delete();
            entities.Clear();
        }

        private static bool Load(Model model)
        {
            model.Request(ModelLoadMs);
            if (!model.IsLoaded) Script.Wait(100);
            return model.IsLoaded;
        }

        /// <summary>Ground height at a point, or the given height when that part of the map is not loaded yet.</summary>
        private static float GroundHeight(Vector3 position, float fallback)
        {
            float height = World.GetGroundHeight(position);
            return height > 0.1f ? height : fallback;
        }

        private static Vector3 RandomOffset(float minDistance, float maxDistance)
        {
            double angle = Rng.NextDouble() * Math.PI * 2;
            double distance = minDistance + Rng.NextDouble() * (maxDistance - minDistance);
            return new Vector3((float)(Math.Cos(angle) * distance), (float)(Math.Sin(angle) * distance), 0f);
        }

        private static float RandomHeading()
        {
            return (float)(Rng.NextDouble() * 360);
        }

        private static T Pick<T>(IReadOnlyList<T> items)
        {
            return items[Rng.Next(items.Count)];
        }
    }
}
