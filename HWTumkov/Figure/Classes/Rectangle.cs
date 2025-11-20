using HWTumkov.Figure.Interfaces;
namespace HWTumkov.Figure.Classes
{
    internal class Rectangle : Dot, IMove, IInfo, ISetCoordSize
    {
        private ushort _width;
        private ushort _height;
        public void SetCoordSize(ushort x, ushort y, ushort width, ushort height)
        {
            if (x - width / 2 + 1 >= 0 && x + width / 2 + 1 <= Console.WindowWidth && y - height / 2 + 1 >= 0 && y + height / 2 + 1 <= Console.WindowHeight)
            {
                _x = x;
                _y = y;
                _width = width;
                _height = height;
            }
            else
            {
                Console.WriteLine("прямоугольник выходит за размеры консоли");
            }
        }
        public void GetInfo()
        {
            Console.WriteLine($"ширина {_width}, высота {_height}, расположение по x {_x} по y {_y}, id {Id}, цвет {Color}, фигуру видно {IsVisiable}");
        }
        public void MoveHorizontal(short shift)
        {
            if (_x + shift - _width / 2 + 1 >= 0 && _x + shift + _width / 2 + 1 <= Console.WindowWidth)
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
        }
        public void MoveVertical(short shift)
        {
            if (_y + shift - _height / 2 + 1 >= 0 && _y + shift + _height / 2 + 1 <= Console.WindowWidth)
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
