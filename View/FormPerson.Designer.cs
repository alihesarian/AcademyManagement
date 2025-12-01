namespace View
{
    partial class FormPerson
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
            dataGridPerson = new DataGridView();
            btnDelete = new Button();
            btnSave = new Button();
            comboSex = new ComboBox();
            txtMobile = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtId = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridPerson).BeginInit();
            SuspendLayout();
            // 
            // dataGridPerson
            // 
            dataGridPerson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridPerson.Location = new Point(12, 11);
            dataGridPerson.Name = "dataGridPerson";
            dataGridPerson.RightToLeft = RightToLeft.Yes;
            dataGridPerson.Size = new Size(547, 335);
            dataGridPerson.TabIndex = 10;
            dataGridPerson.CellClick += dataGridPerson_CellContentClick;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.ForeColor = Color.Red;
            btnDelete.Location = new Point(574, 192);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(113, 34);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(689, 192);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(113, 34);
            btnSave.TabIndex = 19;
            btnSave.Text = "ذخیره";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // comboSex
            // 
            comboSex.FormattingEnabled = true;
            comboSex.Items.AddRange(new object[] { "آقا", "خانم" });
            comboSex.Location = new Point(574, 141);
            comboSex.Name = "comboSex";
            comboSex.RightToLeft = RightToLeft.Yes;
            comboSex.Size = new Size(228, 23);
            comboSex.TabIndex = 18;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(574, 97);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(228, 23);
            txtMobile.TabIndex = 17;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(574, 51);
            txtLastName.Name = "txtLastName";
            txtLastName.RightToLeft = RightToLeft.Yes;
            txtLastName.Size = new Size(228, 23);
            txtLastName.TabIndex = 16;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(574, 8);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.RightToLeft = RightToLeft.Yes;
            txtFirstName.Size = new Size(228, 23);
            txtFirstName.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(834, 141);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 14;
            label4.Text = "جنسیت";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(838, 97);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 13;
            label3.Text = "موبایل";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(808, 54);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 12;
            label2.Text = "نام خانوادگی";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(856, 11);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 11;
            label1.Text = "نام\r\n";
            // 
            // txtId
            // 
            txtId.Location = new Point(574, 261);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.RightToLeft = RightToLeft.Yes;
            txtId.Size = new Size(228, 23);
            txtId.TabIndex = 21;
            txtId.Visible = false;
            // 
            // FormPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 358);
            Controls.Add(txtId);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(comboSex);
            Controls.Add(txtMobile);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridPerson);
            MaximizeBox = false;
            Name = "FormPerson";
            Text = "مدیریت کاربران";
            ((System.ComponentModel.ISupportInitialize)dataGridPerson).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridPerson;
        private Button btnDelete;
        private Button btnSave;
        private ComboBox comboSex;
        private TextBox txtMobile;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtId;
    }
}