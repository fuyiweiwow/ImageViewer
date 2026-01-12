using ImageViewer.Controllers;
using ImageViewer.Enums;
using ImageViewer.Interfaces;
using ImageViewer.UIEvents;
using ImageViewer.Utils;
using Microsoft.Xaml.Behaviors;
using Prism.Events;
using System.Windows.Controls;
using Prism.Ioc;

namespace ImageViewer.Behaviors
{
    internal class CanvasBehavior : Behavior<Canvas>
    {
        private readonly IEventAggregator _eventAggregator;
        CanvasMovementController? _movementController;
        IImageViewer? _imageViewer;

        public CanvasBehavior()
        {
            _eventAggregator = ContainerLocator.Container.Resolve<IEventAggregator>();
            _eventAggregator.GetEvent<CanvasResetEvent>().Subscribe(OnCanvasResetRequested);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            _imageViewer = AssociatedObject.DataContext as IImageViewer;
            if (_imageViewer != null)
            {
                _imageViewer.ZoomScaleChanged += OnCanvasTransformChanged;
            }

            _movementController = new CanvasMovementController(this.AssociatedObject);
            _movementController.TransformInfoChanged += OnTransformInfoChanged;
            _movementController.BindEvents();

            AssociatedObject.MouseMove += OnCanvasMouseMove;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            if(_movementController != null)
            {
                _movementController.TransformInfoChanged -= OnTransformInfoChanged;
                _movementController.UnbindEvents();
            }

            AssociatedObject.MouseMove -= OnCanvasMouseMove;
        }

        private void OnTransformInfoChanged(object sender, TransformInfo e)
        {
            _imageViewer?.UpdateCanvasTransform(
                new CanvasTransformInfo
                {
                    TransformInfo = e,
                    UpdateSource = ValueUpdateSource.UpdateFromSource,
                });
        }

        private void OnCanvasTransformChanged(object vm, CanvasTransformInfo info)
        {
            AssociatedObject.Transform(info);
        }

        private void OnCanvasMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var image = AssociatedObject.FindVisualChildren<Image>().FirstOrDefault();
            if (image is null || _imageViewer is null)
            {
                return;
            }

            _imageViewer.ImagePoint = AssociatedObject.ConvertToImagePoint(image, e.GetPosition(image), true);
        }

        private void OnCanvasResetRequested()
        {
            _movementController?.ResetSourceTransform();
        }
    }
}
