using System;
using System.Drawing;
using System.Windows.Forms;
using Projekt01.Classes;
using Projekt01.Import;
using Projekt01.Lines;

namespace Projekt01
{
    public partial class Form1 : Form
    {
        private CDiagram diagram = new CDiagram();
        private string? pendingLineType = null;
        private ClassObject? pendingFrom = null;

        private float zoom = 1.0f;
        private Point panOffset = Point.Empty;
        private bool isPanning = false;
        private Point panStart = Point.Empty;

        public Form1()
        {
            InitializeComponent();
            pictureBox1.ContextMenuStrip = null;
            pictureBox1.MouseWheel += PictureBox1_MouseWheel;
            pictureBox1.MouseEnter += (s, e) => pictureBox1.Focus();
            diagram.DiagramChanged += () => pictureBox1.Invalidate();
        }

        private Point ScreenToWorld(Point p)
        {
            return new Point(
                (int)((p.X - panOffset.X) / zoom),
                (int)((p.Y - panOffset.Y) / zoom)
            );
        }

        private void AddClass_Click(object sender, EventArgs e)
        {
            Point centerScreen = new Point(pictureBox1.Width / 2, pictureBox1.Height / 2);
            Point centerWorld = ScreenToWorld(centerScreen);
            var obj = new ClassObject { X = centerWorld.X - 60, Y = centerWorld.Y - 40, ClassType = "class" };
            diagram.AddObject(obj);
        }

        private void EnumerationClassButton_Click(object sender, EventArgs e)
        {
            Point centerScreen = new Point(pictureBox1.Width / 2, pictureBox1.Height / 2);
            Point centerWorld = ScreenToWorld(centerScreen);
            var obj = new EnumerationClass { X = centerWorld.X - 60, Y = centerWorld.Y - 40, ClassType = "enum" };
            diagram.AddObject(obj);
        }

        private void InterfaceClassButton_Click(object sender, EventArgs e)
        {
            Point centerScreen = new Point(pictureBox1.Width / 2, pictureBox1.Height / 2);
            Point centerWorld = ScreenToWorld(centerScreen);
            var obj = new InterfaceClass { X = centerWorld.X - 60, Y = centerWorld.Y - 40, ClassType = "interface" };
            diagram.AddObject(obj);
        }

        private void PrimitiveClassButton_Click(object sender, EventArgs e)
        {
            Point centerScreen = new Point(pictureBox1.Width / 2, pictureBox1.Height / 2);
            Point centerWorld = ScreenToWorld(centerScreen);
            var obj = new PrimitiveClass { X = centerWorld.X - 60, Y = centerWorld.Y - 40, ClassType = "primitive" };
            diagram.AddObject(obj);
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.ResetTransform();
            e.Graphics.TranslateTransform(panOffset.X, panOffset.Y);
            e.Graphics.ScaleTransform(zoom, zoom);
            diagram.Draw(e.Graphics);
        }

        private void PictureBox1_MouseWheel(object? sender, MouseEventArgs e)
        {
            float oldZoom = zoom;
            zoom = e.Delta > 0 ? zoom * 1.1f : zoom / 1.1f;
            zoom = Math.Clamp(zoom, 0.1f, 10f);

            panOffset.X = (int)(e.X - (e.X - panOffset.X) * (zoom / oldZoom));
            panOffset.Y = (int)(e.Y - (e.Y - panOffset.Y) * (zoom / oldZoom));

            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && pendingLineType == null)
            {
                Point worldPoint = ScreenToWorld(e.Location);
                var clickedLine = diagram.GetConnectionAt(worldPoint);

                if (clickedLine != null)
                {
                    ContextMenuStrip menu = new ContextMenuStrip();
                    menu.Items.Add("Smazat", null, (s, ev) =>
                    {
                        diagram.Connections.Remove(clickedLine);
                        pictureBox1.Invalidate();
                    });

                    menu.Items.Add(new ToolStripSeparator());
                    string[] types = { "Association", "Aggregation", "Composition", "Generalization", "Realization", "Dependency" };

                    foreach (var t in types)
                    {
                        menu.Items.Add(t, null, (s, ev) =>
                        {
                            int idx = diagram.Connections.IndexOf(clickedLine);
                            if (idx >= 0)
                            {
                                diagram.Connections[idx] = CreateNewLine(clickedLine.From, clickedLine.To, t);
                                pictureBox1.Invalidate();
                            }
                        });
                    }

                    menu.Show(pictureBox1, e.Location);
                    return;
                }

                var clickedObject = diagram.GetObjectAt(worldPoint);
                if (clickedObject != null)
                {
                    using (FormEdit editForm = new FormEdit(clickedObject))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                            pictureBox1.Invalidate();
                    }
                    return;
                }

