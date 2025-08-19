using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUITravel
{
    public partial class Form1 : Form
    {
        private DatabaseHelper dbHelper;

        public Form1()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadAllData(); 
        }

      
        private void LoadAllData()
        {
            LoadClients();
            LoadTours();
            LoadBookings();
            LoadActiveClients();    
            LoadAvailableTours();
            InitializeComboBoxes();
        }


        private void InitializeComboBoxes()
        {
            comboBoxClients.DataSource = dbHelper.ExecuteQuery("SELECT client_id, CONCAT(first_name, ' ', last_name) AS client_name FROM clients");
            comboBoxClients.DisplayMember = "client_name";
            comboBoxClients.ValueMember = "client_id";

            comboBoxTours.DataSource = dbHelper.ExecuteQuery(
        "SELECT tour_id, CONCAT(name, ' (', start_date, ' - ', end_date, ')') AS tour_info " +
        "FROM tours WHERE available_seats > 0");
            comboBoxTours.DisplayMember = "tour_info";
            comboBoxTours.ValueMember = "tour_id";
        }



        private void LoadClients()
        {
            string query = @"SELECT client_id, first_name, last_name, email, phone, 
                    DATE_FORMAT(registration_date, '%Y-%m-%d') AS reg_date 
                    FROM clients";
            DataTable dt = dbHelper.ExecuteQuery(query);
            dataGridViewClients.DataSource = dt;

       
            dataGridViewClients.Columns["reg_date"].HeaderText = "Registration Date";
        }




        private void btnAddClient_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required!");
                return;
            }

            try
            {
                // Parameterized query to prevent SQL injection
                string query = @"INSERT INTO clients (first_name, last_name, email, phone) 
                               VALUES (@firstName, @lastName, @email, @phone)";

            
                var parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    { "@firstName", txtFirstName.Text.Trim() },
                    { "@lastName", txtLastName.Text.Trim() },
                    { "@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim() },
                    { "@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim() }
                };

            
                int result = dbHelper.ExecuteParameterizedQuery(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Client added successfully!");
                    // Clear fields and refresh data
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtEmail.Clear();
                    txtPhone.Clear();
                    LoadAllData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding client: {ex.Message}");
            }
        }

        private void LoadTours()
        {
            dataGridViewTours.DataSource = null;

            string query = @"SELECT t.tour_id, d.country, d.city, t.name, 
                   t.start_date, t.end_date, 
                   CONCAT(FORMAT(t.price, 2), ' RON') AS price_display,
                   t.available_seats 
                   FROM tours t 
                   JOIN destinations d ON t.destination_id = d.destination_id
                   ORDER BY t.start_date";

            DataTable dt = dbHelper.ExecuteQuery(query);
            dataGridViewTours.DataSource = dt;

          
            dataGridViewTours.Columns["price_display"].HeaderText = "Price";
            dataGridViewTours.AutoResizeColumns();
        }

        private void LoadBookings()
        {
        
            dataGridViewBookings.DataSource = null;

            string query = @"SELECT b.booking_id, c.first_name, c.last_name, t.name as tour_name, 
                   b.booking_date, b.status, 
                   CONCAT(FORMAT(b.payment_amount, 2), ' RON') AS payment_display
                   FROM bookings b 
                   JOIN clients c ON b.client_id = c.client_id 
                   JOIN tours t ON b.tour_id = t.tour_id
                   ORDER BY b.booking_date DESC";

            DataTable dt = dbHelper.ExecuteQuery(query);
            dataGridViewBookings.DataSource = dt;

        
            dataGridViewBookings.Columns["payment_display"].HeaderText = "Amount";
            dataGridViewBookings.AutoResizeColumns();
        }

        private void btnBookTour_Click(object sender, EventArgs e)
        {
            if (comboBoxClients.SelectedItem == null || comboBoxTours.SelectedItem == null)
            {
                MessageBox.Show("Please select both a client and a tour");
                return;
            }

            try
            {
                
                int clientId = (int)((DataRowView)comboBoxClients.SelectedItem)["client_id"];
                int tourId = (int)((DataRowView)comboBoxTours.SelectedItem)["tour_id"];

            
                decimal price = Convert.ToDecimal(dbHelper.ExecuteScalar(
                    $"SELECT price FROM tours WHERE tour_id = {tourId}"));

                string bookingQuery = @"INSERT INTO bookings (client_id, tour_id, status, payment_amount) 
                              VALUES (@clientId, @tourId, 'Confirmed', @price)";

                var bookingParams = new Dictionary<string, object>
        {
            { "@clientId", clientId },
            { "@tourId", tourId },
            { "@price", price }
        };

                int bookingResult = dbHelper.ExecuteParameterizedQuery(bookingQuery, bookingParams);

                if (bookingResult > 0)
                {
                   
                    string updateQuery = "UPDATE tours SET available_seats = available_seats - 1 WHERE tour_id = @tourId";
                    var updateParams = new System.Collections.Generic.Dictionary<string, object> { { "@tourId", tourId } };
                    dbHelper.ExecuteParameterizedQuery(updateQuery, updateParams);

                    MessageBox.Show("Tour booked successfully!");
                    LoadAllData();
                    RefreshAfterBooking();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking tour: {ex.Message}");
            }
        }

        private void AddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required!");
                return;
            }

            try
            {
                string query = @"INSERT INTO clients (first_name, last_name, email, phone) 
                       VALUES (@firstName, @lastName, @email, @phone)";

                var parameters = new Dictionary<string, object>
        {
            { "@firstName", txtFirstName.Text.Trim() },
            { "@lastName", txtLastName.Text.Trim() },
            { "@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim() },
            { "@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim() }
        };

                int result = dbHelper.ExecuteParameterizedQuery(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Client added successfully!");

                   
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtEmail.Clear();
                    txtPhone.Clear();

                    // Refresh ALL data views
                    LoadClients(); // Refresh clients grid
                    InitializeComboBoxes(); // Refresh client dropdown in bookings tab

                    // Force immediate UI update
                    dataGridViewClients.Refresh();
                    Application.DoEvents(); // Process all pending UI messages
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding client: {ex.Message}");
            }
        }

        private void dataGridViewClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBookTour_Click_1(object sender, EventArgs e)
        {
            if (comboBoxClients.SelectedItem == null || comboBoxTours.SelectedItem == null)
            {
                MessageBox.Show("Please select both a client and a tour");
                return;
            }

            try
            {
                
                int clientId = (int)((DataRowView)comboBoxClients.SelectedItem)["client_id"];
                int tourId = (int)((DataRowView)comboBoxTours.SelectedItem)["tour_id"];

               
                decimal price = Convert.ToDecimal(dbHelper.ExecuteScalar(
                    $"SELECT price FROM tours WHERE tour_id = {tourId}"));

           
                string bookingQuery = @"INSERT INTO bookings (client_id, tour_id, status, payment_amount) 
                              VALUES (@clientId, @tourId, 'Confirmed', @price)";

                var bookingParams = new Dictionary<string, object>
        {
            { "@clientId", clientId },
            { "@tourId", tourId },
            { "@price", price }
        };

                int bookingResult = dbHelper.ExecuteParameterizedQuery(bookingQuery, bookingParams);

                if (bookingResult > 0)
                {
                
                    string updateQuery = "UPDATE tours SET available_seats = available_seats - 1 WHERE tour_id = @tourId";
                    var updateParams = new Dictionary<string, object> { { "@tourId", tourId } };
                    dbHelper.ExecuteParameterizedQuery(updateQuery, updateParams);

                    // Refresh all data views
                    RefreshAfterBooking();

                    MessageBox.Show("Tour booked successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking tour: {ex.Message}");
            }

        }

        private void RefreshAfterBooking()
        {
            // Refresh bookings grid
            LoadBookings();

            // Refresh tours grid (to show updated available seats)
            LoadTours();

            // Refresh client dropdown (in case new clients were added)
            InitializeComboBoxes();

            // Force UI updates
            dataGridViewBookings.Refresh();
            dataGridViewTours.Refresh();
            Application.DoEvents();
        }

        private void btnShowActiveClients_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear existing data
                dataGridViewActiveClients.DataSource = null;

                // Load data from view
                DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM vw_active_clients");

                // Bind to DataGridView
                dataGridViewActiveClients.DataSource = dt;

                // Optional formatting
                dataGridViewActiveClients.AutoResizeColumns();
                dataGridViewActiveClients.Refresh();

                MessageBox.Show($"Loaded {dt.Rows.Count} active clients");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading active clients: {ex.Message}");
            }
        }

        private void btnShowAvailableTours_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear existing data
                dataGridViewAvailableTours.DataSource = null;

                // Load data from view
                DataTable dt = dbHelper.ExecuteQuery("SELECT * FROM vw_available_tours");

                // Bind to DataGridView
                dataGridViewAvailableTours.DataSource = dt;

                // Optional formatting
                dataGridViewAvailableTours.AutoResizeColumns();
                dataGridViewAvailableTours.Refresh();

                MessageBox.Show($"Loaded {dt.Rows.Count} available tours");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading available tours: {ex.Message}");
            }
        }
        private void LoadActiveClients()
        {
            dataGridViewActiveClients.DataSource =
                dbHelper.ExecuteQuery("SELECT * FROM vw_active_clients");
        }

        private void LoadAvailableTours()
        {
            dataGridViewAvailableTours.DataSource =
                dbHelper.ExecuteQuery("SELECT * FROM vw_available_tours");
        }

                private void dataGridViewActiveClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnShowActiveClients.PerformClick();
            btnShowAvailableTours.PerformClick();
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            if (comboBoxTours.SelectedItem == null)
            {
                MessageBox.Show("Please select a tour first");
                return;
            }

            try
            {
                int tourId = (int)((DataRowView)comboBoxTours.SelectedItem)["tour_id"];
                var availability = dbHelper.CheckTourAvailability(tourId);

         
                string message = $"Tour: {availability["TourName"]}\n" +
                                $"Dates: {((DateTime)availability["StartDate"]).ToShortDateString()} to " +
                                $"{((DateTime)availability["EndDate"]).ToShortDateString()}\n" +
                                $"Available Seats: {availability["AvailableSeats"]}\n\n";

                if ((bool)availability["IsAvailable"])
                {
                    MessageBox.Show(message + "✅ This tour is available for booking!",
                                  "Tour Availability",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(message + "❌ This tour is not available (either no seats or date passed)",
                                  "Tour Availability",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking availability: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
    }
    
}
