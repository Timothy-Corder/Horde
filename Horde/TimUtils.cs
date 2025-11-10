using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace TimUtils
{
    public enum eOperator
    {
        EqualTo,
        NotEqualTo,
        LessThan,
        LessThanOrEqual,
        GreaterThan,
        GreaterThanOrEqual
    }
    public struct Vector2
    {
        public float X { get; set; }
        public float Y { get; set; }
        public static Vector2 Zero => new Vector2(0, 0);
        public static Vector2 Up => new Vector2(0, -1);
        public static Vector2 Down => new Vector2(0, 1);
        public static Vector2 Left => new Vector2(-1, 0);
        public static Vector2 Right => new Vector2(1, 0);

        #region Constructors
        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }
        public Vector2(Vector2 v)
        {
            X = v.X;
            Y = v.Y;
        }
        public Vector2(Vector2 v, float length)
        {
            X = v.X;
            Y = v.Y;
            Cap(length);
        }
        public Vector2(float value)
        {
            X = value;
            Y = value;
        }
        public Vector2(float length, float angle, bool FromAngle)
        {
            X = (float)Math.Cos(angle) * length;
            Y = (float)Math.Sin(angle) * length;
            Cap(length);
        }
        #endregion
        #region Methods
        public Vector2 Normalize()
        {
            float length = Length();
            if (length == 0)
                return Vector2.Zero;

            float f = 1f / length;
            return new Vector2(X * f, Y * f);
        }
        public float Length()
        {
            return (float)Math.Sqrt(Math.Abs(X) * Math.Abs(X) + Math.Abs(Y) * Math.Abs(Y));
        }
        public float AngleRadians()
        {
            if (X == 0 && Y == 0)
                return 0;
            return (float)Math.Atan2(Y, X);
        }
        public float AngleDegrees()
        {
            var r = AngleRadians();
            return r * (180f / (float)Math.PI);
        }
        public void Cap(float limit)
        {
            float len = this.Length();
            if (len > limit || len < -limit)
            {
                this.X *= 1 / (len / limit);
                this.Y *= 1 / (len / limit);
            }
        }
        #endregion
        #region Operators
        public static Vector2 operator *(Vector2 v, float f)
        {
            return new Vector2(v.X * f, v.Y * f);
        }
        public static Vector2 operator /(Vector2 v, float f)
        {
            return new Vector2(v.X / f, v.Y / f);
        }
        public static Vector2 operator +(Vector2 v1, Vector2 v2)
        {
            return new Vector2(v1.X + v2.X, v1.Y + v2.Y);
        }
        public static Vector2 operator -(Vector2 v1, Vector2 v2)
        {
            return new Vector2(v1.X - v2.X, v1.Y - v2.Y);
        }
        public static implicit operator Vector2(Point p)
        {
            return new Vector2(p.X, p.Y);
        }
        public static implicit operator Point(Vector2 v)
        {
            return new Point((int)v.X, (int)v.Y);
        }
        public static implicit operator PointF(Vector2 v)
        {
            return new PointF(v.X, v.Y);
        }
        public static implicit operator string(Vector2 v)
        {
            return $"({v.X},{v.Y})";
        }
        #endregion
    }
    public struct Vector3
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public static Vector3 Zero => new Vector3(0, 0, 0);
        public static Vector3 Up => new Vector3(0, -1, 0);
        public static Vector3 Down => new Vector3(0, 1, 0);

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public Vector3(Vector3 v)
        {
            X = v.X;
            Y = v.Y;
            Z = v.Z;
        }
        public Vector3(Vector3 v, float length)
        {
            X = v.X;
            Y = v.Y;
            Z = v.Z;
            Normalize();
            this *= length;
        }
        public Vector3(float value)
        {
            X = value;
            Y = value;
            Z = value;
        }
        public Vector3 Normalize()
        {
            float length = Length();
            if (length == 0)
                return Vector3.Zero;

            float f = 1 / length;
            return new Vector3((float)Math.Round(X * f), (float)Math.Round(Y * f), (float)Math.Round(Z * f));
        }
        public float Length()
        {
            float xyLen = (float)Math.Sqrt(Math.Abs(X) * Math.Abs(X) + Math.Abs(Y) * Math.Abs(Y));
            return (float)Math.Sqrt(xyLen * xyLen + Math.Abs(Z) * Math.Abs(Z));
        }
        #region Operators
        public static Vector3 operator *(Vector3 v, float f)
        {
            return new Vector3(v.X * f, v.Y * f, v.Z * f);
        }
        public static Vector3 operator /(Vector3 v, float f)
        {
            return new Vector3(v.X / f, v.Y / f, v.Z / f);
        }
        public static Vector3 operator +(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
        }
        public static Vector3 operator -(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
        }
        public static implicit operator String(Vector3 v)
        {
            return $"({v.X},{v.Y},{v.Z})";
        }
        #endregion
        public void Cap(float limit)
        {
            float len = this.Length();
            if (len > limit || len < -limit)
            {
                this.X *= 1 / (len / limit);
                this.Y *= 1 / (len / limit);
                this.Z *= 1 / (len / limit);
            }
        }
    }
    public class AssertionException : Exception
    {
        private static Dictionary<eOperator, string> names = new Dictionary<eOperator, string>()
        {
            {eOperator.EqualTo, "=="},
            {eOperator.NotEqualTo, "!="},
            {eOperator.LessThan, "<"},
            {eOperator.LessThanOrEqual, "<=" },
            {eOperator.GreaterThan, ">"},
            {eOperator.GreaterThanOrEqual, ">=" }
        };
        public AssertionException(object obj, eOperator comparison, object expected) : base($"Assertion failed: {obj} {names[comparison]} {expected}")
        {

        }
    }
    public static class Functions
    {
        public static void Assert<T>(T obj, eOperator comparison, T expected) where T : IComparable<T>
        {
            bool passed = true;

            int compareResult = obj.CompareTo(expected);

            switch (comparison)
            {
                case eOperator.EqualTo:
                    passed = compareResult == 0;
                    break;
                case eOperator.NotEqualTo:
                    passed = compareResult != 0;
                    break;
                case eOperator.LessThan:
                    passed = compareResult < 0;
                    break;
                case eOperator.LessThanOrEqual:
                    passed = compareResult <= 0;
                    break;
                case eOperator.GreaterThan:
                    passed = compareResult > 0;
                    break;
                case eOperator.GreaterThanOrEqual:
                    passed = compareResult >= 0;
                    break;
            }
            if (!passed) throw new AssertionException(obj, comparison, expected);
        }
        public static void Assert(bool condition)
        {
            if (!condition)
            {
                throw new AssertionException(condition, eOperator.EqualTo, true);
            }
        }
        public static void Print(object s)
        {
            Console.WriteLine(s.ToString());
        }
        public static void Print(object[] o, string separator = " ")
        {
            Console.WriteLine(string.Join(separator, o));
        }
        public static float Hypotenuse(float a, float b)
        {
            return (float)Math.Sqrt(a * a + b * b);
        }
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        public static float ClampF(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
    public struct TSprite
    {
        public Bitmap Bitmap { get; set; }
        public Size Size { get; set; }
        public float ScalingFactor { get; set; }
        public int Width => Size.Width;
        public int Height => Size.Height;
        public Vector2 Center => new Vector2(Width / 2f, Height / 2f);
        public int Frames { get; set; }
        public Dictionary<int, Bitmap> FrameCache;
        public TSprite(Bitmap bitmap, Size size, float scalingFactor = 1f, int? frames = null)
        {
            if (size.Width == 0 || size.Height == 0 || frames == 0)
            {
                throw new ArgumentException("Frame size and count must both be non-zero.");
            }
            Bitmap = bitmap;
            Size = size;
            ScalingFactor = scalingFactor;

            var bWidth = bitmap.Width;
            var bHeight = bitmap.Height;

            if (bHeight % size.Height != 0 || bWidth % size.Width != 0)
            {
                throw new ArgumentException("Bitmap size is not a multiple of sprite size.");
            }

            if (frames == null)
            {
                var sCountX = bWidth / size.Width;
                var sCountY = bHeight / size.Height;
                frames = sCountX * sCountY;
            }

            Frames = (int)frames;
            FrameCache = new Dictionary<int, Bitmap>();
        }
        public TSprite(Bitmap bitmap, int frameWidth, int frameHeight, float scalingFactor = 1f, int? frames = null) : this(bitmap, new Size(frameWidth, frameHeight), scalingFactor, frames)
        {
        }
        public TSprite(Bitmap bitmap, float scalingFactor = 1f)
        {
            Bitmap = bitmap;
            Size = bitmap.Size;
            ScalingFactor = scalingFactor;
            Frames = 1;
            FrameCache = new Dictionary<int, Bitmap>();
        }
        public Bitmap GetFrame(int index)
        {
            if (Frames == 1)
            {
                return Bitmap;
            }
            if (FrameCache.ContainsKey(index))
            {
                return FrameCache[index];
            }
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException("Frame index out of range.");
            }
            if (index >= Frames)
            {
                index = index % Frames;
            }
            int spritesPerRow = Bitmap.Width / Size.Width;
            int x = (index % spritesPerRow) * Size.Width;
            int y = (index / spritesPerRow) * Size.Height;
            Rectangle srcRect = new Rectangle(x, y, Size.Width, Size.Height);
            Bitmap frame = new Bitmap(Size.Width, Size.Height);
            using (Graphics g = Graphics.FromImage(frame))
            {
                g.DrawImage(Bitmap, new Rectangle(0, 0, Size.Width, Size.Height), srcRect, GraphicsUnit.Pixel);
            }
            FrameCache[index] = frame;
            return frame;
        }
        public void ClearFrameCache()
        {
            FrameCache.Clear();
        }

        public void CacheAllFrames()
        {
            if (Frames == 1)
            {
                return;
            }
            for (int i = 0; i < Frames; i++)
            {
                GetFrame(i);
            }
        }
        public static implicit operator TSprite (Bitmap b)
        {
            return new TSprite(b);
        }
    }
    public static class Extensions
    {
        public static Bitmap Rotate(this Bitmap bmp, float angle)
        {
            Bitmap rotatedImage = new Bitmap(bmp.Width, bmp.Height);
            rotatedImage.SetResolution(bmp.HorizontalResolution, bmp.VerticalResolution);

            using (Graphics g = Graphics.FromImage(rotatedImage))
            {
                g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f); // move to center
                g.RotateTransform(angle); // rotate around center
                g.TranslateTransform(-bmp.Width / 2f, -bmp.Height / 2f); // move back
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(bmp, new Point(0, 0));
            }

            return rotatedImage;
        }
        public static Bitmap FlipHorizontal(this Bitmap bmp)
        {
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
            return bmp;
        }
        public static Bitmap FlipVertical(this Bitmap bmp)
        {
            bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
            return bmp;
        }
        public static bool CollidesWith(this RectangleF rect1, RectangleF rect2)
        {
            return rect1.Left < rect2.Right &&
                   rect1.Right > rect2.Left &&
                   rect1.Top < rect2.Bottom &&
                   rect1.Bottom > rect2.Top;
        }
        public static bool CollidesWith(this Rectangle rect1, Rectangle rect2)
        {
            return rect1.Left < rect2.Right &&
                   rect1.Right > rect2.Left &&
                   rect1.Top < rect2.Bottom &&
                   rect1.Bottom > rect2.Top;
        }
        public static SKBitmap ToSKBitmap(this Bitmap bmp)
        {
            var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Png);
            ms.Position = 0;
            var returnVal = SKBitmap.Decode(ms);
            ms.Dispose();
            return returnVal;
        }
    }
    public interface IHasPosition
    {
        Vector2 Position { get; set; }
    }
    public interface IHasVelocity : IHasPosition
    {
        Vector2 Velocity { get; set; }
    }
}
