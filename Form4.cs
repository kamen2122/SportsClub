using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SportClub
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            SportClubTheme.Apply(this);
        }
        public void DisplayData(bool showCalculated)
        {
            dataGridView1.DataSource = Db.GetTable(
                @"SELECT r.ResultID,r.AthleteID, a.FirstName, a.LastName, r.CompetitionName,
                 r.CompetitionDate, r.ResultValue, r.Position, r.Points
          FROM CompetitionResults r
          JOIN Athletes a ON r.AthleteID = a.AthleteID
          ORDER BY r.ResultID");

            HideColumn("ResultID");
            HideColumn("AthleteID");
            dataGridView1.Columns["Position"].Visible = showCalculated;
            dataGridView1.Columns["Points"].Visible = showCalculated;
            dataGridView1.Columns["FirstName"].HeaderText = "Име";
            dataGridView1.Columns["LastName"].HeaderText = "Фамилия";
            dataGridView1.Columns["CompetitionName"].HeaderText = "Състезание";
            dataGridView1.Columns["CompetitionDate"].HeaderText = "Дата";
            dataGridView1.Columns["ResultValue"].HeaderText = "Резултат";
            dataGridView1.Columns["Position"].HeaderText = "Място";
            dataGridView1.Columns["Points"].HeaderText = "Точки";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        }

        private void HideColumn(string name)
        {
            DataGridViewColumn? column = dataGridView1.Columns[name];
            if (column != null)
            {
                column.Visible = false;
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            label1.Text = "Състезател";
            label2.Text = "Име на състезание";
            label3.Text = "Дата";
            label4.Text = "Резултат";
            button1.Text = "Добавяне";
            button2.Text = "Редактиране";
            button3.Text = "Изтриване";
            button4.Text = "Изчисляване на точки и класиране";
            button5.Text = "Назад";
            cmbAthletes.DataSource = Db.GetTable("SELECT AthleteID, FirstName + ' ' + LastName AS FullName FROM Athletes");
            cmbAthletes.DisplayMember = "FullName";
            cmbAthletes.ValueMember = "AthleteID";
            DisplayData(false);

        }
        public bool CheckForEmptyFields()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Моля, попълнете всички полета.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!CheckForEmptyFields())
                return;
            try
            {
                Dictionary<string, object> values = new Dictionary<string, object>
                {
                    { "AthleteID", cmbAthletes.SelectedValue },
                    { "CompetitionName", textBox1.Text },
                    { "CompetitionDate", dateTimePicker1.Value.Date },
                    { "ResultValue", numericUpDown1.Value }
                };
                Db.AddRow("CompetitionResults", values);
                DisplayData(false);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при добавяне на резултат: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cmbAthletes.SelectedValue = row.Cells["AthleteID"].Value;
                textBox1.Text = row.Cells["CompetitionName"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["CompetitionDate"].Value);
                numericUpDown1.Value = Convert.ToDecimal(row.Cells["ResultValue"].Value);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Изберете резултат за редактиране.");
                return;
            }
            try
            {
                int resultID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ResultID"].Value);
                Dictionary<string, object> values = new Dictionary<string, object>
                {
                    { "AthleteID", cmbAthletes.SelectedValue },
                    { "CompetitionName", textBox1.Text },
                    { "CompetitionDate", dateTimePicker1.Value.Date },
                    { "ResultValue", numericUpDown1.Value }
                };
                Db.UpdateRow("CompetitionResults", values, "ResultID", resultID);
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
                DisplayData(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при редактиране на резултат: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Изберете резултат за изтриване.");
                return;
            }
            try
            {
                int resultID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ResultID"].Value);
                Db.DeleteRow("CompetitionResults", "ResultID", resultID);
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
                DisplayData(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изтриване на резултат: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = Db.Execute(
                    @"WITH Ranked AS
              (
                  SELECT Position, Points,
                         RANK() OVER (PARTITION BY CompetitionName, CompetitionDate
                                      ORDER BY ResultValue DESC) AS NewPosition
                  FROM CompetitionResults
              )
              UPDATE Ranked
              SET Position = NewPosition,
                  Points = CASE NewPosition
                               WHEN 1 THEN 10
                               WHEN 2 THEN 8
                               WHEN 3 THEN 6
                               WHEN 4 THEN 5
                               WHEN 5 THEN 4
                               WHEN 6 THEN 3
                               WHEN 7 THEN 2
                               WHEN 8 THEN 1
                               ELSE 0
                           END");

                DisplayData(true);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изчисляване: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
