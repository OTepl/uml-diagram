using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Projekt01.Classes;
using Projekt01.Export;
using Projekt01.Lines;

namespace Projekt01
{
    public partial class FormExport : Form
    {
        private readonly List<ClassObject> classes;
        private readonly List<ConnectionBase> connections;
        private readonly int canvasWidth;
        private readonly int canvasHeight;

        public FormExport(List<ClassObject> cls, List<ConnectionBase> conn, int width, int height)
        {
            InitializeComponent();
            classes = cls;
            connections = conn;
            canvasWidth = width;
            canvasHeight = height;
        }

        private void PathChoose_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TextBoxPath.Text = dialog.FileName;
                }
            }
        }


        private void SaveButton_Click(object sender, EventArgs e)
        {
            string folderPath = TextBoxPath.Text;
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                MessageBox.Show("Zadejte cestu!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var duplicateClasses = classes
                .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateClasses.Count > 0)
            {
                MessageBox.Show(
                    $"Duplicitní názvy tříd: {string.Join(", ", duplicateClasses)}",
                    "Chyba – duplicitní třídy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            foreach (var cls in classes)
            {
                var duplicateMethods = cls.Operations
                    .GroupBy(op => op.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

                if (duplicateMethods.Count > 0)
                {
                    MessageBox.Show(
                        $"Třída '{cls.Name}' obsahuje duplicitní názvy metod: {string.Join(", ", duplicateMethods)}",
                        "Chyba – duplicitní metody",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
            }

            string? namespaceName = null;
            if (CSCheckBox.Checked)
            {
                if (MessageBox.Show("Pojmenujte Namespace pro .cs", "Namespace", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    namespaceName = Microsoft.VisualBasic.Interaction.InputBox("Zadejte název namespace:", "Namespace", "MyNamespace");
                    if (string.IsNullOrWhiteSpace(namespaceName))
                        namespaceName = null;
                }
            }

            bool saved = false;

            if (JSONCheckBox.Checked)
            {
                SaveToJSON saver = new SaveToJSON();
                saver.Save(classes, connections, folderPath + ".json");
                saved = true;
            }

            if (CSCheckBox.Checked)
            {
                SaveToCSHARP saver = new SaveToCSHARP();
                saver.Save(classes, connections, folderPath, namespaceName);
                saved = true;
            }

            if (JPGCheckBox.Checked)
            {
                SaveToJPG saver = new SaveToJPG();
                saver.Save(classes, connections, folderPath + ".jpg");
                saved = true;
            }

            if (!saved)
            {
                MessageBox.Show("Vyberte alespoň jeden formát!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Export hotov!", "Úspěch", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
