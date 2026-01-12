using ImageViewer.Interfaces;
using ImageViewer.Selectors;
using Prism.Mvvm;
using System.Windows;

namespace ImageViewer.ViewModels
{
    public class ImageViewModel : BindableBase, IDataTemplateMatcher<CanvasItemsTemplateSelector.InnerSelector>
    {
        private string? _imagePath;
        public string? ImagePath
        {
            get { return _imagePath; }
            set
            {
                GC.Collect();
                SetProperty(ref _imagePath, value);
            }
        }

        DataTemplate? IDataTemplateMatcher<CanvasItemsTemplateSelector.InnerSelector>.MatchTemplate(CanvasItemsTemplateSelector.InnerSelector selector)
        {
            return selector.ImageTemplate;
        }
    }
}
