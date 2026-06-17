using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Win32;
using System.Windows;

namespace Lab22
{
    public static class Manager
    {
        public static void OpenFile(TabControl tabs)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "RTF files (*.rtf)|*.rtf";

            if (ofd.ShowDialog() == true)
            {
                RichTextBox rtb = new RichTextBox();
                TextRange range = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);

                using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                {
                    range.Load(fs, DataFormats.Rtf);
                }

                TabItem tab = new TabItem();

                tab.Header = "Document";
                tab.Content = rtb;

                tabs.Items.Add(tab);
                tabs.SelectedItem = tab;
            }
        }

        public static void SaveFile(RichTextBox rtb)
        {
            if (rtb == null) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "RTF files (*.rtf)|*.rtf";

            if (sfd.ShowDialog() == true)
            {
                TextRange range = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);

                using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                {
                    range.Save(fs, DataFormats.Rtf);
                }
            }
        }
    }
}