                isPanning = true;
                panStart = e.Location;
                Cursor = Cursors.Hand;
                return;
            }

            if (pendingLineType != null)
            {
                if (e.Button == MouseButtons.Right)
                {
                    pendingLineType = null;
                    pendingFrom = null;
                    Cursor = Cursors.Default;
                    return;
                }

                if (e.Button == MouseButtons.Left)
                {
                    Point worldPoint = ScreenToWorld(e.Location);
                    var clicked = diagram.GetObjectAt(worldPoint);

                    if (clicked != null)
                    {
                        if (pendingFrom == null)
                        {
                            pendingFrom = clicked;
                        }
                        else
                        {
                            diagram.AddConnection(pendingFrom, clicked, pendingLineType);
                            pendingFrom = null;
                            pendingLineType = null;
                            Cursor = Cursors.Default;
                        }
                    }
                    return;
                }
            }

            if (e.Button == MouseButtons.Left)
            {
                Point worldPoint = ScreenToWorld(e.Location);
                diagram.SelectObjectAt(worldPoint, e.Button);
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning)
            {
                panOffset.X += e.X - panStart.X;
                panOffset.Y += e.Y - panStart.Y;
                panStart = e.Location;
                pictureBox1.Invalidate();
                return;
            }

            Point worldPoint = ScreenToWorld(e.Location);
            var canvasSizeWorld = new Size((int)(pictureBox1.Width / zoom), (int)(pictureBox1.Height / zoom));
            diagram.MoveSelectedObject(worldPoint, canvasSizeWorld);
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isPanning && e.Button == MouseButtons.Right)
            {
                isPanning = false;
                Cursor = Cursors.Default;
                return;
            }

            if (e.Button == MouseButtons.Left)
                diagram.DeselectObject();
        }

        private void TogglePending(string type)
        {
            if (pendingLineType == type)
            {
                pendingLineType = null;
                pendingFrom = null;
                Cursor = Cursors.Default;
            }
            else
            {
                pendingLineType = type;
                pendingFrom = null;
                Cursor = Cursors.Cross;
            }
        }

        private ConnectionBase CreateNewLine(ClassObject from, ClassObject to, string type)
        {
            return type switch
            {
                "Aggregation" => new AggregationLine(from, to),
                "Composition" => new CompositionLine(from, to),
                "Generalization" => new GeneralizationLine(from, to),
                "Realization" => new RealizationLine(from, to),
                "Dependency" => new DependencyLine(from, to),
                _ => new AssociationLine(from, to)
            };
        }

        private void AssociationLine_Click(object sender, EventArgs e) => TogglePending("Association");
        private void AggregationLine_Click(object sender, EventArgs e) => TogglePending("Aggregation");
        private void CompositionLine_Click(object sender, EventArgs e) => TogglePending("Composition");
        private void GeneraliziationLine_Click(object sender, EventArgs e) => TogglePending("Generalization");
        private void RealizationLine_Click(object sender, EventArgs e) => TogglePending("Realization");
        private void DependencyLine_Click(object sender, EventArgs e) => TogglePending("Dependency");

        private void ExportButton_Click(object sender, EventArgs e)
        {
            using (FormExport exportForm = new FormExport(diagram.Objects, diagram.Connections, pictureBox1.Width, pictureBox1.Height))
            {
                exportForm.ShowDialog();
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }


        private void ImportButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        diagram.Objects.Clear();
                        diagram.Connections.Clear();

                        var imported = DiagramImporter.Import(dialog.FileName);
                        foreach (var obj in imported.Objects)
                            diagram.AddObject(obj);
                        foreach (var conn in imported.Connections)
                            diagram.Connections.Add(conn);

                        pictureBox1.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Chyba při importu: " + ex.Message);
                    }
                }
            }
        }
    }
}
