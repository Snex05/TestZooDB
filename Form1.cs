using System.Data;
using Microsoft.Data.SqlClient;

namespace Test3
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ZooDB;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGenderComboBox();
            LoadCombo(cmbEnclosure, "SELECT enclosure_id, name FROM Enclosure", "name", "enclosure_id");
            LoadCombo(cmbAnimalType, "SELECT animal_type_id, type_name FROM AnimalType", "type_name", "animal_type_id");
            LoadCombo(cmbSpecies, "SELECT species_info_id, common_name FROM SpeciesInfo", "common_name", "species_info_id");
            LoadAnimalData();
        }

        private void LoadGenderComboBox()
        {
            cmbGender.Items.Add("");
            cmbGender.Items.Add("ผู้");
            cmbGender.Items.Add("เมีย");
            cmbGender.SelectedIndex = 0;
        }

        private void LoadCombo(ComboBox cmb, string query, string displayColumn, string valueColumn)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                DataRow emptyRow = dt.NewRow();
                emptyRow[valueColumn] = DBNull.Value;
                emptyRow[displayColumn] = "";
                dt.Rows.InsertAt(emptyRow, 0);

                cmb.DataSource = dt;
                cmb.DisplayMember = displayColumn;
                cmb.ValueMember = valueColumn;
                cmb.SelectedIndex = 0;
            }
        }

        private void LoadAnimalData(string searchName = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT a.animal_id, a.name, a.gender, a.birth_date, a.enclosure_id, a.animal_type_id, a.species_info_id,
                               e.name AS enclosure_name, at.type_name AS animal_type_name, si.common_name
                               FROM Animal a
                               LEFT JOIN Enclosure e ON a.enclosure_id = e.enclosure_id
                               LEFT JOIN AnimalType at ON a.animal_type_id = at.animal_type_id
                               LEFT JOIN SpeciesInfo si ON a.species_info_id = si.species_info_id";

                if (!string.IsNullOrEmpty(searchName))
                {
                    query += " WHERE a.name LIKE @searchName";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(searchName))
                {
                    cmd.Parameters.AddWithValue("@searchName", "%" + searchName + "%");
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvAnimals.DataSource = dt;

                dgvAnimals.Columns["enclosure_id"].Visible = false;
                dgvAnimals.Columns["animal_type_id"].Visible = false;
                dgvAnimals.Columns["species_info_id"].Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสัตว์");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Animal (name, gender, birth_date, enclosure_id, animal_type_id, species_info_id) 
                               VALUES (@name, @gender, @birth_date, @enclosure_id, @animal_type_id, @species_info_id)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.Text);
                cmd.Parameters.AddWithValue("@birth_date", dateTimePicker1.Checked ? dateTimePicker1.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@enclosure_id", cmbEnclosure.SelectedValue);
                cmd.Parameters.AddWithValue("@animal_type_id", cmbAnimalType.SelectedValue);
                cmd.Parameters.AddWithValue("@species_info_id", cmbSpecies.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("เพิ่มข้อมูลสำเร็จ");
            LoadAnimalData();
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAnimalId.Text))
            {
                MessageBox.Show("กรุณาเลือกสัตว์ที่ต้องการแก้ไข");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสัตว์");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Animal SET name = @name, gender = @gender, birth_date = @birth_date, 
                               enclosure_id = @enclosure_id, animal_type_id = @animal_type_id, species_info_id = @species_info_id 
                               WHERE animal_id = @animal_id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@animal_id", txtAnimalId.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.Text);
                cmd.Parameters.AddWithValue("@birth_date", dateTimePicker1.Checked ? dateTimePicker1.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@enclosure_id", cmbEnclosure.SelectedValue);
                cmd.Parameters.AddWithValue("@animal_type_id", cmbAnimalType.SelectedValue);
                cmd.Parameters.AddWithValue("@species_info_id", cmbSpecies.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("แก้ไขข้อมูลสำเร็จ");
            LoadAnimalData();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAnimalId.Text))
            {
                MessageBox.Show("กรุณาเลือกสัตว์ที่ต้องการลบ");
                return;
            }

            DialogResult result = MessageBox.Show("ต้องการลบข้อมูลนี้หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Animal WHERE animal_id = @animal_id", conn);
                    cmd.Parameters.AddWithValue("@animal_id", txtAnimalId.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("ลบข้อมูลสำเร็จ");
                LoadAnimalData();
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAnimalData(txtSearch.Text);
        }

        private void dgvAnimals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAnimals.Rows[e.RowIndex];

                txtAnimalId.Text = row.Cells["animal_id"].Value.ToString();
                txtName.Text = row.Cells["name"].Value.ToString();
                cmbGender.Text = row.Cells["gender"].Value.ToString();

                if (row.Cells["birth_date"].Value != DBNull.Value)
                {
                    dateTimePicker1.Checked = true;
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["birth_date"].Value);
                }
                else
                {
                    dateTimePicker1.Checked = false;
                }

                cmbEnclosure.SelectedValue = row.Cells["enclosure_id"].Value;
                cmbAnimalType.SelectedValue = row.Cells["animal_type_id"].Value;
                cmbSpecies.SelectedValue = row.Cells["species_info_id"].Value;
            }
        }

        private void ClearForm()
        {
            txtAnimalId.Clear();
            txtName.Clear();
            cmbGender.SelectedIndex = 0;
            dateTimePicker1.Checked = false;
            cmbEnclosure.SelectedIndex = 0;
            cmbAnimalType.SelectedIndex = 0;
            cmbSpecies.SelectedIndex = 0;
        }

        private void btnViewReference_Click(object sender, EventArgs e)
        {
            ReferenceViewForm refForm = new ReferenceViewForm();
            refForm.ShowDialog();
        }
    }
}
