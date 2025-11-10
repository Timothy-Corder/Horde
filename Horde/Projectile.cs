using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;




namespace Horde
{
    public class Projectile : IHasVelocity, ISpriteObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public TSprite Sprite { get; set; }
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public int Lifetime { get; set; } = 300; // Frames
        public int Tracking { get; set; } = 0;
        public float Rotation
        {
            get
            {
                return Velocity.AngleDegrees();
            }
        }
        public int Damage { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public int Pierce { get; set; } = 0;
        public Projectile(TSprite sprite, Vector2 position, Vector2 velocity, int damage, float scale = 1f)
        {
            Sprite = sprite;
            Position = position;
            Velocity = velocity;
            Damage = damage;
            Width = sprite.Width * sprite.ScalingFactor * scale;
            Height = sprite.Height * sprite.ScalingFactor * scale;
        }
        public Bitmap GetSprite()
        {
            return Sprite.GetFrame(0);
        }
        public void Tick()
        {
            Position += Velocity;
            Lifetime--;
        }
    }
}
