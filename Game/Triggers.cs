using Apos.Input;
using Microsoft.Xna.Framework.Input;

namespace GameProject
{
    public static class Triggers
    {
        /// <summary>MonoGame reports Android's back gesture as this button.</summary>
        public static ICondition Back = new GamePadCondition(GamePadButton.Back, 0);
        public static ICondition CameraLeft = new KeyboardCondition(Keys.Left);
        public static ICondition CameraRight = new KeyboardCondition(Keys.Right);
        public static ICondition[] PlayerSkills = {
            new KeyboardCondition(Keys.D1),
            new KeyboardCondition(Keys.D2),
            new KeyboardCondition(Keys.D3),
            new KeyboardCondition(Keys.D4),
            new KeyboardCondition(Keys.D5),
        };
        public static ICondition MouseLeftClick = new MouseCondition(MouseButton.LeftButton);
    }
}