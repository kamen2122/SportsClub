using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SportClub
{
    public static class SportClubTheme
    {
        private static readonly Color PageColor = Color.FromArgb(248, 250, 252);
        private static readonly Color CardColor = Color.White;
        private static readonly Color PrimaryColor = Color.FromArgb(96, 165, 250);
        private static readonly Color PrimaryHoverColor = Color.FromArgb(59, 130, 246);
        private static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        private static readonly Color TextColor = Color.FromArgb(51, 65, 85);
        private static readonly Color MutedTextColor = Color.FromArgb(100, 116, 139);
        private static readonly Font AppFont = new Font("Segoe UI", 10F, FontStyle.Regular);

        public static void Apply(Form form)
        {
            form.Font = AppFont;
            form.BackColor = PageColor;
            form.StartPosition = FormStartPosition.CenterScreen;
            StyleControl(form);
        }

        private static void StyleControl(Control control)
        {
            if (control is Label label)
            {
                label.ForeColor = TextColor;
            }
            else if (control is Button button)
            {
                bool isSecondary = button.Text == "Назад" || button.Text == "Изход";
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.BackColor = isSecondary
                    ? Color.FromArgb(148, 163, 184)
                    : PrimaryColor;
                button.ForeColor = Color.White;
                button.Cursor = Cursors.Hand;
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = CardColor;
                textBox.ForeColor = TextColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = CardColor;
                comboBox.ForeColor = TextColor;
                comboBox.FlatStyle = FlatStyle.Standard;
                comboBox.Font = new Font("Segoe UI", 10F);
            }
            else if (control is NumericUpDown numericUpDown)
            {
                numericUpDown.BackColor = CardColor;
                numericUpDown.ForeColor = TextColor;
                numericUpDown.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is DateTimePicker dateTimePicker)
            {
                dateTimePicker.CalendarMonthBackground = CardColor;
            }
            else if (control is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (control is TabControl tabControl)
            {
                tabControl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (control is TabPage tabPage)
            {
                tabPage.BackColor = PageColor;
                tabPage.BorderStyle = BorderStyle.None;
            }
            else if (control is MenuStrip menu)
            {
                menu.BackColor = CardColor;
                menu.ForeColor = TextColor;
                menu.RenderMode = ToolStripRenderMode.Professional;
            }
            else if (control is Chart chart)
            {
                StyleChart(chart);
            }

            foreach (Control child in control.Controls)
            {
                StyleControl(child);
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = PageColor;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.RowTemplate.Height = 44;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextColor;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextColor;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            grid.DefaultCellStyle.BackColor = CardColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextColor;
        }

        private static void StyleChart(Chart chart)
        {
            chart.BackColor = CardColor;
            chart.BorderlineColor = BorderColor;
            chart.BorderlineWidth = 1;

            if (chart.ChartAreas.Count > 0)
            {
                ChartArea area = chart.ChartAreas[0];
                area.BackColor = CardColor;
                area.BorderColor = BorderColor;
                area.AxisX.LabelStyle.ForeColor = MutedTextColor;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
                area.AxisX.LineColor = BorderColor;
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
                area.AxisY.LabelStyle.ForeColor = MutedTextColor;
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
                area.AxisY.LineColor = BorderColor;
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            }

            foreach (Legend legend in chart.Legends)
            {
                legend.BackColor = Color.Transparent;
                legend.Font = new Font("Segoe UI", 9F);
                legend.ForeColor = TextColor;
            }

            foreach (Series series in chart.Series)
            {
                series.Color = PrimaryColor;
                series.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }
    }
}
