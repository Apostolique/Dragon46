using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;

namespace GameProject {
    /// <summary>The mouse and the touch screen as one pointer, in stage units.</summary>
    public static class Cursor {
        public static Vector2 Position { get; private set; }
        /// <summary>A mouse button or a finger went up this frame. <see cref="Position"/> is where.</summary>
        public static bool Clicked { get; private set; }
        /// <summary>The player is using a touch screen, so things have to be big enough for a finger.</summary>
        public static bool IsTouch { get; private set; }
        /// <summary>Something is pointing at the screen. A finger that left isn't.</summary>
        public static bool IsPointing { get; private set; }

        public static void Update() {
            bool touching = false;
            bool lifted = false;
            Vector2 screen = Pointer.Position;

            // Any finger can tap, even while a thumb rests on the edge of the screen.
            foreach (TouchLocation touch in InputHelper.NewTouch) {
                if (TouchCondition.Released(touch)) {
                    lifted = true;
                    screen = touch.Position;
                } else if (TouchCondition.Held(touch)) {
                    touching = true;
                    if (!lifted)
                        screen = touch.Position;
                }
            }

            IsTouch = touching || lifted || Pointer.Source == PointerSource.Touch;
            IsPointing = !IsTouch || touching || lifted;
            Clicked = InputHelper.IsActive && (lifted || !IsTouch && Triggers.MouseLeftClick.Released());
            Position = Stage.FromScreen(screen);
        }
    }
}
