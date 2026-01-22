using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Kursovai.ViewModel.CreateEntityViewModel
{
    public partial class CreateEntityViewModel
    {
        public class ImageItem
        {
            public string FilePath { get; set; }
            public ImageSource ImageSource { get; set; }
            public byte[] ImageData { get; set; } 

            public ImageItem(BitmapImage image, string filePath)
            {
                ImageSource = image;
                FilePath = filePath;
            }
        }


    }
}

