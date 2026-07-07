using System.Drawing;
using System.Drawing.Drawing2D;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public class RealizationLine : ConnectionBase
    {
        public RealizationLine(ClassObject from, ClassObject to) : base(from, to, "Realization") { }

        public override void Draw(Graphics g)
        {
            var (start, end) = GetLinePoints();
            using (Pen pen = new Pen(Color.Black, 2) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, start, end);
                DrawTriangleArrow(g, pen, end, start, false);
            }
        }
    }
}
