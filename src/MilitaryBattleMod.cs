using System;
using System.Diagnostics;
using GTA;

namespace MilitaryBattle
{
    /// <summary>
    /// Script entry point. ScriptHookVDotNet creates it after the game has loaded and calls Tick every frame.
    /// </summary>
    public class MilitaryBattleMod : Script
    {
        private const int AutoOpenDelayMs = 3000;
        private const int AutoOpenLimitMs = 15000;

        private readonly Battle _battle = new Battle();
        private readonly SetupMenu _menu;

        private int _startTime;
        private int _playerReadyTime;
        private bool _autoOpenDone;

        public MilitaryBattleMod()
        {
            _menu = new SetupMenu(BattleLocationLoader.LoadAll(), _battle);
            Tick += OnTick;
        }

        private void OnTick(object sender, EventArgs e)
        {
            try
            {
                OpenMenuOnce();
                _menu.HandleToggleKeys();

                if (_menu.IsOpen)
                {
                    _menu.Draw();
                    _menu.HandleNumberKeys();
                }
                else if (_battle.IsActive)
                {
                    _battle.Update();
                }
            }
            catch (Exception ex)
            {
                // An unhandled exception would stop the script for the rest of the game session.
                Trace.WriteLine("MilitaryBattle: " + ex);
            }
        }

        /// <summary>
        /// Opens the menu by itself a few seconds after the player is in the world, so no key is needed the first time.
        /// </summary>
        private void OpenMenuOnce()
        {
            if (_autoOpenDone) return;

            int now = Game.GameTime;
            if (_startTime == 0) _startTime = now;
            if (_playerReadyTime == 0 && Game.Player.Character != null && Game.Player.Character.Exists())
                _playerReadyTime = now;

            bool playerIsReady = _playerReadyTime > 0 && now >= _playerReadyTime + AutoOpenDelayMs;
            if (!playerIsReady && now < _startTime + AutoOpenLimitMs) return;

            _autoOpenDone = true;
            UI.ShowSubtitle("Military Battle Mod - Menu opening. Press F10 to open again.", AutoOpenDelayMs);
            _menu.Open();
        }
    }
}
