using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SportClub
{
    public partial class FormReports : Form
    {
        public FormReports(int tabIndex = 0, int searchType = 0)
        {
            InitializeComponent();
            SportClubTheme.Apply(this);
        }
        private void FormReports_Load(object sender, EventArgs e)
        {
            this.Text = "Справки";
            cmbSearch.Items.AddRange(new object[] { "Клуб", "Състезател", "Състезание" });
            cmbSearch.SelectedIndex = 0;
            cmbReports.Items.AddRange(new object[] { "Списък на всички клубове",
                "Състезатели по клубове", "Резултати от избрано състезание",
                "Класиране на състезателите по точки", "Среден брой точки по клуб" });
            tabPage1.Text = "Търсене";
            tabPage2.Text = "Справки";
            tabPage3.Text = "Графика";
            tabPage4.Text = "Назад";
            tabControl1.SelectedIndex = 0;
            label1.Text = "Изберете критерий \n за търсене:";
            label2.Text = "Въведете стойност \n за търсене:";
            label3.Text = "Изберете критерий за справка:";
            btnSearch.Text = "Търсене";
            cmbReports.SelectedIndex = 0;




        }
        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSearch.SelectedIndex == 2)
            {
                dateTimePicker1.Visible = true;
            }
            else
            {
                dateTimePicker1.Visible = false;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim().Replace("'", "''");
            string query;

            if (cmbSearch.SelectedIndex == 0)
                query = @"SELECT ClubName AS [Име], SportType AS [Вид спорт], City AS [Град],
                     FoundedYear AS [Година на основаване]
              FROM SportsClubs
              WHERE ClubName LIKE @text";
            else if (cmbSearch.SelectedIndex == 1)
                query = @"SELECT a.FirstName AS [Име], a.LastName AS [Фамилия],
                     a.Category AS [Категория], c.ClubName AS [Клуб]
              FROM Athletes a
              JOIN SportsClubs c ON a.ClubID = c.ClubID
              WHERE a.FirstName + ' ' + a.LastName LIKE @text";
            else
                query = @"SELECT r.CompetitionName AS [Състезание], r.CompetitionDate AS [Дата],
                     a.FirstName AS [Име], a.LastName AS [Фамилия],
                     r.ResultValue AS [Резултат], r.Position AS [Място], r.Points AS [Точки]
              FROM CompetitionResults r
              JOIN Athletes a ON r.AthleteID = a.AthleteID
              WHERE r.CompetitionName LIKE @text
              AND (@date IS NULL OR r.CompetitionDate = @date)";
            try
            {
                string dateValue = dateTimePicker1.Checked ? "N'" + 
                    dateTimePicker1.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
                dataGridView1.DataSource = Db.GetTable(query.Replace("@text", "N'%" + searchValue + "%'")
                    .Replace("@date", dateValue));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при търсене: " + ex.Message);
            }
        }
        private void cmbReports_SelectedIndexChanged(object sender, EventArgs e)
        {

            string query = "";
            switch (cmbReports.SelectedIndex)
            {
                case 0:
                    query = @"SELECT ClubName AS [Име], SportType AS [Вид спорт], City AS [Град],
                     FoundedYear AS [Година на основаване] FROM SportsClubs";
                    break;
                case 1:

                    query = @"SELECT c.ClubName AS [Клуб], a.FirstName AS [Име], a.LastName AS [Фамилия],a.BirthDate AS [Дата на раждане],
                     a.Category AS [Категория]
                     FROM Athletes a
                     JOIN SportsClubs c ON a.ClubID = c.ClubID
                     ORDER BY c.ClubName";
                    break;
                case 2:
                    string competition = Microsoft.VisualBasic.Interaction.InputBox("Въведи състезание:",
                        "Търсене на резултати от състезание", "");
                    string date = Microsoft.VisualBasic.Interaction.InputBox("Въведи дата на състезанието (формат: ГГГГ-ММ-ДД):",
                        "Търсене на резултати от състезание", "");
                    competition = competition.Trim().Replace("'", "''");
                    date = date.Trim().Replace("'", "''");
                    query = @"SELECT  a.FirstName AS [Име], a.LastName AS [Фамилия],
                     r.ResultValue AS [Резултат], r.Points AS [Точки]
                     FROM CompetitionResults r
                     JOIN Athletes a ON r.AthleteID = a.AthleteID
                     WHERE r.CompetitionName LIKE N'%" + competition + @"%'
                     AND r.CompetitionDate = CAST(N'" + date + @"' AS DATE)
                     ORDER BY r.ResultValue DESC";
                    break;
                case 3:
                    query = @"SELECT a.FirstName AS [Име], a.LastName AS [Фамилия],
                     r.Position AS [Място], r.Points AS [Точки]
                     FROM CompetitionResults r
                     JOIN Athletes a ON r.AthleteID = a.AthleteID
                     ORDER BY r.Points DESC";
                    break;
                case 4:
                    query = @"SELECT c.ClubName AS [Име на клуб], AVG(r.Points) AS [Среден брой точки]
                     FROM CompetitionResults r
                     JOIN Athletes a ON r.AthleteID = a.AthleteID
                     JOIN SportsClubs c ON a.ClubID = c.ClubID
                     GROUP BY c.ClubName
                     ORDER BY c.ClubName";
                    break;
            }
            try
            {
                dataGridView2.Columns.Clear();
                dataGridView2.AutoGenerateColumns = true;
                dataGridView2.DataSource = Db.GetTable(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при показване на отчет: " + ex.Message);
            }
        }
        private void LoadChart()
        {
            // LEFT JOIN включва клубове без състезатели или без резултат с точки.
            // ISNULL превръща липсващата сума в 0, така че клубът остава в графиката.
            string query = @"
             SELECT c.ClubName AS [Клуб], ISNULL(SUM(r.Points), 0) AS [Точки]
               FROM SportsClubs c
                 LEFT JOIN Athletes a ON c.ClubID = a.ClubID
              LEFT JOIN CompetitionResults r ON a.AthleteID = r.AthleteID
               GROUP BY c.ClubName
               ORDER BY ISNULL(SUM(r.Points), 0) DESC";

            try
            {
                DataTable dataTable = Db.GetTable(query);

                // Изчистваме предишната серия, за да не се натрупват стари клубове при повторно отваряне.
                chart1.Series.Clear();

                Series series = new Series("Точки по клубове")
                {
                    ChartType = SeriesChartType.Column
                };

                int clubIndex = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    string clubName = row["Клуб"]?.ToString() ?? string.Empty;
                    int points = row["Точки"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(row["Точки"]);

                    // Изрично задаваме числовата позиция и етикета за всеки клуб.
                    DataPoint point = new DataPoint(clubIndex, points)
                    {
                        AxisLabel = clubName,
                        Label = points.ToString(),
                        ToolTip = clubName + ": " + points + " точки"
                    };
                    series.Points.Add(point);
                    clubIndex++;
                }

                chart1.Series.Add(series);

                ChartArea chartArea = chart1.ChartAreas[0];
                chartArea.AxisX.Title = "Клуб";
                chartArea.AxisX.Minimum = -0.5;
                chartArea.AxisX.Maximum = Math.Max(0.5, clubIndex - 0.5);
                chartArea.AxisX.Interval = 1;
                chartArea.AxisX.IsMarginVisible = true;
                chartArea.AxisX.LabelStyle.Enabled = true;
                chartArea.AxisX.LabelStyle.Angle = -45;
                chartArea.AxisY.Title = "Точки";
                chartArea.AxisY.Minimum = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на графиката: " + ex.Message);
            }
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                LoadChart();
            }
            if (tabControl1.SelectedIndex == 3)
            {
                this.Close();
            }
        }

       
    }
}
