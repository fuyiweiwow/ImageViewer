using System.Windows.Controls;
using System.Windows;

namespace ImageViewer.Interfaces
{
    public interface IDataTemplateMatcher<TSelector> where TSelector : DataTemplateSelector
    {
        DataTemplate? MatchTemplate(TSelector selector);

    }
}
