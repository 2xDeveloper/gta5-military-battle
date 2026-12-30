using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MilitaryBattle
{
    internal static class Keyboard
    {
        private const int PressedBit = 0x8000;

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        public static bool IsDown(Keys key)
        {
            return (GetAsyncKeyState((int)key) & PressedBit) != 0;
        }
    }
}
