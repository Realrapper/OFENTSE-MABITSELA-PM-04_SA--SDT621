using System.Security.Cryptography.X509Certificates;

namespace SECTION_C._1_and_C._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void lblOutput_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == "" || txtMake.Text == "" || txtQuantity.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            int MobileCode = int.Parse(txtCode.Text);
            string make = txtMake.Text;
            int quantity = int.Parse(txtQuantity.Text);

            

        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            int MobileCode = int.Parse(txtCode.Text);
        }

        private void txtMake_TextChanged(object sender, EventArgs e)
        {
            string make = txtMake.Text;
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            int quantity = int.Parse(txtQuantity.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCode.Text)) ;
            {
                int MobileCode = int.Parse(txtCode.Text);


            }
        }

        private void lblOutput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
