using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;
using System.Linq;

namespace Lab22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            cmbFontFamily.ItemsSource =
                Fonts.SystemFontFamilies.OrderBy(f => f.Source);

            cmbFontSize.ItemsSource =
                new List<double>()
                {
                    8,9,10,11,12,14,16,18,
                    20,22,24,26,28,36,48,72
                };

            CreateDocument();
        }

        private RichTextBox GetActiveEditor()
        {
            TabItem tab = tabDocuments.SelectedItem as TabItem;

            if (tab == null)
                return null;

            return tab.Content as RichTextBox;
        }

        private void CreateDocument()
        {
            RichTextBox rtb = new RichTextBox();

            TabItem tab = new TabItem();

            tab.Header = "Document";
            tab.Content = rtb;

            tabDocuments.Items.Add(tab);
            tabDocuments.SelectedItem = tab;
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            CreateDocument();
        }

        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            Manager.OpenFile(tabDocuments);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Manager.SaveFile(GetActiveEditor());
        }

        private void btnLeft_Click(object sender, RoutedEventArgs e)
        {
            Formatter.AlignLeft(GetActiveEditor());
        }

        private void btnCenter_Click(object sender, RoutedEventArgs e)
        {
            Formatter.AlignCenter(GetActiveEditor());
        }

        private void btnRight_Click(object sender, RoutedEventArgs e)
        {
            Formatter.AlignRight(GetActiveEditor());
        }

        private void btnImage_Click(object sender, RoutedEventArgs e)
        {
            ImageManager.InsertImage(GetActiveEditor());
        }

        private void btnCode_Click(object sender, RoutedEventArgs e)
        {
            CodeHighlighter.Highlight(GetActiveEditor());
        }

        private void btnUA_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.SetUkrainian(this);
        }

        private void btnEN_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.SetEnglish(this);
        }

        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();

            if (rtb == null) return;

            rtb.Selection.ApplyPropertyValue(
                Inline.FontFamilyProperty,
                cmbFontFamily.SelectedItem);
        }

        private void cmbFontSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RichTextBox rtb = GetActiveEditor();

            if (rtb == null) return;

            if (cmbFontSize.SelectedItem != null)
            {
                rtb.Selection.ApplyPropertyValue(
                    Inline.FontSizeProperty,
                    cmbFontSize.SelectedItem);
            }
        }
    }
}