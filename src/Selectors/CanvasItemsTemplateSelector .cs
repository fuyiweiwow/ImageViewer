using System.Windows.Controls;
using System.Windows;
using System.Windows.Markup;
using ImageViewer.Interfaces;

namespace ImageViewer.Selectors
{
    internal class CanvasItemsTemplateSelector : MarkupExtension
    {
        public class InnerSelector : DataTemplateSelector
        {
            public DataTemplate? ImageTemplate { get; set; }

            public override DataTemplate SelectTemplate(object item, DependencyObject container)
            {
                if (item is IDataTemplateMatcher<InnerSelector> macher)
                {
                    return macher.MatchTemplate(this);
                }

                return base.SelectTemplate(item, container);
            }
        }

        private InnerSelector _selector = new InnerSelector();

        public DataTemplate? ImageTemplate
        {
            get { return _selector.ImageTemplate; }
            set { _selector.ImageTemplate = value; }
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _selector;
        }
    }
}
