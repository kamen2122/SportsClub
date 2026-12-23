using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SportClub
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            SportClubTheme.Apply(this);
        }
        // Метод за показване на данните в DataGridView
        private void DisplayData()
        {
            dataGridView1.DataSource = Db.GetTable("SELECT * FROM SportsClubs");
            DataGridViewColumn? clubIdColumn = dataGridView1.Columns["ClubID"];
            if (clubIdColumn != null)
            {
                clubIdColumn.Visible = false;
            }
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
           

        }
        private void Form2_Load(object sender, EventArgs e)
        {
            this.Text = "Управление на спортни клубове";
            btnAdd.Text = "Добавяне";
            button2.Text = "Редактиране";
            button3.Text = "Изтриване";
            button4.Text = "Назад";

            label1.Text = "Име на клуба";
            label2.Text = "Спорт";
            label3.Text = "Град";
            label4.Text = "Година на основаване";

            comboBox1.Items.AddRange(new string[] { "Футбол", "Баскетбол", "Волейбол", "Тенис", "Плуване", "Лека атлетика" });
            comboBox1.SelectedItem = comboBox1.Items[0];
            numericUpDown1.Minimum = 1800;
            numericUpDown1.Maximum = DateTime.Now.Year;
            numericUpDown1.Select(0, numericUpDown1.Value.ToString().Length);
        
            DisplayData();
            

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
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

        // Метод за добавяне на нов спортен клуб
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckForEmptyFields())
            {
                return;
            }
            try
            { // Dictionary за съхраняване на стойностите за добавяне
                Dictionary<string, object> values = new Dictionary<string, object>
            {
                { "ClubName", textBox1.Text.Trim() },
                { "SportType", comboBox1.Text.Trim() },
                { "City", textBox3.Text.Trim() },
                { "FoundedYear", (int)numericUpDown1.Value }
            };
                Db.AddRow("SportsClubs", values);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при добавяне на клуба: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DisplayData();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DataGridViewRow? currentRow = dataGridView1.CurrentRow;
            if (currentRow == null)
            {
                return;
            }

            DataGridViewCell? clubIdCell = currentRow.Cells["ClubID"];
            if (clubIdCell == null || clubIdCell.Value == null ||
                !int.TryParse(clubIdCell.Value.ToString(), out int clubId))
            {
                return;
            }

            Db.DeleteRow("SportsClubs", "ClubID", clubId);
            textBox1.Clear();
            textBox3.Clear();
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            DisplayData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["ClubName"].Value?.ToString() ?? string.Empty;
                comboBox1.SelectedItem = row.Cells["SportType"].Value?.ToString() ?? string.Empty;
                textBox3.Text = row.Cells["City"].Value?.ToString() ?? string.Empty;
                numericUpDown1.Value = Convert.ToDecimal(row.Cells["FoundedYear"].Value ?? 1800);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Изберете клуб за редактиране.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Попълнете име на клуб и вид спорт.");
                return;
            }
            try
            {
                int id = 0;
                if (dataGridView1.CurrentRow != null)
                {
                    
                    var cellValue = dataGridView1.CurrentRow.Cells["ClubID"].Value;

                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                         id = (int)cellValue;
                        // Използвай id
                    }
                    else
                    {
                        MessageBox.Show("ClubID не съдържа валидна стойност!");
                    }
                }

                Db.UpdateRow("SportsClubs", new Dictionary<string, object>
            {
            { "ClubName", textBox1.Text.Trim() },
            { "SportType", comboBox1.Text.Trim() },
            { "City", textBox3.Text.Trim() },
            { "FoundedYear", (int)numericUpDown1.Value }
            }, "ClubID", id);
                textBox1.Clear();
                textBox3.Clear();
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при редакцията: " + ex.Message);
            }
        }
    }
}
