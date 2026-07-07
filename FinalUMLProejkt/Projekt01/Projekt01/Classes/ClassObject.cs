using System;
using System.Collections.Generic;
using System.Drawing;

namespace Projekt01.Classes
{
    public class ClassObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; } = 120;
        public int Height { get; set; } = 80;

        public string Name { get; set; } = "Class";
        public string ClassType { get; set; } = "class";
        public bool IsAbstract { get; set; } = false;
        public List<Attributes> Attributes { get; set; } = new List<Attributes>();
        public List<Operations> Operations { get; set; } = new List<Operations>();

        public string? BaseClass { get; set; } = null;
        public List<string> Interfaces { get; set; } = new List<string>();

        public Point Center => new Point(X + Width / 2, Y + Height / 2);

        public virtual List<string> GetHeaderLines()
        {
            var lines = new List<string>();
            if (IsAbstract && ClassType == "class") lines.Add("«abstract»");

            switch (ClassType)
            {
                case "interface":
                    lines.Add("«interface»");
                    lines.Add("class");
                    break;
                case "enum":
                    lines.Add("enum");
                    break;
                case "primitive":
                    lines.Add("primitive");
                    break;
                default:
                    lines.Add("class");
                    break;
            }

            return lines;
        }

        public virtual Font GetHeaderFont()
            => IsAbstract && ClassType == "class" ? new Font("Arial", 10, FontStyle.Italic) : new Font("Arial", 10);

        public void UpdateSize(Graphics g)
        {
            int rowHeight = 20;
            int padding = 10;

            var headerLines = GetHeaderLines();
            int headerHeight = headerLines.Count * rowHeight;

            int maxTextWidth = 0;
            using (Font font = new Font("Arial", 10))
            {
                foreach (var line in headerLines)
                    maxTextWidth = Math.Max(maxTextWidth, (int)g.MeasureString(line, font).Width);

                foreach (var attr in Attributes)
                    maxTextWidth = Math.Max(maxTextWidth, (int)g.MeasureString(attr.ToString(), font).Width);

                foreach (var op in Operations)
                {
                    bool isOpAbstract = IsAbstractOperation(op);
                    Font opFont = isOpAbstract ? new Font("Arial", 10, FontStyle.Italic) : font;
                    maxTextWidth = Math.Max(maxTextWidth, (int)g.MeasureString(op.ToString(), opFont).Width);
                }
            }

            Width = maxTextWidth + padding * 2;
            Height = headerHeight + Attributes.Count * rowHeight + Operations.Count * rowHeight;
        }

        public void Draw(Graphics g)
        {
            UpdateSize(g);
            using (Pen pen = new Pen(Color.Black, 2))
            using (Brush brush = new SolidBrush(Color.LightBlue))
            using (Font font = new Font("Arial", 10))
            {
                int rowHeight = 20;
                int padding = 10;

                var headerLines = GetHeaderLines();
                Rectangle rect = new Rectangle(X, Y, Width, Height);

                g.FillRectangle(brush, rect);
                g.DrawRectangle(pen, rect);

                for (int i = 0; i < headerLines.Count; i++)
                {
                    bool italic = IsAbstract && ClassType == "class";
                    Font f = italic ? new Font("Arial", 10, FontStyle.Italic) : font;
                    g.DrawString(headerLines[i], f, Brushes.Black,
                        X + Width / 2, Y + i * rowHeight + rowHeight / 2,
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }

                int headerHeight = headerLines.Count * rowHeight;
                g.DrawLine(pen, X, Y + headerHeight, X + Width, Y + headerHeight);

                for (int i = 0; i < Attributes.Count; i++)
                    g.DrawString(Attributes[i].ToString(), font, Brushes.Black,
                        X + padding, Y + headerHeight + i * rowHeight);

                if (Attributes.Count > 0)
                    g.DrawLine(pen, X, Y + headerHeight + Attributes.Count * rowHeight, X + Width, Y + headerHeight + Attributes.Count * rowHeight);

                for (int i = 0; i < Operations.Count; i++)
                {
                    var op = Operations[i];
                    Font opFont = IsAbstractOperation(op) ? new Font("Arial", 10, FontStyle.Italic) : font;
                    g.DrawString(op.ToString(), opFont, Brushes.Black,
                        X + padding, Y + headerHeight + Attributes.Count * rowHeight + i * rowHeight);
                }
            }
        }

        private bool IsAbstractOperation(Operations op)
        {
            return op.IsAbstract || IsAbstract && ClassType == "class";
        }

        public bool ContainsPoint(int mouseX, int mouseY)
            => mouseX >= X && mouseX <= X + Width && mouseY >= Y && mouseY <= Y + Height;
    }
}
