using System.Drawing;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public class AssociationLine : ConnectionBase
    {
        public AssociationLine(ClassObject from, ClassObject to)
            : base(from, to, "Association") { }

        public override void Draw(Graphics g)
        {
            var (start, end) = GetLinePoints();
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen, start, end);
            }
        }
    }
}
