using System.Windows.Media;

namespace ImageViewer.Controllers
{
    public class TransformInfo
    {
        public TranslateTransform? TranslateTransform { get; set; }

        public ScaleTransform? ScaleTransform { get; set; }

        /// <summary>
        /// Create a struct contains two default transforms
        /// </summary>
        /// <param name="scaleX"></param>
        /// <param name="scaleY"></param>
        /// <param name="translateX"></param>
        /// <param name="translateY"></param>
        /// <returns></returns>
        public static TransformInfo GenerateDefault(
            double scaleX = 1.0,
            double scaleY = 1.0,
            double translateX = 0.0,
            double translateY = 0.0)
        {
            var ti = new TransformInfo
            {
                TranslateTransform = new TranslateTransform
                {
                    X = translateX,
                    Y = translateY
                },

                ScaleTransform = new ScaleTransform
                {
                    ScaleX = scaleX,
                    ScaleY = scaleY
                }
            };

            return ti;
        }


    }
}
