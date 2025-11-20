using HWTumkov.Figure.Interfaces;

namespace HWTumkov.Figure.Classes
{
    internal class Cirecle : Dot, IMove, IInfo, ISetCoordSize
    {
        private ushort _radius;
        public void SetCoordSize(ushort x, ushort y, ushort radius)
        {
            if (x - radius >= 0 && x + radius <= Console.WindowWidth && y - radius >= 0 && y + radius <= Console.WindowHeight)
            {
                _x = x;
                _y = y;
                _radius = radius;
            }
            else
            {
                Console.WriteLine("круг выходит за размеры консоли");
            }
        }
        public void GetInfo()
        {
            Console.WriteLine($"радиус {_radius}, расположение по x {_x} по y {_y}, id {Id}, цвет {Color}, фигуру видно {IsVisiable}");
        }
        public void MoveHorizontal(short shift)
        {
            if (_x + shift - _radius >= 0 && _x + shift + _radius <= Console.WindowWidth)
            {
                if (shift > 0)
                {
                    _x += (ushort)Math.Abs(shift);
                }
                else
                {
                    _x -= (ushort)Math.Abs(shift);
                }
            }
            else
            {
                Console.WriteLine("перемещение невозможно, фигура выйдет за рамки консоли");
            }
        }
        public void MoveVertical(short shift)
        {
            if (_y + shift - _radius >= 0 && _y + shift + _radius <= Console.WindowWidth)
            {
                if (shift > 0)
                {
                    _y += (ushort)Math.Abs(shift);
                }
                else
                {
                    _y -= (ushort)Math.Abs(shift);
                }
            }
            else
            {
                Console.WriteLine("перемещение невозможно, фигура выйдет за рамки консоли");
            }
        }
    }
}
