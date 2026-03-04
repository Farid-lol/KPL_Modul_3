namespace MODUL3_GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void confrim_Click(object sender, EventArgs e)
        {
            string inputText = input.Text;
            output.Text = "hallo~ " +inputText;
        }
    }
}
