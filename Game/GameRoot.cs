using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Apos.Input;

namespace GameProject {
    public class GameRoot : Game
    {
        public static GameRoot Instance;

        /// <summary>A page can't close itself, and phones have their own way to leave a game.</summary>
        public static readonly bool CanExit = !OperatingSystem.IsBrowser() && !OperatingSystem.IsAndroid();

        protected GameState _currentState;
        protected GraphicsDeviceManager _graphics;
        protected SpriteBatch _spriteBatch;

        public Backgrounds Backgrounds;
        public Foregrounds Foregrounds;

        public GameRoot()
        {
            Instance = this;

            _graphics = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef,
            };

            IsMouseVisible = true;
            Content.RootDirectory = "Content";
        }

        ~GameRoot()
        {
            Cleanup();
        }

        public void ExitGame()
        {
            Cleanup();
            Exit();
        }

        public void Cleanup()
        {
            UIHelper.Cleanup();
        }

        protected override void Initialize()
        {
            Window.AllowUserResizing = true;

            // Android puts black bars around any other size than the screen's.
            if (OperatingSystem.IsAndroid())
            {
                var screen = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
                _graphics.PreferredBackBufferWidth = Math.Max(screen.Width, screen.Height);
                _graphics.PreferredBackBufferHeight = Math.Min(screen.Width, screen.Height);
                _graphics.IsFullScreen = true;
            }
            else
            {
                _graphics.PreferredBackBufferWidth = Stage.Width;
                _graphics.PreferredBackBufferHeight = Stage.Height;
            }
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            InputHelper.Setup(this);
            Database.Load();
            Assets.Setup(Content);
            UIHelper.Setup(GraphicsDevice);
            CameraWrapper.Setup(GraphicsDevice, Window);

            Backgrounds = new Backgrounds(GraphicsDevice);
            Foregrounds = new Foregrounds(GraphicsDevice);

            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _currentState = new MainMenuState(GraphicsDevice);
            //_currentState = new InGameState(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            Window.Title = "Looking for Group";

            InputHelper.UpdateSetup(gameTime);

            Cursor.Update();
            UIHelper.Update();

            var nextState = _currentState.Update(gameTime);

            if (OperatingSystem.IsAndroid() && Triggers.Back.Pressed())
            {
                if (_currentState is MainMenuState)
                    Exit();
                else
                    nextState = GameStateType.MainMenu;
            }

            switch (nextState)
            {
                case GameStateType.MainMenu:
                    {
                        _currentState = new MainMenuState(GraphicsDevice);
                    }
                    break;

                case GameStateType.InGame:
                    {
                        _currentState = new InGameState(GraphicsDevice);
                    }
                    break;

                case GameStateType.GameOver:
                    {
                        _currentState = new GameOverState(GraphicsDevice);
                    }
                    break;

                case GameStateType.PlayerWon:
                    {
                        _currentState = new PlayerWonState(GraphicsDevice);
                    }
                    break;

                case GameStateType.HowToPlay:
                    {
                        _currentState = new HowToPlayState(GraphicsDevice);
                    }
                    break;

                case GameStateType.Credits:
                    {
                        _currentState = new CreditsState(GraphicsDevice);
                    }
                    break;

                case GameStateType.Settings:
                    {
                        _currentState = new SettingState(GraphicsDevice);
                    }
                    break;
            }

            Assets.SoundManager.Update();
            ScreenEffectsManager.Update(gameTime);

            InputHelper.UpdateCleanup();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _currentState.Draw();

            _spriteBatch.Begin(sortMode: SpriteSortMode.Deferred, blendState: BlendState.AlphaBlend, transformMatrix: Stage.View);
            ScreenEffectsManager.Draw(_spriteBatch);
            _spriteBatch.End();

            var shapeBatch = UIHelper.ShapeBatch;
            shapeBatch.Begin(Stage.View);
            ScreenEffectsManager.DrawText(shapeBatch);
            UIHelper.Draw(shapeBatch);
            shapeBatch.End();

            base.Draw(gameTime);
        }
    }
}