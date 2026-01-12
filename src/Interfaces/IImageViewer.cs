using ImageViewer.Utils;
using System.Windows;

namespace ImageViewer.Interfaces
{
    public interface IImageViewer
    {
        public Point ImagePoint { get; set; }
        event EventHandler<CanvasTransformInfo>? ZoomScaleChanged;
        void UpdateCanvasTransform(CanvasTransformInfo info);

    }
}
