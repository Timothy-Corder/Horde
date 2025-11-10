using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;

namespace Horde
{
    public class Decoration : IHasPosition, ISpriteObject
    {
        public TSprite Sprite { get; set; }
        public bool GroundDecor = true;
        public Direction Facing = Direction.Down;
        public int FrameCount => Sprite.Frames / 4;
        public bool Animate => FrameCount > 1;
        public int Frame = 0;
        public Vector2 Position { get; set; }
        protected static Random Rand = new Random();

        public enum Direction
        {
            Down,
            Left,
            Right,
            Up
        }
        public Decoration(TSprite sprite, Rectangle bounds, Direction direction = Direction.Down, bool ground = true)
        {
            Sprite = sprite;
            Facing = direction;
            GroundDecor = ground;
            Position = new Vector2(Rand.Next(bounds.X, bounds.Width), Rand.Next(bounds.Y, bounds.Height));
        }
        public Bitmap GetFrame()
        {
            return Sprite.GetFrame(Frame + (4 * (int)Facing));
        }
        public void IncrementFrame()
        {
            if (Animate)
            {
                Frame = (Frame + 1) % FrameCount;
            }
        }
        public Direction GetRandomDirection()
        {
            switch (Rand.Next(4))
            {
                case 0: return Direction.Left;
                case 1: return Direction.Right;
                case 2: return Direction.Up;
                case 3: return Direction.Down;
                default: return Direction.Left;
            }
        }
    }
}
