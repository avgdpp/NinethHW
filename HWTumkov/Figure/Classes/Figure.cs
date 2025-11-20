using HWTumkov.Figure.Interfaces;
using System.Drawing;
namespace HWTumkov.Figure.Classes
{
    internal class Figure : IColor
    {
        public Guid Id;
        public Color Color;
        public bool IsVisiable;
        public Figure() 
        {
            Id = Guid.NewGuid();
            Color = Color.Empty;
            IsVisiable = false;
        }
        public void SetColor(Color color)
        {
            Color = color; 
        }
        public void SetVisible(bool IsVisiable)
        {
            this.IsVisiable = IsVisiable;
        }
    }
}
