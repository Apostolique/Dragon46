using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameProject
{
    public class HowToPlayState : GameState
    {
        protected SpriteBatch _spriteBatch;

        protected GameStateType _newState = GameStateType.None;

        public HowToPlayState(GraphicsDevice graphics) : base(graphics)
        {
            _spriteBatch = new SpriteBatch(graphics);

            UIHelper.Clear();

            var titleLabel = new UILabel("How to Play", 60, 5);
            titleLabel.PinTop(50);
            titleLabel.CenterX();

            var helpLabel1 = new UILabel("Travel through the forest and keep your party alive.", 42, 5);
            helpLabel1.CenterX();
            helpLabel1.Position.Y = 250;

            var helpLabel2 = new UILabel(Cursor.IsTouch
                ? "Tap a spell and then tap your target."
                : "Use the number keys 1-5 or click to select a spell and then click on your target.", 42, 5);
            helpLabel2.CenterX();
            helpLabel2.Position.Y = 305;

            var helpLabel3 = new UILabel("Healing Light: big burst heal, Regeneration: heal over time,", 42, 5);
            helpLabel3.CenterX();
            helpLabel3.Position.Y = 360;

            var helpLabel4 = new UILabel("Barrier: resist damage, Silence: cancel enemy spell, Distract: delay enemy spell.", 42, 5);
            helpLabel4.CenterX();
            helpLabel4.Position.Y = 415;

            var helpLabel5 = new UILabel("If any of your party die you will lose the game.", 42, 5);
            helpLabel5.CenterX();
            helpLabel5.Position.Y = 470;

            var startButton = new UIButton("> Start Game", 42, 5)
            {
                OnClick = () => { _newState = GameStateType.InGame; }
            };
            startButton.CenterX();
            startButton.Position.Y = 550;

            UIHelper.AddButton(startButton);
            UIHelper.AddLabel(titleLabel);
            UIHelper.AddLabel(helpLabel1);
            UIHelper.AddLabel(helpLabel2);
            UIHelper.AddLabel(helpLabel3);
            UIHelper.AddLabel(helpLabel4);
            UIHelper.AddLabel(helpLabel5);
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