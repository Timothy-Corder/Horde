using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;




namespace Horde
{
    public class Bullet : Projectile
    {
        private static float speed = 15f;
        public Bullet(Vector2 position, float angle, int damage = 10, int pierce = 0)
            : base(new TSprite(Assets.Assets.Bullet, 7, 1), position, new Vector2(speed, angle, true), damage)
        {
            Lifetime = 30;
            Pierce = pierce;
        }
    }
}
