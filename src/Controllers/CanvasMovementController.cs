using System.Windows.Controls;

namespace ImageViewer.Controllers
{
    internal class CanvasMovementController : ElementMouseController<Canvas>
    {
        #region ElementMouseController
        public CanvasMovementController(Canvas canvas) : base(canvas)
        {
            InitTransform();
        }

        public override void BindEvents()
        {
            BindEventsImpl();
        }

        public override void UnbindEvents()
        {
            UnbindEventsImpl();
        }

        #endregion

        protected virtual void BindEventsImpl()
        {
            _source.MouseLeftButtonDown += PerformMouseLeftButtonDown;
            _source.MouseLeftButtonUp += PerformMouseLeftButtonUp;
            _source.MouseMove += PerformMouseMove;
            _source.MouseWheel += PerformMouseWheel;
        }

        protected virtual void UnbindEventsImpl()
        {
            _source.MouseLeftButtonDown -= PerformMouseLeftButtonDown;
            _source.MouseLeftButtonUp -= PerformMouseLeftButtonUp;
            _source.MouseMove -= PerformMouseMove;
            _source.MouseWheel -= PerformMouseWheel;
        }
    }
}
