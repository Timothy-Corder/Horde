using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;




namespace Horde
{
    public class Entity : IHasVelocity, ISpriteObject
    {
        private int[] FramePattern { get; } = { 0, 1, 0, 2 };
        private static Dictionary<Entity.Direction, int> DirectionFrameMap = new Dictionary<Entity.Direction, int>
        {
            { Entity.Direction.Down, 0 },
            { Entity.Direction.Right, 3 },
            { Entity.Direction.Left, 6 },
            { Entity.Direction.Up, 9 },
        };
        public TSprite Sprite { get; set; }
        public int Health { get; set; }
        public float Speed { get; set; }
        public float CollisionRadius => (Sprite.Width + Sprite.Height) * 0.25f * Sprite.ScalingFactor;
        public Vector2 Position { get; set; }
        public Vector2 PositionFeet => Position + new Vector2(Sprite.Width/2f, Sprite.Height * 0.75f) * Sprite.ScalingFactor;
        public Vector2 Velocity { get; set; }
        public int AnimationFrame { get; set; } = 0;
        public int IFrames { get; set; } = 0;
        public Direction Facing
        {
            get
            {
                if (Velocity == Vector2.Zero) return Direction.Down;
                var angle = Velocity.AngleDegrees();
                if (angle < -45 && angle > -135)
                {
                    return Direction.Up;
                }
                else if (angle > 45 && angle < 135)
                {
                    return Direction.Down;
                }
                else if (angle >= 135 || angle <= -135)
                {
                    return Direction.Left;
                }
                else
                {
                    return Direction.Right;
                }

            }
        }
        public int Hurting { get; set; } = 0;
        public Entity(int health, float speed, Vector2 position, TSprite sprite)
        {
            Health = health;
            Speed = speed;
            Position = position;
            Sprite = sprite;
        }
        public enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }
        public void AdvanceFrame()
        {
            AnimationFrame = (AnimationFrame + 1) % 4;
        }
        public Bitmap GetSprite()
        {
            var frame = Sprite.GetFrame(FramePattern[AnimationFrame] + DirectionFrameMap[Facing]);
            return frame;
        }
        public virtual void Tick(int frame)
        {
            if (frame % 10 == 0)
                AdvanceFrame();
            if (IFrames > 0)
            {
                IFrames--;
            }
            Hurting--;

            Position += Velocity;
        }
    }
}
