using System.Drawing;
using System.Drawing.Drawing2D;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public class DependencyLine : ConnectionBase
    {
        public DependencyLine(ClassObject from, ClassObject to) : base(from, to, "Dependency") { }

        public override void Draw(Graphics g)
        {
            var (start, end) = GetLinePoints();
            using (Pen pen = new Pen(Color.Gray, 2) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, start, end);
                DrawTriangleArrow(g, pen, end, start, true);
            }
        }
    }
}
