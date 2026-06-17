using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab22
{
    public static class LanguageManager
    {
        public static void SetUkrainian(MainWindow window)
        {
            window.Title = "Текстовий редактор";
            window.btnNew.Content = "Новий";
            window.btnOpen.Content = "Відкрити";
            window.btnSave.Content = "Зберегти";
        }

        public static void SetEnglish(MainWindow window)
        {
            window.Title = "Text Editor";
            window.btnNew.Content = "New";
            window.btnOpen.Content = "Open";
            window.btnSave.Content = "Save";
        }
    }
}
