namespace WindowForm_P1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClick_Save(object sender, EventArgs e)
        {
            btnDis.Text = "Enabled";
            btnDis.Enabled = true;
        }

        private void btnEn_Dis(object sender, EventArgs e)
        {
            btnDis.Text = "Disabled";
            btnDis.Enabled = false;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
