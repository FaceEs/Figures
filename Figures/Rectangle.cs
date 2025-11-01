using System.Windows;
using System.Windows.Media;
using FigureApp.Extentions;

namespace FigureApp.Figures
{
    class Rectangle : Figure
    {
        public Point TopLeft { get; set; }
        public double Height { get; set; }
        public double Width { get; set; }
        public Rectangle(Point topLeft, double height, double width, Brush fill) : base(fill)
        {
            TopLeft = topLeft;
            Height = height;
            Width = width;
        }

        public override void Draw(DrawingContext context)
        {
            var rect = new Rect(TopLeft,new Size(Width,Height));
            context.DrawRectangle(Fill, null, rect);
        }
    }
}
