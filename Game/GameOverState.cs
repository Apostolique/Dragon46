using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameProject
{
    public class GameOverState : GameState
    {
        protected GameStateType _newState = GameStateType.None;

        public GameOverState(GraphicsDevice graphics) : base(graphics)
        {
            UIHelper.Clear();

            var titleLabel = new UILabel("Game Over", 60, 5);
            titleLabel.PinTop(50);
            titleLabel.CenterX();

            var startButton = new UIButton("> Back to Menu", 42, 5)
            {
                OnClick = () => { _newState = GameStateType.MainMenu; }
            };
            startButton.CenterX();
            startButton.Position.Y = 350;

            var exitButton = new UIButton("> Exit Game", 42, 5)
            {
                OnClick = () => { GameRoot.Instance.ExitGame(); }
            };
            exitButton.CenterX();
            exitButton.Position.Y = 425;

            UIHelper.AddButton(startButton);
            if (GameRoot.CanExit)
                UIHelper.AddButton(exitButton);
            UIHelper.AddLabel(titleLabel);
        }

        public override GameStateType Update(GameTime gameTime)
        {
            GameRoot.Instance.Backgrounds.Update(gameTime);
            GameRoot.Instance.Foregrounds.Update(gameTime);

            return _newState;
        }

        public override void Draw()
        {
            GameRoot.Instance.Backgrounds.Draw();
            GameRoot.Instance.Foregrounds.Draw();
        }
    }
}