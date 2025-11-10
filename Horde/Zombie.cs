using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;




namespace Horde
{
    public class Zombie : Entity
    {
        public List<Guid> HitByBullets { get; set; } = new List<Guid>();
        public int ScoreValue;
        public float BulletCollisionRadius => Sprite.Height * Sprite.ScalingFactor * 0.8f;
        public Zombie(int health, float speed, Vector2 position, float size = 3f, int scoreValue = 10)
            : base(health, speed, position, new TSprite(Assets.Assets.Zombie, new Size(16, 16), size))
        {
            ScoreValue = scoreValue;
        }
    }
}
