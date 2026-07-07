using System;
using System.Windows.Forms;
using Projekt01.Classes;

namespace Projekt01
{
    public partial class FormEdit : Form
    {
        private ClassObject editingClass;

        private readonly string[] visibilityOptions = { "+", "-", "#", "~" };
        private readonly string[] typeOptions = {
            "int", "string", "bool", "double", "float", "decimal", "char", "byte", "short", "long",
            "uint", "ulong", "DateTime", "TimeSpan", "Guid", "object",
            "List<T>", "Dictionary<TKey, TValue>", "IEnumerable<T>", "Array", "Tuple<T1, T2>",
            "void", "dynamic", "var"
        };

        private readonly string[] returnTypeOptions = {
            "void", "int", "string", "bool", "double", "float", "decimal", "char", "byte", "short", "long",
            "uint", "ulong", "DateTime", "TimeSpan", "Guid", "object",
            "List<T>", "Dictionary<TKey, TValue>", "IEnumerable<T>", "Array", "Tuple<T1, T2>",
            "dynamic", "var"
        };

        private readonly string[] classTypeOptions = { "class", "interface", "enum", "primitive" };

        public event Action<ClassObject>? DeleteRequested;

        public FormEdit(ClassObject obj)
        {
            InitializeComponent();
            editingClass = obj;

            NameClass.Text = editingClass.Name;

            TypeClass.Items.AddRange(classTypeOptions);
            TypeClass.SelectedItem = editingClass.ClassType;
            TypeClass.DropDownStyle = ComboBoxStyle.DropDownList;

            AbstractChoose.Checked = editingClass.IsAbstract;

            TypeAttributes.Items.AddRange(visibilityOptions);
            TypeAttributes.SelectedIndex = 0;
            TypeAttributes.DropDownStyle = ComboBoxStyle.DropDownList;

            DataTypeAttributes.Items.AddRange(typeOptions);
            DataTypeAttributes.SelectedIndex = 0;
            DataTypeAttributes.DropDownStyle = ComboBoxStyle.DropDown;

            TypeOperations.Items.AddRange(visibilityOptions);
            TypeOperations.SelectedIndex = 0;
            TypeOperations.DropDownStyle = ComboBoxStyle.DropDownList;

            DataTypeOperations.Items.AddRange(returnTypeOptions);
            DataTypeOperations.SelectedIndex = 0;
            DataTypeOperations.DropDownStyle = ComboBoxStyle.DropDown;

            SetupGrids();
            RefreshAttributesGrid();
            RefreshOperationsGrid();
        }

        private void SetupGrids()
        {
            if (dataGridViewAttributes.Columns.Count == 0)
            {
                dataGridViewAttributes.Columns.Add("Visibility", "Visibility");
                dataGridViewAttributes.Columns.Add("Name", "Name");
                dataGridViewAttributes.Columns.Add("Type", "Type");
            }

            if (dataGridViewOperations.Columns.Count == 0)
            {
                dataGridViewOperations.Columns.Add("Visibility", "Visibility");
                dataGridViewOperations.Columns.Add("Name", "Name");
                dataGridViewOperations.Columns.Add("ReturnType", "Return Type");
            }
        }

        private void RefreshAttributesGrid()
        {
            SetupGrids();
            dataGridViewAttributes.Rows.Clear();
            foreach (var attr in editingClass.Attributes)
                dataGridViewAttributes.Rows.Add(attr.Visibility, attr.Name, attr.Type);
        }

        private void RefreshOperationsGrid()
        {
            SetupGrids();
            dataGridViewOperations.Rows.Clear();
            foreach (var op in editingClass.Operations)
                dataGridViewOperations.Rows.Add(op.Visibility, op.Name, op.ReturnType);
        }

