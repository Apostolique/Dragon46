using System;
using Apos.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace GameProject
{
    public class InGameUIManager
    {
        protected static readonly Point _touchAbilitySize = new Point(215, 110);
        protected const int _touchAbilityGap = 10;

        protected GraphicsDevice _graphics;
        public int CurrentWave;

        public List<Ability> PlayerAbilities;
        public int PlayerSelectedAbility = -1;

        public InGameUIManager(GraphicsDevice graphics)
        {
            _graphics = graphics;
            PlayerAbilities = Database.GetCharacterAbilities(CharacterType.Cleric);
        }

        /// <summary>
        /// Finds the ability under a point, or -1.
        /// </summary>
        public int FindAbility(Vector2 point)
        {
            for (var i = 0; i < PlayerAbilities.Count; i++)
                if (GetAbilityBounds(i).Contains(point))
                    return i;

            return -1;
        }

        protected Rectangle GetAbilityBounds(int index)
        {
            if (Cursor.IsTouch)
            {
                var step = _touchAbilitySize + new Point(_touchAbilityGap);
                return new Rectangle(new Point(20, 20) + new Point(index % 3, index / 3) * step, _touchAbilitySize);
            }

            var size = UIHelper.MeasureText(GetAbilityLabel(index), 20);
            return new Rectangle(47, 45 + index * 30, (int)size.X + 6, 30);
        }

        protected string GetAbilityLabel(int index)
        {
            return "(" + (index + 1) + ") " + PlayerAbilities[index].Name + " - " + GetCastTime(index);
        }

        protected string GetCastTime(int index)
        {
            return ((float)PlayerAbilities[index].CastTime / 1000).ToString("0.0") + "s";
        }

        protected void DrawAbilities(ShapeBatch shapeBatch)
        {
            for (var i = 0; i < PlayerAbilities.Count; i++)
            {
                var selected = PlayerSelectedAbility == i;

                if (!Cursor.IsTouch)
                {
                    UIHelper.DrawText(shapeBatch, GetAbilityLabel(i), new Vector2(50, 50 + i * 30), selected ? Color.Black : Color.White);
                    continue;
                }

                var bounds = GetAbilityBounds(i);
                var background = selected ? new Color(220, 220, 220, 220) : new Color(0, 0, 0, 150);
                var color = selected ? Color.Black : Color.White;

                shapeBatch.FillRectangle(bounds.Location.ToVector2(), bounds.Size.ToVector2(), background, new CornerRadii(12f));
                DrawCentered(shapeBatch, PlayerAbilities[i].Name, bounds.Center.X, bounds.Y + 18, 34, color);
                DrawCentered(shapeBatch, GetCastTime(i), bounds.Center.X, bounds.Y + 58, 34, color);
            }
        }

        protected void DrawCentered(ShapeBatch shapeBatch, string text, float x, float y, int size, Color color)
        {
            var position = new Vector2(x - UIHelper.MeasureText(text, size).X / 2f, y);
            shapeBatch.DrawString(Assets.UIFont, text, position, UIHelper.EmSize(size), color);
        }

        public void Update(GameTime gameTime)
        {

        }

        public void Draw(ShapeBatch shapeBatch, List<Character> characters)
        {
            if (CurrentWave > 0)
            {
                var waveString = "Wave #" + CurrentWave;

                var waveSize = UIHelper.MeasureText(waveString, 42);
                var wavePosition = new Vector2((Stage.Width / 2) - (waveSize.X / 2), 50);

                UIHelper.DrawText(shapeBatch, waveString, wavePosition, Color.White, 42);
            }

            DrawAbilities(shapeBatch);

            var textSize = Cursor.IsTouch ? 28 : 20;
            var lineHeight = Cursor.IsTouch ? 34 : 25;

            for (var i = 0; i < characters.Count; i++)
            {
                var character = characters[i];
                if (character.Dead)
                    continue;

                var namePosition = character.DrawPosition;
                namePosition.Y = Math.Max(namePosition.Y - lineHeight * 3, 5);

                UIHelper.DrawText(shapeBatch, character.Name, namePosition, character.Hover ? Color.Yellow : Color.White, textSize);

                var hpPosition = namePosition;
                hpPosition.Y += lineHeight;

                var hpColor = Color.White;
                if (character.CurrentHP <= (character.MaxHP / 2))
                    hpColor = Color.Red;

                UIHelper.DrawText(shapeBatch, character.CurrentHP + "/" + character.MaxHP, hpPosition, hpColor, textSize);

                var statusPosition = hpPosition;
                statusPosition.Y += lineHeight;

                var statusString = "";

                for (var s = 0; s < character.StatusEffects.Count; s++)
                    statusString += character.StatusEffects[s].Name + ", ";

                for (var b = 0; b < character.Buffs.Count; b++)
                    statusString += character.Buffs[b].Name + ", ";

                if (statusString.Length > 0)
                {
                    statusString = statusString.Remove(statusString.Length - 2);
                    UIHelper.DrawText(shapeBatch, statusString, statusPosition, Color.White, textSize);
                }

                var skillPosition = statusPosition;
                skillPosition.Y += lineHeight;
                
                // The heroes stand too close together for more than this.
                var castSize = character.Enemy ? textSize : 20;
                var skillString = "";
                if (character.IsCasting)
                    skillString = character.CastingAbility.Name + " " + ((float)character.CastingAbility.TimeRemaining / 1000).ToString("0.0") + "s";

                UIHelper.DrawText(shapeBatch, skillString, skillPosition, Color.White, castSize);
            }
        }
    }
}