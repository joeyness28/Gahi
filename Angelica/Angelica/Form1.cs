using ANGELICA.Model;
using ANGELICA.Repository;
using ANGELICA.Services;
using System.Windows.Forms;

namespace ANGELICA
{
    public partial class Form1 : Form
    {
        private BookingService _service;
        public Form1()
        {
            InitializeComponent();
            _service = new BookingService(new BookingRepository());
            LoadData();
        }
        private void LoadData()
        {
            dataGridView1.DataSource = _service.GetAll();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var booking = new Booking
            {
                BookingID = int.Parse(txtId.Text),
                BrideName = txtBrideName.Text,
                GroomName = txtGroomName.Text,
                WeddingDate = dtpDate.Value,
                Venue = txtVenue.Text,
                GuestCount = int.Parse(txtGuest.Text)
            };

            _service.Update(booking);
            LoadData();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var booking = new Booking
            {
                BrideName = txtBrideName.Text,
                GroomName = txtGroomName.Text,
                WeddingDate = dtpDate.Value,
                Venue = txtVenue.Text,
                GuestCount = int.Parse(txtGuest.Text)
            };

            _service.Add(booking);
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            _service.Delete(int.Parse(txtId.Text));
            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells["BookingID"].Value.ToString();
                txtBrideName.Text = row.Cells["BrideName"].Value.ToString();
                txtGroomName.Text = row.Cells["GroomName"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(row.Cells["WeddingDate"].Value);
                txtVenue.Text = row.Cells["Venue"].Value.ToString();
                txtGuest.Text = row.Cells["GuestCount"].Value.ToString();
            }
        }
    }
}