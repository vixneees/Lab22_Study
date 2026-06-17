using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Documents;

namespace Lab22
{
    public static class ImageManager
    {
        public static void InsertImage(RichTextBox rtb)
        {
            if (rtb == null) return;
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage(new Uri(ofd.FileName));

                Image image = new Image();
                image.Source = bitmap;
                image.Width = 200;

                new InlineUIContainer(image, rtb.CaretPosition);
            }
        }
    }
}
