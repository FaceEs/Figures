using System.Windows;
using System.Windows.Media;
using FigureApp.Extentions;

namespace FigureApp.Figures
{
    public class Triangle : Figure
    {
        public Point Point1 { get; set; }
        public Point Point2 { get; set; }
        public Point Point3 { get; set; }

        public Triangle(Point p1, Point p2, Point p3, Brush fill)
            : base(fill)
        {
            Point1 = p1;
            Point2 = p2;
            Point3 = p3;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(Point1, true, true);
                ctx.LineTo(Point2, true, false);
                ctx.LineTo(Point3, true, false);
            }
            drawingContext.DrawGeometry(Fill, null, geometry);
        }
    }
}