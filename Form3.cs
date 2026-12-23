using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SportClub
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            SportClubTheme.Apply(this);
        }
        private void DisplayData()
        {
            dataGridView1.DataSource = Db.GetTable(
                @"SELECT a.AthleteID , a.ClubID, c.ClubName AS [Спортен клуб],
                 a.FirstName AS [Първо име], a.LastName AS [Фамилия], a.BirthDate AS [Дата на раждане], a.Category AS [Категория]
                  FROM Athletes a
                  JOIN SportsClubs c ON a.ClubID = c.ClubID");

            foreach (string name in new[] { "AthleteID", "ClubID" })
            {
                DataGridViewColumn? column = dataGridView1.Columns[name];
                if (column != null)
                {
                    column.Visible = false;
                }
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
        }
        private Boolean CheckForEmptyFields()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Моля, попълнете всички полета.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            label1.Text = "Спортен клуб";
            label2.Text = "Първо име";
            label3.Text = "Фамилия";
            label4.Text = "Дата на раждане";
            label5.Text = "Категория";
            cmbClub.DataSource = Db.GetTable("SELECT ClubID, ClubName FROM SportsClubs");
            cmbClub.DisplayMember = "ClubName";   // какво се вижда
            cmbClub.ValueMember = "ClubID";       // каква стойност се пази
            comboBox2.Items.AddRange(new string[] { "Начинаещ", "Напреднал", "Професионалист" });
            button1.Text = "Добавяне";
            button2.Text = "Редактиране";
            button3.Text = "Изтриване";
            button4.Text = "Назад";
            DisplayData();

        }
        // Метод за селектиране на ред от DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (e.RowIndex >= 0)
                {

                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    
                    cmbClub.SelectedValue = row.Cells["ClubID"].Value;
                    textBox1.Text = row.Cells["Първо име"].Value?.ToString()?? string.Empty;
                    textBox3.Text = row.Cells["Фамилия"].Value?.ToString()?? string.Empty;
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Дата на раждане"].Value);
                    comboBox2.SelectedItem = row.Cells["Категория"].Value?.ToString() ?? string.Empty;
                }
            }
        }
        // Метод за попълване на полетата
        private void button1_Click(object sender, EventArgs e)
        {
            if (!CheckForEmptyFields())
            {
                return;
            }
            try
            {
                Dictionary<string, object> values = new Dictionary<string, object>
            {
                {"ClubID", cmbClub.SelectedValue },
                {"FirstName", textBox1.Text },
                {"LastName", textBox3.Text },
                {"BirthDate", dateTimePicker1.Value },
                {"Category", comboBox2.SelectedItem.ToString() }
            };
                Db.AddRow("Athletes", values);
                textBox1.Clear();
                textBox3.Clear();
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при добавяне на нов член: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        // Метод за редактиране на съществуващ състезател
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Изберете състезател за редактиране.");
                return;
            }
            try
            {
                int athleteId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AthleteID"].Value);
                Dictionary<string, object> values = new Dictionary<string, object>
            {
                {"ClubID", cmbClub.SelectedValue },
                {"FirstName", textBox1.Text },
                {"LastName", textBox3.Text },
                {"BirthDate", dateTimePicker1.Value },
                {"Category", comboBox2.SelectedItem.ToString() }
            };
                Db.UpdateRow("Athletes", values, "AthleteID", athleteId);
                textBox1.Clear();
                textBox3.Clear();
                DisplayData();
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при редактиране на състезателя: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        // Метод за изтриване на състезател
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Изберете състезател за изтриване.");
                return;
            }
            try
            {
                int athleteId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AthleteID"].Value);
                Db.DeleteRow("Athletes", "AthleteID", athleteId);
                textBox1.Clear();
                textBox3.Clear();
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изтриване на състезателя: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
    }
}
