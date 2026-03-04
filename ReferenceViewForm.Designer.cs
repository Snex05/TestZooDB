namespace Test3
{
    partial class ReferenceViewForm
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
            tabControl1 = new TabControl();
            tabEnclosure = new TabPage();
            dgvEnclosure = new DataGridView();
            tabAnimalType = new TabPage();
            dgvAnimalType = new DataGridView();
            tabSpeciesInfo = new TabPage();
            dgvSpeciesInfo = new DataGridView();
            label1 = new Label();
            btnRefresh = new Button();
            btnClose = new Button();
            tabControl1.SuspendLayout();
            tabEnclosure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEnclosure).BeginInit();
            tabAnimalType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAnimalType).BeginInit();
            tabSpeciesInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSpeciesInfo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabEnclosure);
            tabControl1.Controls.Add(tabAnimalType);
            tabControl1.Controls.Add(tabSpeciesInfo);
            tabControl1.Location = new Point(12, 60);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(976, 478);
            tabControl1.TabIndex = 0;
            // 
            // tabEnclosure
            // 
            tabEnclosure.Controls.Add(dgvEnclosure);
            tabEnclosure.Location = new Point(4, 29);
            tabEnclosure.Name = "tabEnclosure";
            tabEnclosure.Padding = new Padding(3);
            tabEnclosure.Size = new Size(968, 445);
            tabEnclosure.TabIndex = 0;
            tabEnclosure.Text = "Enclosure";
            tabEnclosure.UseVisualStyleBackColor = true;
            // 
            // dgvEnclosure
            // 
            dgvEnclosure.AllowUserToAddRows = false;
            dgvEnclosure.AllowUserToDeleteRows = false;
            dgvEnclosure.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnclosure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnclosure.Dock = DockStyle.Fill;
            dgvEnclosure.Location = new Point(3, 3);
            dgvEnclosure.Name = "dgvEnclosure";
            dgvEnclosure.ReadOnly = true;
            dgvEnclosure.RowHeadersWidth = 51;
            dgvEnclosure.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnclosure.Size = new Size(962, 439);
            dgvEnclosure.TabIndex = 0;
            // 
            // tabAnimalType
            // 
            tabAnimalType.Controls.Add(dgvAnimalType);
            tabAnimalType.Location = new Point(4, 29);
            tabAnimalType.Name = "tabAnimalType";
            tabAnimalType.Padding = new Padding(3);
            tabAnimalType.Size = new Size(968, 445);
            tabAnimalType.TabIndex = 1;
            tabAnimalType.Text = "Animal Type";
            tabAnimalType.UseVisualStyleBackColor = true;
            // 
            // dgvAnimalType
            // 
            dgvAnimalType.AllowUserToAddRows = false;
            dgvAnimalType.AllowUserToDeleteRows = false;
            dgvAnimalType.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnimalType.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnimalType.Dock = DockStyle.Fill;
            dgvAnimalType.Location = new Point(3, 3);
            dgvAnimalType.Name = "dgvAnimalType";
            dgvAnimalType.ReadOnly = true;
            dgvAnimalType.RowHeadersWidth = 51;
            dgvAnimalType.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnimalType.Size = new Size(962, 439);
            dgvAnimalType.TabIndex = 0;
            // 
            // tabSpeciesInfo
            // 
            tabSpeciesInfo.Controls.Add(dgvSpeciesInfo);
            tabSpeciesInfo.Location = new Point(4, 29);
            tabSpeciesInfo.Name = "tabSpeciesInfo";
            tabSpeciesInfo.Size = new Size(968, 445);
            tabSpeciesInfo.TabIndex = 2;
            tabSpeciesInfo.Text = "Species Info";
            tabSpeciesInfo.UseVisualStyleBackColor = true;
            // 
            // dgvSpeciesInfo
            // 
            dgvSpeciesInfo.AllowUserToAddRows = false;
            dgvSpeciesInfo.AllowUserToDeleteRows = false;
            dgvSpeciesInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSpeciesInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSpeciesInfo.Dock = DockStyle.Fill;
            dgvSpeciesInfo.Location = new Point(0, 0);
            dgvSpeciesInfo.Name = "dgvSpeciesInfo";
            dgvSpeciesInfo.ReadOnly = true;
            dgvSpeciesInfo.RowHeadersWidth = 51;
            dgvSpeciesInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSpeciesInfo.Size = new Size(968, 445);
            dgvSpeciesInfo.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(342, 15);
            label1.Name = "label1";
            label1.Size = new Size(305, 37);
            label1.TabIndex = 1;
            label1.Text = "Reference Data (Read-Only)";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(794, 555);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 35);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(894, 555);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 35);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ReferenceViewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 602);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(label1);
            Controls.Add(tabControl1);
            Name = "ReferenceViewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reference View Form";
            Load += ReferenceViewForm_Load;
            tabControl1.ResumeLayout(false);
            tabEnclosure.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEnclosure).EndInit();
            tabAnimalType.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAnimalType).EndInit();
            tabSpeciesInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSpeciesInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabEnclosure;
        private DataGridView dgvEnclosure;
        private TabPage tabAnimalType;
        private DataGridView dgvAnimalType;
        private TabPage tabSpeciesInfo;
        private DataGridView dgvSpeciesInfo;
        private Label label1;
        private Button btnRefresh;
        private Button btnClose;
    }
}
