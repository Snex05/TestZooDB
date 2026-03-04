namespace Test3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAnimalId = new TextBox();
            txtName = new TextBox();
            cmbGender = new ComboBox();
            cmbEnclosure = new ComboBox();
            cmbAnimalType = new ComboBox();
            cmbSpecies = new ComboBox();
            txtSearch = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            dgvAnimals = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            btnViewReference = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAnimals).BeginInit();
            SuspendLayout();
            // 
            // txtAnimalId
            // 
            txtAnimalId.BackColor = SystemColors.Control;
            txtAnimalId.Location = new Point(121, 95);
            txtAnimalId.Name = "txtAnimalId";
            txtAnimalId.ReadOnly = true;
            txtAnimalId.Size = new Size(208, 27);
            txtAnimalId.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(121, 152);
            txtName.Name = "txtName";
            txtName.Size = new Size(208, 27);
            txtName.TabIndex = 1;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(121, 211);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(208, 28);
            cmbGender.TabIndex = 2;
            // 
            // cmbEnclosure
            // 
            cmbEnclosure.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEnclosure.FormattingEnabled = true;
            cmbEnclosure.Location = new Point(121, 270);
            cmbEnclosure.Name = "cmbEnclosure";
            cmbEnclosure.Size = new Size(208, 28);
            cmbEnclosure.TabIndex = 3;
            // 
            // cmbAnimalType
            // 
            cmbAnimalType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnimalType.FormattingEnabled = true;
            cmbAnimalType.Location = new Point(121, 330);
            cmbAnimalType.Name = "cmbAnimalType";
            cmbAnimalType.Size = new Size(208, 28);
            cmbAnimalType.TabIndex = 4;
            // 
            // cmbSpecies
            // 
            cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecies.FormattingEnabled = true;
            cmbSpecies.Location = new Point(121, 393);
            cmbSpecies.Name = "cmbSpecies";
            cmbSpecies.Size = new Size(208, 28);
            cmbSpecies.TabIndex = 5;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(540, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name...";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(121, 456);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.ShowCheckBox = true;
            dateTimePicker1.Size = new Size(208, 27);
            dateTimePicker1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 98);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 8;
            label1.Text = "AnimalID :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 152);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 9;
            label2.Text = "Name* :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 218);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 10;
            label3.Text = "Gender :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 277);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 11;
            label4.Text = "Enclosure :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 337);
            label5.Name = "label5";
            label5.Size = new Size(98, 20);
            label5.TabIndex = 12;
            label5.Text = "Animal Type :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 393);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 13;
            label6.Text = "Species :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 456);
            label7.Name = "label7";
            label7.Size = new Size(83, 20);
            label7.TabIndex = 14;
            label7.Text = "Birth Date :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15F);
            label8.Location = new Point(131, 23);
            label8.Name = "label8";
            label8.Size = new Size(92, 35);
            label8.TabIndex = 15;
            label8.Text = "Animal";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(466, 41);
            label9.Name = "label9";
            label9.Size = new Size(60, 20);
            label9.TabIndex = 16;
            label9.Text = "Search :";
            // 
            // dgvAnimals
            // 
            dgvAnimals.AllowUserToAddRows = false;
            dgvAnimals.AllowUserToDeleteRows = false;
            dgvAnimals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnimals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnimals.Location = new Point(374, 95);
            dgvAnimals.Name = "dgvAnimals";
            dgvAnimals.ReadOnly = true;
            dgvAnimals.RowHeadersWidth = 51;
            dgvAnimals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnimals.Size = new Size(740, 480);
            dgvAnimals.TabIndex = 17;
            dgvAnimals.CellClick += dgvAnimals_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 527);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 32);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(101, 525);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 34);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(182, 527);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 32);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(272, 527);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 32);
            btnClear.TabIndex = 21;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(805, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 35);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnViewReference
            // 
            btnViewReference.Location = new Point(920, 36);
            btnViewReference.Name = "btnViewReference";
            btnViewReference.Size = new Size(130, 35);
            btnViewReference.TabIndex = 23;
            btnViewReference.Text = "View Reference";
            btnViewReference.UseVisualStyleBackColor = true;
            btnViewReference.Click += btnViewReference_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 615);
            Controls.Add(btnViewReference);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvAnimals);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtSearch);
            Controls.Add(cmbSpecies);
            Controls.Add(cmbAnimalType);
            Controls.Add(cmbEnclosure);
            Controls.Add(cmbGender);
            Controls.Add(txtName);
            Controls.Add(txtAnimalId);
            Name = "Form1";
            Text = "Animal Form - CRUD";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAnimals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAnimalId;
        private TextBox txtName;
        private ComboBox cmbGender;
        private ComboBox cmbEnclosure;
        private ComboBox cmbAnimalType;
        private ComboBox cmbSpecies;
        private TextBox txtSearch;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private DataGridView dgvAnimals;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnViewReference;
    }
}
