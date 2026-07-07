using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Projekt01.Classes;

namespace Projekt01.Lines
{
    public abstract class ConnectionBase
    {
        public ClassObject From { get; }
        public ClassObject To { get; }
        public string Type { get; set; }

        protected ConnectionBase(ClassObject from, ClassObject to, string type)
        {
            From = from;
            To = to;
            Type = type;
        }

        public abstract void Draw(Graphics g);

        protected (Point start, Point end) GetLinePoints()
        {
            Point centerFrom = new Point(From.X + From.Width / 2, From.Y + From.Height / 2);
            Point centerTo = new Point(To.X + To.Width / 2, To.Y + To.Height / 2);

            Point start = IntersectRectangleEdge(From, centerFrom, centerTo);
            Point end = IntersectRectangleEdge(To, centerTo, centerFrom);

            return (start, end);
        }

        private Point IntersectRectangleEdge(ClassObject obj, Point from, Point to)
        {
            Rectangle rect = new Rectangle(obj.X, obj.Y, obj.Width, obj.Height);
            double dx = to.X - from.X;
            double dy = to.Y - from.Y;

            Point? best = null;
            double bestDist = double.MaxValue;

            if (Math.Abs(dy) > 0.001)
            {
                double t = (rect.Top - from.Y) / dy;
                if (t >= 0 && t <= 1)
                {
                    int x = (int)(from.X + t * dx);
                    if (x >= rect.Left && x <= rect.Right)
                    {
                        double dist = Distance(from, new Point(x, rect.Top));
                        if (dist < bestDist) { bestDist = dist; best = new Point(x, rect.Top); }
                    }
                }

                t = (rect.Bottom - from.Y) / dy;
                if (t >= 0 && t <= 1)
                {
                    int x = (int)(from.X + t * dx);
                    if (x >= rect.Left && x <= rect.Right)
                    {
                        double dist = Distance(from, new Point(x, rect.Bottom));
                        if (dist < bestDist) { bestDist = dist; best = new Point(x, rect.Bottom); }
                    }
                }
            }

            if (Math.Abs(dx) > 0.001)
            {
                double t = (rect.Left - from.X) / dx;
                if (t >= 0 && t <= 1)
                {
                    int y = (int)(from.Y + t * dy);
                    if (y >= rect.Top && y <= rect.Bottom)
                    {
                        double dist = Distance(from, new Point(rect.Left, y));
                        if (dist < bestDist) { bestDist = dist; best = new Point(rect.Left, y); }
                    }
                }

                t = (rect.Right - from.X) / dx;
                if (t >= 0 && t <= 1)
                {
                    int y = (int)(from.Y + t * dy);
                    if (y >= rect.Top && y <= rect.Bottom)
                    {
                        double dist = Distance(from, new Point(rect.Right, y));
                        if (dist < bestDist) { bestDist = dist; best = new Point(rect.Right, y); }
                    }
                }
            }

            return best ?? from;
        }

        private double Distance(Point a, Point b)
        {
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public bool Contains(Point p)
        {
            var (start, end) = GetLinePoints();
            double distance = DistancePointToLine(p, start, end);
            return distance < 6;
        }

        private double DistancePointToLine(Point p, Point a, Point b)
        {
            double A = p.X - a.X;
            double B = p.Y - a.Y;
            double C = b.X - a.X;
            double D = b.Y - a.Y;

            double dot = A * C + B * D;
            double lenSq = C * C + D * D;
            double param = lenSq != 0 ? dot / lenSq : -1;

            double xx, yy;
            if (param < 0) { xx = a.X; yy = a.Y; }
            else if (param > 1) { xx = b.X; yy = b.Y; }
            else { xx = a.X + param * C; yy = a.Y + param * D; }

            double dx = p.X - xx;
            double dy = p.Y - yy;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        protected void GetSafeDirection(Point tip, Point from, out double ux, out double uy, out double len)
        {
            double dx = tip.X - from.X;
            double dy = tip.Y - from.Y;
            len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.1) len = 0.1; 
            ux = dx / len;
            uy = dy / len;
        }

        protected int GetSafeSize(double len, int defaultSize) => (int)Math.Min(len / 2, defaultSize);

        protected void DrawDiamond(Graphics g, Pen pen, Point tip, Point from, bool filled)
        {
            GetSafeDirection(tip, from, out double ux, out double uy, out double len);
            int size = GetSafeSize(len, 12);

            Point p1 = new Point((int)(tip.X - ux * size), (int)(tip.Y - uy * size));
            Point p2 = new Point((int)(p1.X - uy * size / 2), (int)(p1.Y + ux * size / 2));
            Point p3 = new Point((int)(p1.X + uy * size / 2), (int)(p1.Y - ux * size / 2));
            Point[] diamond = { tip, p2, p1, p3 };

            if (filled) g.FillPolygon(Brushes.Black, diamond);
            g.DrawPolygon(pen, diamond);
        }

        protected void DrawTriangleArrow(Graphics g, Pen pen, Point tip, Point from, bool filled)
        {
            GetSafeDirection(tip, from, out double ux, out double uy, out double len);
            int size = GetSafeSize(len, 14);

            Point p1 = tip;
            Point p2 = new Point((int)(tip.X - ux * size - uy * size / 2), (int)(tip.Y - uy * size + ux * size / 2));
            Point p3 = new Point((int)(tip.X - ux * size + uy * size / 2), (int)(tip.Y - uy * size - ux * size / 2));
            Point[] triangle = { p1, p2, p3 };

            if (filled) g.FillPolygon(Brushes.Black, triangle);
            g.DrawPolygon(pen, triangle);
        }
    }
}
