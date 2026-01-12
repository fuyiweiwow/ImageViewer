using ImageViewer.Utils;
using System.Windows;
using System.Windows.Controls;

namespace ImageViewer.Views
{
    /// <summary>
    /// Interaction logic for InfoBar.xaml
    /// </summary>
    public partial class InfoBar : UserControl
    {
        private const double Default_Zoom_Scale = 1.0;

        public static readonly DependencyProperty SliderMinProperty =
            DependencyProperty.Register(
                nameof(SliderMin),
                typeof(double),
                typeof(InfoBar),
                new PropertyMetadata(Settings.ScaleTransform_Min_Value));

        public double SliderMin
        {
            get { return (double)GetValue(SliderMinProperty); }
            set { SetValue(SliderMinProperty, value); }
        }

        public static readonly DependencyProperty SliderMaxProperty =
            DependencyProperty.Register(
                nameof(SliderMax),
                typeof(double),
                typeof(InfoBar),
                new PropertyMetadata(Settings.ScaleTransform_Max_Value));

        public double SliderMax
        {
            get { return (double)GetValue(SliderMaxProperty); }
            set { SetValue(SliderMaxProperty, value); }
        }

        public static readonly DependencyProperty ZoomScaleProperty =
           DependencyProperty.Register(
               nameof(ZoomScale),
               typeof(double),
               typeof(InfoBar),
               new FrameworkPropertyMetadata(
                   Default_Zoom_Scale,
                   FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                   OnZoomScaleChanged));

        public double ZoomScale
        {
            get { return (double)GetValue(ZoomScaleProperty); }
            set { SetValue(ZoomScaleProperty, value); }
        }

        public static readonly DependencyProperty ZoomScalePercentTextProperty =
            DependencyProperty.Register(
                nameof(ZoomScalePercentText),
                typeof(string),
                typeof(InfoBar),
                new PropertyMetadata(CreateScaleText(Default_Zoom_Scale)));

        public string ZoomScalePercentText
        {
            get { return (string)GetValue(ZoomScalePercentTextProperty); }
            set { SetValue(ZoomScalePercentTextProperty, value); }
        }

        public static readonly DependencyProperty PointProperty =
           DependencyProperty.Register(
               nameof(Point),
               typeof(Point),
               typeof(InfoBar),
               new FrameworkPropertyMetadata(
                   new Point(),
                   FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                   OnPointChanged));

        public Point Point
        {
            get { return (Point)GetValue(PointProperty); }
            set { SetValue(PointProperty, value); }
        }


        public static readonly DependencyProperty CoordinatesTextProperty =
            DependencyProperty.Register(
                nameof(CoordinatesText),
                typeof(string),
                typeof(InfoBar),
                new PropertyMetadata(CreateCoordinatesText(new Point())));

        public string CoordinatesText
        {
            get { return (string)GetValue(CoordinatesTextProperty); }
            set { SetValue(CoordinatesTextProperty, value); }
        }
        public InfoBar()
        {
            InitializeComponent();
        }

        public void UpdateCoordinatesText(Point pt)
        {
            CoordinatesText = CreateCoordinatesText(pt);
        }

        private static void OnPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (InfoBar)d;
            control.UpdateCoordinatesText();
        }


        private static void OnZoomScaleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (InfoBar)d;
            control.UpdateZoomScalePercentText();
        }

        private void UpdateZoomScalePercentText()
        {
            ZoomScalePercentText = CreateScaleText(ZoomScale);
        }

        private void UpdateCoordinatesText()
        {
            CoordinatesText = CreateCoordinatesText(Point);
        }

        private static string CreateCoordinatesText(Point pt)
        {
            return $"({pt.X}, {pt.Y})";
        }

        private static string CreateScaleText(double scale)
        {
            return $"{scale * 100:F0}%";
        }
    }
}
