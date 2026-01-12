using ImageViewer.Controllers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ImageViewer.Utils
{
    public static class CanvasExtensions
    {
        public static TransformInfo GetTransformInfo(this Canvas canvas)
        {
            var ret = TransformInfo.GenerateDefault();
            var tg = canvas.RenderTransform as TransformGroup;
            if (tg is null)
            {
                return ret;
            }

            var (scf, tlf) = Utils.GetInfoInGroup(tg);
            if (scf is null || tlf is null)
            {
                return ret;
            }

            return new TransformInfo
            {
                ScaleTransform = scf,
                TranslateTransform = tlf,
            };
        }

        public static void Transform(this Canvas canvas, CanvasTransformInfo info)
        {
            var ti = canvas.GetTransformInfo();
            var scf = ti.ScaleTransform;
            var tlf = ti.TranslateTransform;

            double scaleRatio = info.TransformInfo.ScaleTransform.ScaleX / scf.ScaleX;

            double centerX = canvas.ActualWidth / 2;
            double centerY = canvas.ActualHeight / 2;

            scf.ScaleX = info.TransformInfo.ScaleTransform.ScaleX;
            scf.ScaleY = info.TransformInfo.ScaleTransform.ScaleY;

            tlf.X = centerX - (centerX - tlf.X) * scaleRatio;
            tlf.Y = centerY - (centerY - tlf.Y) * scaleRatio;
        }

        /// <summary>
        /// Convert Canvas point to Image point
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="canvas">Canvas</param>
        /// <param name="image">Image control</param>
        /// <param name="pt">Point to convert</param>
        /// <param name="isImageSourcedPoint">Whether the point source is Image control (pt = e.GetPosition(Image))</param>
        /// <returns></returns>
        public static Point ConvertToImagePoint(this Canvas canvas, Image image, Point pt, bool isImageSourcedPoint = false)
        {
            if (image is null || (image != null && image.Source is null))
            {
                return new Point(0, 0);
            }

            Point screenPoint = canvas.PointToScreen(pt);
            Point imagePoint = image.PointFromScreen(pt);

            if (isImageSourcedPoint)
            {
                imagePoint = pt;
            }

            var px = Math.Round(image.Source.Width * imagePoint.X / image.ActualWidth, 2);
            var py = Math.Round(image.Source.Height * imagePoint.Y / image.ActualHeight, 2);

            return new Point(px, py);
        }


        /// <summary>
        /// Convert Image point to Canvas point
        /// </summary>
        /// <param name="image">Image control in canvas</param>
        /// <param name="canvas">Canvas</param>
        /// <param name="imagePoint">Point on image</param>
        /// <returns></returns>
        public static Point ImagePointToCanvasPoint(this Image image, Canvas canvas, Point imagePoint)
        {
            if (canvas is null)
            {
                return new Point(0, 0);
            }

            var x = Canvas.GetLeft(image) + imagePoint.X * image.ActualWidth / image.Source.Width;
            var y = Canvas.GetTop(image) + imagePoint.Y * image.ActualHeight / image.Source.Height;

            return new Point(x, y);
        }

        /// <summary>
        /// Zoom to target rectangle
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="target">Target rectangle</param>
        /// <param name="maxScale">Max scale</param>
        /// <param name="applyAction">The way to transform</param>
        /// <param name="baseMargin">Base margin: margin = base margin * （1 + abs(rectangle height/recatngle with - canvas height/canvas WITH) / 2</param>
        public static TransformInfo ZoomToRect(
            this Canvas canvas,
            Rect target,
            double maxScale = double.MaxValue,
            Action<TransformInfo>? applyAction = null,
            double baseMargin = 0.071)
        {
            double rectWidth = target.Width;
            double rectHeight = target.Height;

            // Get canvas real size
            var topRef = canvas.FindParent<Visual>();
            var viewPort = canvas.GetViewportMvvm(topRef);
            double canvasWidth = viewPort.Width;
            double canvasHeight = viewPort.Height;

            // Calculate aspect ratios
            double rectAspect = rectHeight / rectWidth;
            double canvasAspect = canvasHeight / canvasWidth;

            double dynamicMargin = baseMargin * (1 + Math.Abs(rectAspect - canvasAspect) / 2);

            double availableWidth = canvasWidth * (1 - 2 * dynamicMargin);
            double availableHeight = canvasHeight * (1 - 2 * dynamicMargin);

            double scaleX = availableWidth / rectWidth;
            double scaleY = availableHeight / rectHeight;

            // Handle long rectangles
            if (rectAspect > 2.0) // Long rectangle definition
            {
                scaleY = Math.Min(scaleY * 1.3, canvasHeight / rectHeight);
            }

            // Apply the smaller scale to fit both dimensions
            double scale = Math.Min(scaleX, scaleY);
            scale = Math.Min(scale, maxScale);

            double scaledWidth = rectWidth * scale;
            double scaledHeight = rectHeight * scale;

            double translateX = (canvasWidth - scaledWidth) / 2 - target.Left * scale;
            double translateY = (canvasHeight - scaledHeight) / 2 - target.Top * scale;

            // Update translateY for long rectangles
            if (rectAspect > 2.0)
            {
                double verticalAdjust = scaledHeight * 0.1;
                translateY -= verticalAdjust / 2;
            }

            var t = new TransformInfo();

            if (applyAction is null)
            {
                var tg = canvas.RenderTransform as TransformGroup;

                var (scf, tlf) = Utils.GetInfoInGroup(tg);
                scf.ScaleX = scale;
                scf.ScaleY = scale;

                tlf.X = translateX;
                tlf.Y = translateY;

                t.ScaleTransform = scf;
                t.TranslateTransform = tlf;
                return t;
            }

            t.ScaleTransform = new ScaleTransform
            {
                ScaleX = scale,
                ScaleY = scale,
            };

            t.TranslateTransform = new TranslateTransform
            {
                X = translateX,
                Y = translateY
            };

            applyAction(t);

            return t;
        }

        /// <summary>
        /// Get the viewport of the canvas MVVM
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="topRef">MVVM Canvas top container(Generally it is an itempresenter)</param>
        /// <returns></returns>
        public static Rect GetViewportMvvm(this Canvas canvas, Visual topRef)
        {
            var transform = canvas.TransformToAncestor(topRef);
            var canvasBounds = transform.TransformBounds(new Rect(0, 0, canvas.ActualWidth, canvas.ActualHeight));

            var parentBounds = new Rect(
                0,
                0,
                (topRef as FrameworkElement)?.ActualWidth ?? 0,
                (topRef as FrameworkElement)?.ActualHeight ?? 0);

            return Rect.Intersect(canvasBounds, parentBounds);
        }

        /// <summary>
        /// Get MVVM Canvas Image control viewport
        /// </summary>
        /// <param name="canvas">Canvas</param>
        /// <param name="image">Image control</param>
        /// <param name="canvasViewport">Canvas viewport</param>
        /// <param name="topRef">MVVM Canvas top container(Generally it is an itempresenter)</param>
        /// <param name="contains">Whether the Canvas viewport contains the Image viewport</param>
        /// <returns></returns>
        public static Rect GetImageViewportMvvm(this Canvas canvas, Image image, Rect canvasViewport, Visual topRef, out bool contains)
        {
            contains = true;
            if (image is null || image.Source is null || canvasViewport.IsEmpty)
            {
                return Rect.Empty;
            }

            double left = (double)image.GetValue(Canvas.LeftProperty);
            double top = (double)image.GetValue(Canvas.TopProperty);
            double width = image.ActualWidth;
            double height = image.ActualHeight;

            var imageBounds = new Rect(left, top, width, height);
            var transform = image.TransformToAncestor(canvas);
            imageBounds = transform.TransformBounds(imageBounds);
            imageBounds = canvas.TransformToAncestor(topRef).TransformBounds(imageBounds);

            contains = canvasViewport.Contains(imageBounds);
            imageBounds.Intersect(canvasViewport);

            transform = topRef.TransformToDescendant(canvas);
            imageBounds = transform.TransformBounds(imageBounds);

            return imageBounds;
        }
    }
}
