using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horde
{
    public class Crack : Decoration
    {
        public Crack(Rectangle bounds) : base(Assets.Assets.Bullet, bounds)
        {
            Facing = GetRandomDirection();
        }
    }
}
