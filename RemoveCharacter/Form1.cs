namespace RemoveCharacter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //***
            string a = textBox1.Text;
            int i = int.Parse(textBox2.Text) - 1;
            if (i >= 0 && i < a.Length)
            {
                a = a.Remove(i, 1);
                label1.Text = a;
            }
        }
    }
}
