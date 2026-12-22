namespace SportClub
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SportClubTheme.Apply(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Sport Club Management System";
            button1.Text = "Спортни клубове";
            button2.Text = "Състезатели";
            button3.Text = "Състезателни резултати";
            button4.Text = "Изход";
            toolStripMenuItem1.Text = "Още опции";

        }
        private void OpenForm(Form form)
        {
            this.Hide();
            using (form)
            {
                form.ShowDialog();
            }
            this.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            OpenForm(new Form2());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (Db.CountRows("Athletes") == 0)
                {
                    MessageBox.Show("Няма въведени състезатели. Моля, добавете поне един състезател преди да добавяте състезателни резултати.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                OpenForm(new Form4());

            }
            catch (Exception ex)
            {
                MessageBox.Show("Възникна грешка при проверката на броя редове в таблиците SportsClub и Athletes: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (Db.CountRows("SportsClubs") == 0)
                {
                    MessageBox.Show("Няма въведени спортни клубове. Моля, добавете поне един спортен клуб преди да добавяте състезатели.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                OpenForm(new Form3());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Възникна грешка при проверката на броя редове в таблицата SportsClub: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if(Db.CountRows("SportsClubs") == 0)
            {
                MessageBox.Show("Няма въведени спортни клубове. Моля, добавете поне един спортен клуб преди да добавяте състезатели.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (Db.CountRows("Athletes") == 0)
            {
                MessageBox.Show("Няма въведени състезатели. Моля, добавете поне един състезател преди да добавяте състезателни резултати.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if( Db.CountRows("CompetitionResults") == 0)
            {
                MessageBox.Show("Няма въведени състезателни резултати. Моля, добавете поне един състезателен резултат преди да генерирате отчети.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            OpenForm(new FormReports());
        }
    }
}
