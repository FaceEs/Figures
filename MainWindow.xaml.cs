using System.Windows;
using System.Windows.Controls;
using FigureApp.Figures;
using System.Windows.Media;
using FigureApp.Extentions;

namespace FigureApp;

public partial class MainWindow : Window
{
    private readonly List<Figure> figures = new List<Figure>();

    public MainWindow()
    {
        InitializeComponent();
        LoadDefaultsBtn_Click(null, null);
    }

    private void AddCircleBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double centerX = double.Parse(CircleCenterX.Text);
            double centerY = double.Parse(CircleCenterY.Text);
            double radius = double.Parse(CircleRadius.Text);

            figures.Add(new Circle(new Point(centerX, centerY), radius, Brushes.Red));
            RedrawCanvas();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении круга: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddRectangleBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double topLeftX = double.Parse(RectTopLeftX.Text);
            double topLeftY = double.Parse(RectTopLeftY.Text);
            double width = double.Parse(RectWidth.Text);
            double height = double.Parse(RectHeight.Text);

            figures.Add(new Rectangle(new Point(topLeftX, topLeftY), height, width, Brushes.Orange));
            RedrawCanvas();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении прямоугольника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddTriangleBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double p1x = double.Parse(TriP1X.Text);
            double p1y = double.Parse(TriP1Y.Text);
            double p2x = double.Parse(TriP2X.Text);
            double p2y = double.Parse(TriP2Y.Text);
            double p3x = double.Parse(TriP3X.Text);
            double p3y = double.Parse(TriP3Y.Text);

            figures.Add(new Triangle(
                new Point(p1x, p1y),
                new Point(p2x, p2y),
                new Point(p3x, p3y),
                Brushes.Green));
            RedrawCanvas();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении треугольника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClearBtn_Click(object sender, RoutedEventArgs e)
    {
        figures.Clear();
        RedrawCanvas();
    }

    private void LoadDefaultsBtn_Click(object sender, RoutedEventArgs e)
    {
        figures.Clear();
        figures.Add(new Circle(new Point(100, 100), 50, Brushes.Red));
        figures.Add(new Triangle(
            new Point(350, 100),
            new Point(300, 150),
            new Point(400, 150),
            Brushes.Green));
        figures.Add(new Rectangle(new Point(500, 100), 120, 60, Brushes.Orange));
        RedrawCanvas();
    }

    private void RedrawCanvas()
    {
        DrawingCanvas.Children.Clear();
        foreach (var fig in figures)
        {
            if (fig is Circle circle)
            {
                var ellipse = new System.Windows.Shapes.Ellipse
                {
                    Width = circle.Radius * 2,
                    Height = circle.Radius * 2,
                    Fill = circle.Fill
                };
                Canvas.SetLeft(ellipse, circle.Center.X - circle.Radius);
                Canvas.SetTop(ellipse, circle.Center.Y - circle.Radius);
                DrawingCanvas.Children.Add(ellipse);
            }
            else if (fig is Rectangle rectangle)
            {
                var rect = new System.Windows.Shapes.Rectangle
                {
                    Width = rectangle.Width,
                    Height = rectangle.Height,
                    Fill = rectangle.Fill
                };
                Canvas.SetLeft(rect, rectangle.TopLeft.X);
                Canvas.SetTop(rect, rectangle.TopLeft.Y);
                DrawingCanvas.Children.Add(rect);
            }
            else if (fig is Triangle triangle)
            {
                var polygon = new System.Windows.Shapes.Polygon
                {
                    Points = new PointCollection
                    {
                        triangle.Point1,
                        triangle.Point2,
                        triangle.Point3
                    },
                    Fill = triangle.Fill
                };
                DrawingCanvas.Children.Add(polygon);
            }
        }
    }
}

