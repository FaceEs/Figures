using System.Windows;
using System.Windows.Media;
using FigureApp.Extentions;

namespace FigureApp.Figures
{
    public class Circle : Figure
    {
        public Point Center { get; set; }
        public double Radius { get; set; }

        public Circle(Point center, double radius, Brush fill)
            : base(fill)
        {
            Center = center;
            Radius = radius;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            drawingContext.DrawEllipse(Fill, null, Center, Radius, Radius);
        }
    }
}