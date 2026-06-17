using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Documents;

namespace Lab22
{
    public static class Formatter
    {
        public static void AlignLeft(RichTextBox rtb)
        {
            if (rtb == null) return;

            rtb.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
        }

        public static void AlignCenter(RichTextBox rtb)
        {
            if (rtb == null) return;

            rtb.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
        }

        public static void AlignRight(RichTextBox rtb)
        {
            if (rtb == null) return;

            rtb.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
        }
    }
}
