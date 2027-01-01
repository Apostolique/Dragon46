using Apos.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace GameProject
{
    public class UIElement
    {
        public Vector2 Position = Vector2.Zero;
        public int Width { get; set; }
        public int Height { get; set; }
        public int Size { get; set; }
        public int Padding { get; set; }

        public void CenterX()
        {
            Position.X = (Stage.Width / 2) - (Width / 2);
        }

        public void CenterY()
        {
            Position.Y = (Stage.Height / 2) - (Height / 2);
        }

        public void PinLeft(int offset = 0)
        {
            Position.X = 0 + offset;
        }

        public void PinRight(int offset = 0)
        {
            Position.X = Stage.Width - Width - offset;
        }

        public void PinTop(int offset = 0)
        {
            Position.Y = 0 + offset;
        }

        public void PinBottom(int offset = 0)
        {
            Position.Y = Stage.Height - Height - offset;
        }
    }

    public class UILabel : UIElement
    {
        public string Text { get; set; }
        public Color colour { get; set; } = Color.White;

        public UILabel(string text, int size = 20, int padding = 5)
        {
            UpdateLabel(text, size, padding);
        }

        public void UpdateLabel(string text, int size = 20, int padding = 5)
        {
            Size = size;
            Padding = padding;
            Text = text;
            var textSize = UIHelper.MeasureText(text, size);
            Width = (int)textSize.X + (padding * 2);
            Height = (int)textSize.Y + (padding * 2);
        }

        public void Draw(ShapeBatch shapeBatch)
        {
            UIHelper.DrawText(shapeBatch, Text, Position, colour, Size, Padding);
        }
    }

    public class UIButton : UIElement
    {
        public string Text { get; set; }
        public Color colour { get; set; } = Color.White;
        public Color hoverColour { get; set; } = Color.Black;

        public Action OnClick { get; set; } = null;

        public UIButton(string text, int size, int padding)
        {
            Size = size;
            Padding = padding;
            Text = text;
            var textSize = UIHelper.MeasureText(text, size);
            Width = (int)textSize.X + (padding * 2);
            Height = (int)textSize.Y + (padding * 2);
        }

        public void Draw(ShapeBatch shapeBatch, bool hover)
        {
            UIHelper.DrawText(shapeBatch, Text, Position, hover ? hoverColour : colour, Size, Padding);
        }

        public float DistanceTo(Vector2 point)
        {
            var closest = Vector2.Clamp(point, Position, Position + new Vector2(Width, Height));
            return Vector2.Distance(point, closest);
        }
    }

    public static class UIHelper
    {
        private static readonly Color _textBackground = new Color(0, 0, 0, 120);

        /// <summary>
        /// How far outside of a button a finger can land, in stage units.
        /// </summary>
        private const float _touchReach = 40f;

        private static UIButton _hovered;
        private static List<UIButton> _buttons = new List<UIButton>();
        private static List<UILabel> _labels = new List<UILabel>();

        public static ShapeBatch ShapeBatch { get; private set; }

        public static void Setup(GraphicsDevice graphics)
        {
            ShapeBatch = new ShapeBatch(graphics);
        }

        public static void Update()
        {
            _hovered = Cursor.IsPointing ? FindButton(Cursor.Position, Cursor.IsTouch ? _touchReach : 0f) : null;

            if (Cursor.Clicked)
                _hovered?.OnClick?.Invoke();
        }

        /// <summary>
        /// Finds the closest button within reach of a point.
        /// </summary>
        private static UIButton FindButton(Vector2 point, float reach)
        {
            UIButton closest = null;

            for (var i = 0; i < _buttons.Count; i++)
            {
                var distance = _buttons[i].DistanceTo(point);
                if (distance > reach)
                    continue;

                closest = _buttons[i];
                reach = distance;
            }

            return closest;
        }

        public static void Draw(ShapeBatch shapeBatch)
        {
            for (var i = 0; i < _buttons.Count; i++)
                _buttons[i].Draw(shapeBatch, _buttons[i] == _hovered);

            for (var i = 0; i < _labels.Count; i++)
                _labels[i]?.Draw(shapeBatch);
        }

        public static void AddLabel(UILabel label)
        {
            _labels.Add(label);
        }
        public static void AddButton(UIButton button)
        {
            _buttons.Add(button);
        }

        public static void Clear()
        {
            _hovered = null;
            _buttons.Clear();
            _labels.Clear();
        }

        public static void Cleanup()
        {
            ShapeBatch?.Dispose();
        }

        /// <summary>
        /// Text sizes in the UI are the full height of the font in pixels. ShapeFont takes the em
        /// size instead, which is smaller than the full height.
        /// </summary>
        public static float EmSize(int size)
        {
            return size / (Assets.UIFont.Ascent - Assets.UIFont.Descent);
        }

        public static Vector2 MeasureText(string text, int size)
        {
            return Assets.UIFont.MeasureString(text, EmSize(size));
        }

        public static void DrawText(ShapeBatch shapeBatch, string text, Vector2 position, Color colour, int size = 20, int padding = 3)
        {
            if (text.Length == 0)
                return;

            var textSize = MeasureText(text, size);

            var textBGPosition = position - new Vector2(padding, padding);
            var textBGSize = new Vector2((int)textSize.X + (padding * 2), (int)textSize.Y + (padding * 2));

            shapeBatch.FillRectangle(textBGPosition, textBGSize, _textBackground, aaSize: 0f);
            shapeBatch.DrawString(Assets.UIFont, text, position, EmSize(size), colour);
        }
    }
}