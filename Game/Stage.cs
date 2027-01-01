using System;
using Apos.Camera;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameProject {
    /// <summary>
    /// The 1600x900 area the game is laid out in, scaled to fit any screen. A wider screen sees more
    /// of the forest on both sides and a taller one sees more sky, so the ground stays at the bottom.
    /// </summary>
    public class Stage : IVirtualViewport {
        public const int Width = 1600;
        public const int Height = 900;

        public Stage(GraphicsDevice graphicsDevice, GameWindow window) {
            _graphicsDevice = graphicsDevice;
            _window = window;

            _window.ClientSizeChanged += OnSizeChanged;
            _graphicsDevice.DeviceReset += OnSizeChanged;
            OnSizeChanged(this, EventArgs.Empty);
        }

        /// <summary>From stage units to screen pixels.</summary>
        public static Matrix View { get; private set; } = Matrix.Identity;

        public static Vector2 FromScreen(Vector2 pixels) {
            return Vector2.Transform(pixels, Matrix.Invert(View));
        }

        public void Dispose() {
            _window.ClientSizeChanged -= OnSizeChanged;
            _graphicsDevice.DeviceReset -= OnSizeChanged;
        }

        int IVirtualViewport.X => 0;
        int IVirtualViewport.Y => 0;
        int IVirtualViewport.Width => _viewport.Width;
        int IVirtualViewport.Height => _viewport.Height;

        public Vector2 XY => Vector2.Zero;
        public Vector2 Origin { get; private set; }

        public float VirtualWidth { get; private set; }
        public float VirtualHeight { get; private set; }

        public Matrix Transform(Matrix view) {
            return view * Matrix.CreateScale(_scale, _scale, 1f);
        }

        public void Set() {
            _oldViewport = _graphicsDevice.Viewport;
            _graphicsDevice.Viewport = _viewport;
        }
        public void Reset() {
            _graphicsDevice.Viewport = _oldViewport;
        }

        private void OnSizeChanged(object sender, EventArgs e) {
            var screen = _graphicsDevice.PresentationParameters;
            // A minimized window has no size.
            if (screen.BackBufferWidth <= 0 || screen.BackBufferHeight <= 0)
                return;

            _viewport = new Viewport(0, 0, screen.BackBufferWidth, screen.BackBufferHeight);
            _scale = Math.Min(_viewport.Width / (float)Width, _viewport.Height / (float)Height);

            VirtualWidth = _viewport.Width / _scale;
            VirtualHeight = _viewport.Height / _scale;
            Origin = new Vector2(VirtualWidth / 2f, VirtualHeight - Height / 2f);

            View = Transform(Matrix.CreateTranslation((VirtualWidth - Width) / 2f, VirtualHeight - Height, 0f));
        }

        private GraphicsDevice _graphicsDevice;
        private GameWindow _window;
        private Viewport _viewport;
        private Viewport _oldViewport;
        private float _scale = 1f;
    }
}
