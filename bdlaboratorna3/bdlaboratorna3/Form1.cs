using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace bdlaboratorna3
{
    public partial class Form1 : Form
    {
        private string connStr = "server=127.0.0.1;port=3306;uid=phoneadmin;pwd=admin123;database=Laboratorna1_V2_phone_payments;";
        public Form1()
        {
            InitializeComponent();
            LoadAbonents();
            LoadPayments();
            LoadTariffs();
        }

        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void оновитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadAbonents();
            LoadPayments();
            LoadTariffs();
        }

        private void LoadAbonents()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = "SELECT * FROM abonents";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvAbonents.DataSource = dt;
                FrmtAbonents();
            }
        }

        private void LoadPayments()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = "SELECT * FROM payments";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvPayments.DataSource = dt;
                FrmtPayments();
            }
        }

        private void LoadTariffs()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = "SELECT * FROM tariffs";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvTariffs.DataSource = dt;
                abTariff.DisplayMember = "category_name";
                abTariff.ValueMember = "tariff_id";
                abTariff.DataSource = dt.Copy();
                FrmtTariffs();
            }
        }

        private void FrmtAbonents()
        {
            if (dgvAbonents.Columns.Count > 0)
            {
                dgvAbonents.Columns["abonent_id"].HeaderText = "ID абонента";
                dgvAbonents.Columns["full_name"].HeaderText = "П.І.Б.";
                dgvAbonents.Columns["phone_number"].HeaderText = "Номер телефону";
                dgvAbonents.Columns["city_debt_minutes"].HeaderText = "Міські хвилини (борг)";
                dgvAbonents.Columns["intercity_debt_minutes"].HeaderText = "Міжміські хвилини (борг)";
                dgvAbonents.Columns["international_debt_minutes"].HeaderText = "Міжнародні хвилини (борг)";
                dgvAbonents.Columns["tariff_id"].HeaderText = "ID тарифу";
            }
        }

        private void FrmtPayments()
        {
            if (dgvPayments.Columns.Count > 0)
            {
                dgvPayments.Columns["payment_id"].HeaderText = "ID платежу";
                dgvPayments.Columns["phone_number"].HeaderText = "Номер телефону";
                dgvPayments.Columns["payment_date"].HeaderText = "Дата платежу";
                dgvPayments.Columns["city_payment"].HeaderText = "Оплачено за міські хв.";
                dgvPayments.Columns["intercity_payment"].HeaderText = "Оплачено за міжміські хв.";
                dgvPayments.Columns["international_payment"].HeaderText = "Оплачено за міжнародні хв.";
                dgvPayments.Columns["bank_account"].HeaderText = "Банк. рахунок";
                dgvPayments.Columns["abonents_abonent_id"].HeaderText = "ID абонента";
            }
        }

        private void FrmtTariffs()
        {
            if (dgvTariffs.Columns.Count > 0)
            {
                dgvTariffs.Columns["tariff_id"].HeaderText = "ID тарифу";
                dgvTariffs.Columns["category_name"].HeaderText = "Назва тарифу";
                dgvTariffs.Columns["payment_amount"].HeaderText = "Розмір сплати";
            }
        }

        private void dgvAbonents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAbonents.SelectedRows.Count > 0)
            {
                abName.Text = dgvAbonents.SelectedRows[0].Cells["full_name"].Value.ToString();
                abPhone.Text = dgvAbonents.SelectedRows[0].Cells["phone_number"].Value.ToString();
                abCtM.Text = dgvAbonents.SelectedRows[0].Cells["city_debt_minutes"].Value.ToString();
                abICM.Text = dgvAbonents.SelectedRows[0].Cells["intercity_debt_minutes"].Value.ToString();
                abIntM.Text = dgvAbonents.SelectedRows[0].Cells["international_debt_minutes"].Value.ToString();
                abTariff.SelectedValue = Convert.ToInt32(dgvAbonents.SelectedRows[0].Cells["tariff_id"].Value);
            }
        }

        private void btnAddAbonent_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = @"INSERT INTO abonents 
                               (full_name, phone_number, city_debt_minutes, intercity_debt_minutes, international_debt_minutes, tariff_id)
                               VALUES (@name, @phone, @city, @intercity, @intl, @tariff)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", abName.Text);
                cmd.Parameters.AddWithValue("@phone", abPhone.Text);
                cmd.Parameters.AddWithValue("@city", int.Parse(abCtM.Text));
                cmd.Parameters.AddWithValue("@intercity", int.Parse(abICM.Text));
                cmd.Parameters.AddWithValue("@intl", int.Parse(abIntM.Text));
                cmd.Parameters.AddWithValue("@tariff", abTariff.SelectedValue);
                conn.Open();
                cmd.ExecuteNonQuery();
                LoadAbonents();
                MessageBox.Show("Абонента додано");
            }
        }

        private void btnUpdAbonent_Click(object sender, EventArgs e)
        {
            if (dgvAbonents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvAbonents.SelectedRows[0].Cells["abonent_id"].Value);
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    string sql = @"UPDATE abonents SET 
                                   full_name=@name, phone_number=@phone, city_debt_minutes=@city,
                                   intercity_debt_minutes=@intercity, international_debt_minutes=@intl,
                                   tariff_id=@tariff WHERE abonent_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", abName.Text);
                    cmd.Parameters.AddWithValue("@phone", abPhone.Text);
                    cmd.Parameters.AddWithValue("@city", int.Parse(abCtM.Text));
                    cmd.Parameters.AddWithValue("@intercity", int.Parse(abICM.Text));
                    cmd.Parameters.AddWithValue("@intl", int.Parse(abIntM.Text));
                    cmd.Parameters.AddWithValue("@tariff", abTariff.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LoadAbonents();
                    MessageBox.Show("Абонента оновлено");
                }
            }
        }

        private void btnDelAbonent_Click(object sender, EventArgs e)
        {
            if (dgvAbonents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvAbonents.SelectedRows[0].Cells["abonent_id"].Value);
                if (MessageBox.Show("Видалити абонента?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        string sql = "DELETE FROM abonents WHERE abonent_id=@id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        LoadAbonents();
                    }
                }
            }
        }      
        
        private void dgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                ptPhone.Text = dgvPayments.SelectedRows[0].Cells["phone_number"].Value.ToString();
                ptDay.Value = Convert.ToDateTime(dgvPayments.SelectedRows[0].Cells["payment_date"].Value);
                ptCity.Text = dgvPayments.SelectedRows[0].Cells["city_payment"].Value.ToString();
                ptInterCity.Text = dgvPayments.SelectedRows[0].Cells["intercity_payment"].Value.ToString();
                ptInternational.Text = dgvPayments.SelectedRows[0].Cells["international_payment"].Value.ToString();
                ptBank.Text = dgvPayments.SelectedRows[0].Cells["bank_account"].Value.ToString();
            }
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            if (dgvAbonents.SelectedRows.Count > 0)
            {
                int abonentId = Convert.ToInt32(dgvAbonents.SelectedRows[0].Cells["abonent_id"].Value);
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    string sql = @"INSERT INTO payments
                           (phone_number, payment_date, city_payment, intercity_payment, international_payment, bank_account, abonents_abonent_id)
                           VALUES (@phone, @date, @city, @intercity, @intl, @bank, @abonentId)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@phone", ptPhone.Text);
                    cmd.Parameters.AddWithValue("@date", ptDay.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@city", int.Parse(ptCity.Text));
                    cmd.Parameters.AddWithValue("@intercity", int.Parse(ptInterCity.Text));
                    cmd.Parameters.AddWithValue("@intl", int.Parse(ptInternational.Text));
                    cmd.Parameters.AddWithValue("@bank", ptBank.Text);
                    cmd.Parameters.AddWithValue("@abonentId", abonentId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LoadPayments();
                    MessageBox.Show("Платіж додано");
                }
            }
        }

        private void btnUpdPayment_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPayments.SelectedRows[0].Cells["payment_id"].Value);
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    string sql = @"UPDATE payments SET 
                           phone_number=@phone, payment_date=@date,
                           city_payment=@city, intercity_payment=@intercity, international_payment=@intl,
                           bank_account=@bank
                           WHERE payment_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@phone", ptPhone.Text);
                    cmd.Parameters.AddWithValue("@date", ptDay.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@city", int.Parse(ptCity.Text));
                    cmd.Parameters.AddWithValue("@intercity", int.Parse(ptInterCity.Text));
                    cmd.Parameters.AddWithValue("@intl", int.Parse(ptInternational.Text));
                    cmd.Parameters.AddWithValue("@bank", ptBank.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LoadPayments();
                    MessageBox.Show("Платіж оновлено");
                }
            }
        }

        private void btnDelPayment_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPayments.SelectedRows[0].Cells["payment_id"].Value);
                if (MessageBox.Show("Видалити платіж?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        string sql = "DELETE FROM payments WHERE payment_id=@id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        LoadPayments();
                    }
                }
            }
        }

        private void btnAddTrf_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string sql = "INSERT INTO tariffs (category_name, payment_amount) VALUES (@name, @amount)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", trName.Text);
                cmd.Parameters.AddWithValue("@amount", decimal.Parse(trPaymAmount.Text));
                conn.Open();
                cmd.ExecuteNonQuery();
                LoadTariffs();
                MessageBox.Show("Тариф додано");
            }
        }

        private void btnUpdTrf_Click(object sender, EventArgs e)
        {
            if (dgvTariffs.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTariffs.SelectedRows[0].Cells["tariff_id"].Value);
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    string sql = "UPDATE tariffs SET category_name=@name, payment_amount=@amount WHERE tariff_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", trName.Text);
                    cmd.Parameters.AddWithValue("@amount", decimal.Parse(trPaymAmount.Text));
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LoadTariffs();
                    MessageBox.Show("Тариф оновлено");
                }
            }
        }

        private void btnDelTrf_Click(object sender, EventArgs e)
        {
            if (dgvTariffs.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTariffs.SelectedRows[0].Cells["tariff_id"].Value);
                if (MessageBox.Show("Видалити тариф?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        string sql = "DELETE FROM tariffs WHERE tariff_id=@id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        LoadTariffs();
                    }
                }
            }
        }
    }
}