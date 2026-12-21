namespace SportClub
{
    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Sport Club Management System";
            button1.Text = "Спортни клубове";
            button2.Text = "Състезатели";
            button3.Text = "Състезателни резултати";
            button4.Text = "Изход";
            toolStripMenuItem1.Text = "Търсене";
            toolStripMenuItem2.Text = "Справки";
            toolStripMenuItem3.Text = "Изчисление на точки";
            toolStripMenuItem4.Text = "Графика";
            toolStripMenuItem5.Text = "Клуб";
            toolStripMenuItem6.Text = "Състезател";
            toolStripMenuItem7.Text = "Състезание";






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
                OpenForm(new Form2());

            }
            catch (Exception ex)
            {
                MessageBox.Show("Възникна грешка при проверката на броя редове в таблиците SportsClub и Athletes: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try {
                if (Db.CountRows("SportsClubs") == 0)
                {
                    MessageBox.Show("Няма въведени спортни клубове. Моля, добавете поне един спортен клуб преди да добавяте състезатели.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                 }
                OpenForm(new Form2());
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
    }
}