        private void dataGridViewAttributes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewAttributes.CurrentRow != null)
            {
                int idx = dataGridViewAttributes.CurrentRow.Index;
                var attr = editingClass.Attributes[idx];
                TypeAttributes.SelectedItem = attr.Visibility;
                NameAttributes.Text = attr.Name;
                DataTypeAttributes.SelectedItem = attr.Type;
            }
        }

        private void dataGridViewOperations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewOperations.CurrentRow != null)
            {
                int idx = dataGridViewOperations.CurrentRow.Index;
                var op = editingClass.Operations[idx];
                TypeOperations.SelectedItem = op.Visibility;
                NameOperations.Text = op.Name;
                DataTypeOperations.SelectedItem = op.ReturnType;
            }
        }

        private void AddAttributes_Click(object sender, EventArgs e)
        {
            string vis = TypeAttributes.SelectedItem?.ToString() ?? "+";
            string name = NameAttributes.Text.Trim();
            string type = DataTypeAttributes.SelectedItem?.ToString() ?? "int";

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Zadej jméno atributu!");
                return;
            }

            editingClass.Attributes.Add(new Attributes(name, type, vis));
            RefreshAttributesGrid();
        }

        private void EditAttributes_Click(object sender, EventArgs e)
        {
            if (dataGridViewAttributes.CurrentRow != null)
            {
                int idx = dataGridViewAttributes.CurrentRow.Index;
                editingClass.Attributes[idx].Visibility = TypeAttributes.SelectedItem?.ToString() ?? "+";
                editingClass.Attributes[idx].Name = NameAttributes.Text.Trim();
                editingClass.Attributes[idx].Type = DataTypeAttributes.SelectedItem?.ToString() ?? "int";
                RefreshAttributesGrid();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridViewAttributes.CurrentRow != null)
            {
                int idx = dataGridViewAttributes.CurrentRow.Index;
                editingClass.Attributes.RemoveAt(idx);
                RefreshAttributesGrid();
            }
        }

        private void AddOperations_Click(object sender, EventArgs e)
        {
            string vis = TypeOperations.SelectedItem?.ToString() ?? "+";
            string name = NameOperations.Text.Trim();
            string returnType = DataTypeOperations.SelectedItem?.ToString() ?? "void";

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Zadej jméno operace!");
                return;
            }

            editingClass.Operations.Add(new Operations(name, returnType, vis));
            RefreshOperationsGrid();
        }

        private void EditOperations_Click(object sender, EventArgs e)
        {
            if (dataGridViewOperations.CurrentRow != null)
            {
                int idx = dataGridViewOperations.CurrentRow.Index;
                editingClass.Operations[idx].Visibility = TypeOperations.SelectedItem?.ToString() ?? "+";
                editingClass.Operations[idx].Name = NameOperations.Text.Trim();
                editingClass.Operations[idx].ReturnType = DataTypeOperations.SelectedItem?.ToString() ?? "void";
                RefreshOperationsGrid();
            }
        }

        private void deleteOperations_Click(object sender, EventArgs e)
        {
            if (dataGridViewOperations.CurrentRow != null)
            {
                int idx = dataGridViewOperations.CurrentRow.Index;
                editingClass.Operations.RemoveAt(idx);
                RefreshOperationsGrid();
            }
        }

        private void NameClass_TextChanged(object sender, EventArgs e)
        {
            editingClass.Name = NameClass.Text.Trim();
        }

        private void TypeClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            editingClass.ClassType = TypeClass.SelectedItem?.ToString() ?? "class";
        }

        private void AbstractChoose_CheckedChanged(object sender, EventArgs e)
        {
            editingClass.IsAbstract = AbstractChoose.Checked;
        }

        private void OKButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;

            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void DeleteClassButton_Click(object sender, EventArgs e)
        {
            if (editingClass == null)
            {
                MessageBox.Show("Žádná třída k odstranění.");
                return;
            }

            var res = MessageBox.Show($"Opravdu chceš smazat '{editingClass.Name}'?","Potvrzení smazání",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Warning);
            if (res != DialogResult.Yes) return;

            DeleteRequested?.Invoke(editingClass);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void TypeAttributes_SelectedIndexChanged(object sender, EventArgs e) { }
        private void DataTypeAttributes_SelectedIndexChanged(object sender, EventArgs e) { }
        private void NameAttributes_TextChanged(object sender, EventArgs e) { }
        private void TypeOperations_SelectedIndexChanged(object sender, EventArgs e) { }
        private void DataTypeOperations_SelectedIndexChanged(object sender, EventArgs e) { }
        private void NameOperations_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
    }
}
