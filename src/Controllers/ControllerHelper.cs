using System.Windows;
using System.Windows.Media;

namespace ImageViewer.Controllers
{
    public class TransformCoe
    {
        /// <summary>
        /// Scale lower bound
        /// </summary>
        public double MinScale { get; set; } = 0.1;

        /// <summary>
        /// Scale upper bound
        /// </summary>
        public double MaxScale { get; set; } = 8;

        /// <summary>
        /// Base sensitivity for zooming
        /// </summary>
        public double BaseSensitivity { get; set; } = 0.11;
    }


    public class ControllerHelper
    {
        /// <summary>
        /// Calculate the transform when mouse wheel event occurs
        /// </summary>
        /// <param name="delta"></param>
        /// <param name="point">mouse pos</param>
        /// <param name="ttf"></param>
        /// <param name="stf"></param>
        /// <returns></returns>
        public static void PerformWheelTransform(double delta, Point point, TranslateTransform ttf, ScaleTransform stf)
        {
            if (stf.ScaleX + delta < 1)
            {
                return;
            }

            var group = new TransformGroup();
            group.Children.Add(stf);
            group.Children.Add(ttf);

            var tpt = group.Inverse.Transform(point);

            stf.ScaleX += delta;
            stf.ScaleY += delta;

            ttf.X = -1 * (tpt.X * stf.ScaleX - point.X);
            ttf.Y = -1 * (tpt.Y * stf.ScaleX - point.Y);
        }

        public static void PerformWheelTransform(double delta, Point point, TranslateTransform ttf, ScaleTransform stf, TransformCoe coe)
        {
            // Get current average scale
            double currentScale = (stf.ScaleX + stf.ScaleY) / 2;

            // Update the sensitivity based on current scale
            double sensitivity = coe.BaseSensitivity / Math.Max(1.0, currentScale * 0.5);

            double scaleFactor = Math.Pow(1.0 + sensitivity, delta);

            double newScaleX = stf.ScaleX * scaleFactor;
            double newScaleY = stf.ScaleY * scaleFactor;

            // Apply the scale limits
            if (newScaleX < coe.MinScale || newScaleX > coe.MaxScale)
                return;

            // Calculate the relative position of the mouse point to the current transform
            double relativeX = (point.X - ttf.X) / stf.ScaleX;
            double relativeY = (point.Y - ttf.Y) / stf.ScaleY;

            stf.ScaleX = newScaleX;
            stf.ScaleY = newScaleY;

            // Update the translation to keep the point under the mouse cursor stationary
            ttf.X = point.X - relativeX * stf.ScaleX;
            ttf.Y = point.Y - relativeY * stf.ScaleY;
        }

    }
}
