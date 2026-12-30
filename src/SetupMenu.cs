using System.Collections.Generic;
using System.Windows.Forms;
using GTA;

namespace MilitaryBattle
{
    /// <summary>
    /// The number-key menu. It is drawn as a subtitle and asks for team, arena and round length.
    /// While a battle is running it only offers to stop it.
    /// </summary>
    internal sealed class SetupMenu
    {
        private enum Step
        {
            Team,
            Arena,
            RoundLength,
            Ready
        }

        private const int ArenasPerPage = 4;
        private const int MaxNameLength = 12;
        private const int MaxSubtitleLength = 99; // the game does not show longer texts

        private const int RedrawIntervalMs = 400;
        private const int SubtitleMs = 2500;

        // Keys are read every frame. A short pause after each press keeps one press from counting several times.
        private const int ToggleCooldownTicks = 30;
        private const int CloseCooldownTicks = 20;
        private const int NumberCooldownTicks = 25;

        private static readonly int[] RoundLengthSeconds = { 300, 600, Battle.Unlimited };

        private readonly IReadOnlyList<BattleLocation> _locations;
        private readonly Battle _battle;

        private Step _step;
        private Team _team;
        private BattleLocation _location;
        private int _roundSeconds;
        private int _page;
        private Blip _blip;

        private int _toggleCooldown;
        private int _numberCooldown;
        private int _lastDrawTime;

        public SetupMenu(IReadOnlyList<BattleLocation> locations, Battle battle)
        {
            _locations = locations;
            _battle = battle;
        }

        public bool IsOpen { get; private set; }

        private int PageCount => (_locations.Count + ArenasPerPage - 1) / ArenasPerPage;

        public void Open()
        {
            IsOpen = true;
            if (!_battle.IsActive) _step = Step.Team;
        }

        /// <summary>F10 opens and closes the menu, Escape and Backspace close it.</summary>
        public void HandleToggleKeys()
        {
            if (_toggleCooldown > 0)
            {
                _toggleCooldown--;
            }
            else if (Keyboard.IsDown(Keys.F10))
            {
                _toggleCooldown = ToggleCooldownTicks;
                if (IsOpen) IsOpen = false;
                else Open();
            }
            else if (IsOpen && (Keyboard.IsDown(Keys.Escape) || Keyboard.IsDown(Keys.Back)))
            {
                _toggleCooldown = CloseCooldownTicks;
                IsOpen = false;
            }
        }

        public void Draw()
        {
            int now = Game.GameTime;
            if (now - _lastDrawTime < RedrawIntervalMs) return;
            _lastDrawTime = now;

            string text = _battle.IsActive ? "MILITARY MOD - Press 1 to STOP GAME  |  F10 = close" : StepText();
            if (text.Length > MaxSubtitleLength) text = text.Substring(0, MaxSubtitleLength - 3) + "...";
            UI.ShowSubtitle(text, SubtitleMs);
        }

        public void HandleNumberKeys()
        {
            if (_numberCooldown > 0)
            {
                _numberCooldown--;
                return;
            }

            for (int number = 0; number <= 9; number++)
            {
                if (!Keyboard.IsDown(Keys.D0 + number)) continue;
                _numberCooldown = NumberCooldownTicks;
                OnNumber(number);
                return;
            }
        }

        private void OnNumber(int number)
        {
            if (_battle.IsActive)
            {
                if (number != 1) return;
                _battle.Stop();
                IsOpen = false;
                return;
            }

            switch (_step)
            {
                case Step.Team:
                    if (number != 1 && number != 2) return;
                    _team = number == 1 ? Team.Usa : Team.Russia;
                    _page = 0;
                    _step = Step.Arena;
                    break;

                case Step.Arena:
                    ChooseArena(number);
                    break;

                case Step.RoundLength:
                    if (number < 1 || number > RoundLengthSeconds.Length) return;
                    _roundSeconds = RoundLengthSeconds[number - 1];
                    _step = Step.Ready;
                    break;

                case Step.Ready:
                    if (number == 1)
                    {
                        RemoveBlip();
                        _battle.Start(_location, _team, _roundSeconds);
                        IsOpen = false;
                    }
                    else if (number == 2)
                    {
                        _step = Step.Team;
                    }
                    break;
            }
        }

        private void ChooseArena(int number)
        {
            if (number == 9 && _page < PageCount - 1)
            {
                _page++;
            }
            else if (number == 0 && _page > 0)
            {
                _page--;
            }
            else if (number >= 1 && number <= ArenasPerPage)
            {
                int index = _page * ArenasPerPage + number - 1;
                if (index >= _locations.Count) return;
                _location = _locations[index];
                ShowOnMap(_location);
                _step = Step.RoundLength;
            }
        }

        private string StepText()
        {
            switch (_step)
            {
                case Step.Team:
                    return "MILITARY MOD - TEAM:  Press 1=USA  2=Russia";
                case Step.Arena:
                    return ArenaText();
                case Step.RoundLength:
                    return "ROUND LENGTH:  Press 1=5min  2=10min  3=Unlimited";
                default:
                    return "READY!  Press 1=START GAME  2=Back to change options";
            }
        }

        private string ArenaText()
        {
            string text = "LOCATION (Pg " + (_page + 1) + "/" + PageCount + "):";
            int first = _page * ArenasPerPage;
            for (int i = 0; i < ArenasPerPage && first + i < _locations.Count; i++)
                text += " " + (i + 1) + "=" + ShortName(_locations[first + i]);

            if (PageCount > 1) text += "  [9=Next 0=Prev]";
            return text;
        }

        /// <summary>Four names have to fit into one subtitle, so the part in brackets is left out.</summary>
        private static string ShortName(BattleLocation location)
        {
            string name = location.Name.Split('(')[0].Trim();
            return name.Length > MaxNameLength ? name.Substring(0, MaxNameLength).TrimEnd() : name;
        }

        private void ShowOnMap(BattleLocation location)
        {
            RemoveBlip();
            _blip = World.CreateBlip(location.Center);
            if (_blip == null) return;

            _blip.Sprite = BlipSprite.Standard;
            _blip.Color = BlipColor.Red;
            _blip.Name = "Battle: " + location.Name;
            _blip.IsShortRange = false;
            _blip.Scale = 1.2f;
        }

        private void RemoveBlip()
        {
            if (_blip != null && _blip.Exists()) _blip.Remove();
            _blip = null;
        }
    }
}
