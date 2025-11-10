using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimUtils;

namespace Horde
{
    public interface ISpriteObject : IHasPosition
    {
        TSprite Sprite { get; set; }
    }
}
