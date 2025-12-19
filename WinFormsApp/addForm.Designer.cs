using System.Windows.Forms;
namespace WinFormsApp
{
    public partial class addForm : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOk = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            comboBoxColors = new ComboBox();
            textBoxName = new TextBox();
            SuspendLayout();
            // 
            // btnOk
            // 
            btnOk.Location = new Point(71, 139);
            btnOk.Margin = new Padding(3, 4, 3, 4);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(86, 31);
            btnOk.TabIndex = 2;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(71, 177);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 31);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 35);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 4;
            label1.Text = "Имя:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 87);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 5;
            label2.Text = "Цвет:";
            // 
            // comboBoxColors
            // 
            comboBoxColors.FormattingEnabled = true;
            comboBoxColors.Location = new Point(71, 87);
            comboBoxColors.Name = "comboBoxColors";
            comboBoxColors.Size = new Size(140, 28);
            comboBoxColors.TabIndex = 6;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(71, 32);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(140, 27);
            textBoxName.TabIndex = 7;
            // 
            // addForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(237, 229);
            Controls.Add(textBoxName);
            Controls.Add(comboBoxColors);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Margin = new Padding(3, 4, 3, 4);
            Name = "addForm";
            Text = "addForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnOk;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private ComboBox comboBoxColors;
        private TextBox textBoxName;
    }
}