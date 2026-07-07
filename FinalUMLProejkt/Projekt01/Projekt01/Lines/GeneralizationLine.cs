using System.Drawing;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public class GeneralizationLine : ConnectionBase
    {
        public GeneralizationLine(ClassObject from, ClassObject to) : base(from, to, "Generalization") { }

        public override void Draw(Graphics g)
        {
            var (start, end) = GetLinePoints();
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen, start, end);
                DrawTriangleArrow(g, pen, end, start, false);
            }
        }
    }
}
