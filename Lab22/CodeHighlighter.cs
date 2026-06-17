using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Lab22
{
    public static class CodeHighlighter
    {
        public static void Highlight(RichTextBox rtb)
        {
            if (rtb == null) return;

            TextRange doc = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            doc.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Black);

            string[] keywords = { "int", "double", "if", "else", "for", "while" };

            foreach (string word in keywords)
            {
                TextPointer start = rtb.Document.ContentStart;

                while (start != null)
                {
                    TextRange range = FindWord(start, word);

                    if (range == null)
                    {
                        break;
                    }

                    range.ApplyPropertyValue(TextElement.ForegroundProperty,Brushes.Pink);

                    start = range.End;
                }
            }
        }

        private static TextRange FindWord(TextPointer start, string word)
        {
            while (start != null)
            {
                if (start.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string text = start.GetTextInRun(LogicalDirection.Forward);
                    int index = text.IndexOf(word);

                    if (index >= 0)
                    {
                        TextPointer startPos = start.GetPositionAtOffset(index);
                        TextPointer endPos = startPos.GetPositionAtOffset(word.Length);

                        return new TextRange(startPos, endPos);
                    }
                }

                start = start.GetNextContextPosition(LogicalDirection.Forward);
            }

            return null;
        }
    }
}
