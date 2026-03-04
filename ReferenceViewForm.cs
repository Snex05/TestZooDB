using System.Data;
using Microsoft.Data.SqlClient;

namespace Test3
{
    public partial class ReferenceViewForm : Form
    {
        SqlConnection conn;
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ZooDB;Integrated Security=True;TrustServerCertificate=True";
        public ReferenceViewForm()
        {
            InitializeComponent();
        }

        private void ReferenceViewForm_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(connectionString);
            LoadEnclosureData();
            LoadAnimalTypeData();
            LoadSpeciesInfoData();
        }

        private void LoadEnclosureData()
        {
            try
            {
                conn.Open();
                string query = "SELECT enclosure_id, name AS enclosure_name, location FROM Enclosure";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvEnclosure.DataSource = dt;

                dgvEnclosure.Columns["enclosure_id"].HeaderText = "Enclosure ID";
                dgvEnclosure.Columns["enclosure_name"].HeaderText = "Name";
                dgvEnclosure.Columns["location"].HeaderText = "Location";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Enclosure data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void LoadAnimalTypeData()
        {
            try
            {
                conn.Open();
                string query = "SELECT animal_type_id, type_name AS animal_type_name, description AS animal_type_description FROM AnimalType";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvAnimalType.DataSource = dt;

                dgvAnimalType.Columns["animal_type_id"].HeaderText = "Type ID";
                dgvAnimalType.Columns["animal_type_name"].HeaderText = "Type Name";
                dgvAnimalType.Columns["animal_type_description"].HeaderText = "Description";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Animal Type data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void LoadSpeciesInfoData()
        {
            try
            {
                conn.Open();
                string query = @"SELECT species_info_id, common_name, scientific_name, 
                               habitat, diet, conservation_status, description AS species_description 
                               FROM SpeciesInfo";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvSpeciesInfo.DataSource = dt;

                dgvSpeciesInfo.Columns["species_info_id"].HeaderText = "Species ID";
                dgvSpeciesInfo.Columns["common_name"].HeaderText = "Common Name";
                dgvSpeciesInfo.Columns["scientific_name"].HeaderText = "Scientific Name";
                dgvSpeciesInfo.Columns["habitat"].HeaderText = "Habitat";
                dgvSpeciesInfo.Columns["diet"].HeaderText = "Diet";
                dgvSpeciesInfo.Columns["conservation_status"].HeaderText = "Conservation Status";
                dgvSpeciesInfo.Columns["species_description"].HeaderText = "Description";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Species Info data: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEnclosureData();
            LoadAnimalTypeData();
            LoadSpeciesInfoData();
            MessageBox.Show("Data refreshed successfully!");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
