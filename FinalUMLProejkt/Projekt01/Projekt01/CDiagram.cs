using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Projekt01.Classes;
using Projekt01.Lines;

namespace Projekt01
{
    public class CDiagram
    {
        public List<ClassObject> Objects { get; set; } = new List<ClassObject>();
        public List<ConnectionBase> Connections { get; set; } = new List<ConnectionBase>();
        public ClassObject? SelectedObject { get; private set; } = null;

        private Point mouseOffset;
        public event Action? DiagramChanged;

        public void AddObject(ClassObject obj)
        {
            Objects.Add(obj);
            DiagramChanged?.Invoke();
        }

        public void RemoveObject(ClassObject obj)
        {
            Objects.Remove(obj);
            Connections.RemoveAll(c => ReferenceEquals(c.From, obj) || ReferenceEquals(c.To, obj));
            DiagramChanged?.Invoke();
        }

        public void AddConnection(ClassObject from, ClassObject to, string type)
        {
            if (ContainsConnection(from, to))
                return;

            ConnectionBase connection = type switch
            {
                "Association" => new AssociationLine(from, to),
                "Aggregation" => new AggregationLine(from, to),
                "Composition" => new CompositionLine(from, to),
                "Generalization" => new GeneralizationLine(from, to),
                "Realization" => new RealizationLine(from, to),
                "Dependency" => new DependencyLine(from, to),
                _ => new AssociationLine(from, to)
            };

            Connections.Add(connection);
            DiagramChanged?.Invoke();
        }

        public bool ContainsConnection(ClassObject a, ClassObject b)
        {
            foreach (var c in Connections)
            {
                bool sameDirection = ReferenceEquals(c.From, a) && ReferenceEquals(c.To, b);
                bool oppositeDirection = ReferenceEquals(c.From, b) && ReferenceEquals(c.To, a);
                if (sameDirection || oppositeDirection)
                    return true;
            }
            return false;
        }

        public void Draw(Graphics g)
        {
            foreach (var conn in Connections)
                conn.Draw(g);

            foreach (var obj in Objects)
                obj.Draw(g);
        }

        public ClassObject? GetObjectAt(Point p)
        {
            foreach (var obj in Objects)
                if (obj.ContainsPoint(p.X, p.Y))
                    return obj;
            return null;
        }

        public ConnectionBase? GetConnectionAt(Point p)
        {
            foreach (var conn in Connections)
                if (conn.Contains(p))
                    return conn;
            return null;
        }

        public void SelectObjectAt(Point p, MouseButtons button)
        {
            if (button != MouseButtons.Left) return;
            SelectedObject = GetObjectAt(p);
            if (SelectedObject != null)
                mouseOffset = new Point(p.X - SelectedObject.X, p.Y - SelectedObject.Y);
        }

        public void MoveSelectedObject(Point mousePos, Size canvasSize)
        {
            if (SelectedObject == null) return;
            SelectedObject.X = mousePos.X - mouseOffset.X;
            SelectedObject.Y = mousePos.Y - mouseOffset.Y;
            DiagramChanged?.Invoke();
        }

        public void DeselectObject() => SelectedObject = null;
    }
}
