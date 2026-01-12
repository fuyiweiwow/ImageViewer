using ImageViewer.Utils;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ImageViewer.Controllers
{
    internal abstract class ElementMouseController<T> where T : FrameworkElement
    {
        public event EventHandler<TransformInfo> TransformInfoChanged;

        public event EventHandler<Point>? MouseMoving;

        protected Point _moveStartPoint;

        protected TransformInfo? _transformInfo;

        protected T _source;

        protected static double _deltaFactor = 0.001;

        public ElementMouseController(T source)
        {
            _source = source;
        }

        /// <summary>
        /// Bind events with T
        /// </summary>
        public abstract void BindEvents();

        /// <summary>
        /// Unbind events with T
        /// </summary>
        public abstract void UnbindEvents();

        /// <summary>
        /// Reset transform
        /// </summary>
        public void ResetSourceTransform()
        {
            var dti = TransformInfo.GenerateDefault();
            _transformInfo.ScaleTransform.ScaleX = dti.ScaleTransform.ScaleX;
            _transformInfo.ScaleTransform.ScaleY = dti.ScaleTransform.ScaleY;

            _transformInfo.TranslateTransform.X = dti.TranslateTransform.X;
            _transformInfo.TranslateTransform.Y = dti.TranslateTransform.Y;

            TransformInfoChanged?.Invoke(this, _transformInfo);
        }

        /// <summary>
        /// Init a default transform if the source has no transform
        /// </summary>
        protected virtual void InitTransform()
        {
            if (_source.RenderTransform == Transform.Identity)
            {
                _transformInfo = TransformInfo.GenerateDefault();
                var tg = new TransformGroup();
                tg.Children.Add(_transformInfo.ScaleTransform);
                tg.Children.Add(_transformInfo.TranslateTransform);
                _source.RenderTransform = tg;
                return;
            }

            _transformInfo = AlterExistInfo();
        }

        /// <summary>
        /// Wheel events
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void PerformMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var control = e.Source as T;
            if (control is null)
            {
                return;
            }

            MouseWheelAction(e.Delta * _deltaFactor, control, e.GetPosition(control));
        }

        /// <summary>
        /// Mouse moving
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void PerformMouseMove(object sender, MouseEventArgs e)
        {
            var control = e.Source as T;
            if (control is null)
            {
                return;
            }

            MouseMoveAction(control, e.GetPosition(control));
        }

        /// <summary>
        /// Mouse left button down event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void PerformMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var control = e.Source as T;
            if (control is null)
            {
                return;
            }

            MouseLeftButtonDownAction(control, e.GetPosition(control));
        }

        /// <summary>
        /// Mouse left button up event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void PerformMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var control = e.Source as T;
            if (control is null)
            {
                return;
            }

            MouseLeftButtonUpAction(control);
        }

        /// <summary>
        /// Mouse wheel action (RenderTransform of the control required to be a transformGroup conatins one scaleTransform and one translateTransform, can customize)
        /// </summary>
        /// <param name="delta"></param>
        /// <param name="source"></param>
        /// <param name="position"></param>
        protected virtual void MouseWheelAction(double delta, T source, Point position)
        {
            var group = source.RenderTransform as TransformGroup;

            if (group is null || group.Children.Count < 2)
            {
                return;
            }

            var (scf, ttf) = Utils.Utils.GetInfoInGroup(group);

            if (scf is null || ttf is null)
            {
                return;
            }

            ControllerHelper.PerformWheelTransform(delta, position, ttf, scf,
                new TransformCoe
                {
                    MinScale = Settings.ScaleTransform_Min_Value,
                    MaxScale = Settings.ScaleTransform_Max_Value,
                    BaseSensitivity = 0.3,
                });
            TransformInfoChanged?.Invoke(this, _transformInfo);
        }

        /// <summary>
        /// 鼠标左键按下动作
        /// </summary>
        /// <param name="source"></param>
        /// <param name="postion"></param>
        protected virtual void MouseLeftButtonDownAction(T source, Point postion)
        {
            _moveStartPoint = postion;
            source.Cursor = Cursors.Hand;
            source.CaptureMouse();
        }

        /// <summary>
        /// 鼠标左键弹起动作
        /// </summary>
        /// <param name="source"></param>
        protected virtual void MouseLeftButtonUpAction(T source)
        {
            source.Cursor = Cursors.Arrow;
            source.ReleaseMouseCapture();
        }

        /// <summary>
        /// 鼠标移动动作
        /// </summary>
        /// <param name="source"></param>
        /// <param name="postion"></param>
        /// <param name="ttf"></param>
        /// <returns></returns>
        protected virtual void MouseMoveAction(T source, Point postion)
        {
            var group = source.RenderTransform as TransformGroup;

            if (group is null || group.Children.Count < 2)
            {
                return;
            }

            var ttf = group.Children.FirstOrDefault(p => p is TranslateTransform) as TranslateTransform;

            if (ttf is null)
            {
                return;
            }

            MouseMovingAction(source, postion);

            if (!source.IsMouseCaptured)
            {
                return;
            }

            ttf.X += postion.X - _moveStartPoint.X;
            ttf.Y += postion.Y - _moveStartPoint.Y;
            TransformInfoChanged?.Invoke(this, _transformInfo);
        }

        /// <summary>
        /// 鼠标移动中动作
        /// </summary>
        /// <param name="source"></param>
        /// <param name="postion"></param>
        protected virtual void MouseMovingAction(T source, Point postion)
        {
            MouseMoving?.Invoke(this, postion);
        }

        private TransformInfo AlterExistInfo()
        {
            var rt = _source.RenderTransform;
            var dti = TransformInfo.GenerateDefault();
            if (rt is TransformGroup group)
            {
                var (scf, ttf) = Utils.Utils.GetInfoInGroup(group);

                if (scf is null)
                {
                    scf = dti.ScaleTransform;
                }

                if (ttf is null)
                {
                    ttf = dti.TranslateTransform;
                }

                dti.ScaleTransform = scf;
                dti.TranslateTransform = ttf;

                return dti;
            }

            var tg = new TransformGroup();
            tg.Children.Add(rt);

            var (escf, ettf) = Utils.Utils.GetInfoInGroup(tg);

            if (escf is null)
            {
                escf = dti.ScaleTransform;
                tg.Children.Add(escf);
            }

            if (ettf is null)
            {
                ettf = dti.TranslateTransform;
                tg.Children.Add(ettf);
            }

            _source.RenderTransform = tg;

            return dti;
        }
    }
}
