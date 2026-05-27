using System.ComponentModel.Design;

namespace SECTION_B_Question_1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

           MessageBox.Show("Hello, " + textBox1.Text + "!");

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string input = textBox1.Text;

        }
    }
}
