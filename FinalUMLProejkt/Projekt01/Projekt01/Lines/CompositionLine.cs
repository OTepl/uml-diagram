using System.Drawing;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public class CompositionLine : ConnectionBase
    {
        public CompositionLine(ClassObject from, ClassObject to) : base(from, to, "Composition") { }

        public override void Draw(Graphics g)
        {
            var (start, end) = GetLinePoints();
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen, start, end);
                DrawDiamond(g, pen, end, start, true);
            }
        }
    }
}
