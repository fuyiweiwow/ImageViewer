using System.Windows.Media;
using System.Windows;

namespace ImageViewer.Utils
{
    public static class Utils
    {
        public static IEnumerable<T> FindVisualChildren<T>(this DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
            {
                yield break;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                if (child != null && child is T)
                {
                    yield return (T)child;
                }

                foreach (T item in child.FindVisualChildren<T>())
                {
                    yield return item;
                }
            }
        }

        public static T FindParent<T>(this DependencyObject child) where T : DependencyObject
        {
            var parentObject = VisualTreeHelper.GetParent(child);
            if (parentObject == null)
            {
                return null;
            }

            if (parentObject is T parent)
            {
                return parent;
            }
            else
            {
                return FindParent<T>(parentObject);
            }
        }

        internal static (ScaleTransform, TranslateTransform) GetInfoInGroup(TransformGroup group)
        {
            ScaleTransform scf = null;
            TranslateTransform ttf = null;
            foreach (var child in group.Children)
            {
                if (scf != null && ttf != null)
                {
                    break;
                }

                if (scf is null && child is ScaleTransform)
                {
                    scf = child as ScaleTransform;
                    continue;
                }

                if (ttf is null && child is TranslateTransform)
                {
                    ttf = child as TranslateTransform;
                }
            }

            return (scf, ttf);
        }

    }
}
