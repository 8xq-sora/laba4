using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WinFormsApp
{
    public partial class addForm : Form
    {
        public string JerboaName { get; private set; }
        public int SelectedColorId { get; private set; }
        private List<Core.JerboaColor> _colors;
        public addForm(List<Core.JerboaColor> colors)
        {
            InitializeComponent();
            _colors = colors;
            LoadColors();
        }
        private void LoadColors()
        {
            comboBoxColors.DataSource = _colors;
            comboBoxColors.DisplayMember = "Name";
            comboBoxColors.ValueMember = "Id";

            if (comboBoxColors.Items.Count > 0)
                comboBoxColors.SelectedIndex = 0;
        }



        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || comboBoxColors.SelectedValue == null)
            {
                MessageBox.Show("Введите имя и выберите цвет тушканчика", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                JerboaName = textBoxName.Text.Trim();

                if (comboBoxColors.SelectedValue is int colorId)
                {
                    SelectedColorId = colorId;
                }
                else
                {
                    MessageBox.Show("Ошибка при выборе цвета", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        
    }
}
