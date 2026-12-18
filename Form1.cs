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
            toolStripMenuItem4.Text = "Изчисление на точки";
            toolStripMenuItem4.Text = "Графика";
            toolStripMenuItem5.Text = "Клуб";
            toolStripMenuItem6.Text = "Състезател";
            toolStripMenuItem7.Text = "Състезание";


        }
    }
}
