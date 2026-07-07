using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Projekt01.Classes;
using Projekt01.Lines;

namespace Projekt01.Export
{
    public class SaveToJPG
    {
        public void Save(List<ClassObject> classes, List<ConnectionBase> connections, string path)
        {
            if (classes == null || connections == null)
                throw new ArgumentNullException("Seznam tříd nebo spojů je null.");

            if (classes.Count == 0 && connections.Count == 0)
                throw new InvalidOperationException("Není co exportovat – diagram je prázdný.");

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            foreach (var cls in classes)
            {
                minX = Math.Min(minX, cls.X);
                minY = Math.Min(minY, cls.Y);
                maxX = Math.Max(maxX, cls.X + cls.Width);
                maxY = Math.Max(maxY, cls.Y + cls.Height);
            }

            foreach (var conn in connections)
            {
                Point p1 = conn.From.Center;
                Point p2 = conn.To.Center;

                minX = Math.Min(minX, Math.Min(p1.X, p2.X));
                minY = Math.Min(minY, Math.Min(p1.Y, p2.Y));
                maxX = Math.Max(maxX, Math.Max(p1.X, p2.X));
                maxY = Math.Max(maxY, Math.Max(p1.Y, p2.Y));
            }

            int margin = 50;
            minX -= margin;
            minY -= margin;
            maxX += margin;
            maxY += margin;

            int width = Math.Max(1, maxX - minX);
            int height = Math.Max(1, maxY - minY);

            using (Bitmap bmp = new Bitmap(width, height))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                g.TranslateTransform(-minX, -minY);

                foreach (var conn in connections)
                    conn.Draw(g);

                foreach (var cls in classes)
                    cls.Draw(g);

                bmp.Save(path, ImageFormat.Jpeg);
            }
        }
    }
}
