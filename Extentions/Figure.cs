using System.Windows.Media;

namespace FigureApp.Extentions
{
    public abstract class Figure
    {
        public Brush Fill { get; set; }
        protected Figure(Brush? fill)
        {
            Fill = fill != null ? fill : Brushes.Black;
        }
        public abstract void Draw(DrawingContext context);
    }
}
