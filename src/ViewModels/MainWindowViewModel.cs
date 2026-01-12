using ImageViewer.Controllers;
using ImageViewer.Enums;
using ImageViewer.Interfaces;
using ImageViewer.UIEvents;
using ImageViewer.Utils;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace ImageViewer.ViewModels
{
    public class MainWindowViewModel : BindableBase, IImageViewer
    {
        private double _zoomScale = 1.0;
        private Point _imagePoint = new();
        private ObservableCollection<object> _items = new();
        private ObservableCollection<TestButtonViewModel> _testButtons = new();
        private ImageViewModel _imageVm = new();
        IEventAggregator _eventAggregator;

        public double ZoomScale
        {
            get => _zoomScale;
            set
            {
                SetProperty(ref _zoomScale, value);
                ZoomScaleChanged?.Invoke(this, new CanvasTransformInfo
                {
                    TransformInfo = new TransformInfo
                    {
                        ScaleTransform = new ScaleTransform
                        {
                            ScaleX = value,
                            ScaleY = value
                        }
                    },
                    UpdateSource = ValueUpdateSource.UpdateFromUI
                });
            }
        }

        public Point ImagePoint { get => _imagePoint; set => SetProperty(ref _imagePoint, value); }

        public ObservableCollection<object> Items { get => _items; set => SetProperty(ref _items, value); }

        public ObservableCollection<TestButtonViewModel> TestButtons { get { return _testButtons; } set { SetProperty(ref _testButtons, value); } }


        public event EventHandler<CanvasTransformInfo>? ZoomScaleChanged;

        public DelegateCommand ResetCommand { get; set; }
        public DelegateCommand SelectImageCommand { get; set; }

        public MainWindowViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;

            ResetCommand = new DelegateCommand(TriggerResetCommand);
            SelectImageCommand = new DelegateCommand(TriggerSelectImage);

            Items.Add(_imageVm);
            TestButtons.Add(new TestButtonViewModel { Text = "Select image", Command = SelectImageCommand});
            TestButtons.Add(new TestButtonViewModel { Text = "Reset canvas", Command = ResetCommand });
        }

        private void TriggerSelectImage()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select image file",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                Multiselect = false,
                Filter = "Image file (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp|" +
                                    "JPG file (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                                    "PNG file (*.png)|*.png|" +
                                    "All files (*.*)|*.*",
                FilterIndex = 1,
                CheckFileExists = true,
                CheckPathExists = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _imageVm.ImagePath = openFileDialog.FileName;
            }
        }

        private void TriggerResetCommand()
        {
            _eventAggregator?.GetEvent<CanvasResetEvent>().Publish();
        }

        public void UpdateCanvasTransform(CanvasTransformInfo info)
        {
            switch (info.UpdateSource)
            {
                default:
                case ValueUpdateSource.UpdateFromSource:
                    SetProperty(ref _zoomScale, info.TransformInfo.ScaleTransform.ScaleX, nameof(ZoomScale));
                    break;
                case ValueUpdateSource.UpdateFromUI:
                    break;
            }
        }

    }
}
