namespace GameClassDemo_Fall25
{
    public partial class Form1 : Form
    {
        private string platform;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rdoXbox.Checked = true;
            cboColor.Items.Add("Green");
            cboColor.Items.Add("Blue");
            cboColor.Items.Add("Orange");
            cboColor.Items.Add("Yellow");
            cboColor.Items.Add("Purple");
            cboColor.Items.Add("Black");
        }

        private void btnAddPlatform_Click(object sender, EventArgs e)
        {
            // create default game - uses default constructor
            Game g1 = new Game();
            // lstOut.Items.Add(g1);
            // lstOut.Items.Add(g1.Platform + " " + g1.GameColor);
            Game g2 = new Game(platform, cboColor.Text);
            lstOut.Items.Add(g2);
            lstOut.Items.Add(g2.Platform + " " + g2.GameColor);
        }

        private void rdoXbox_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoXbox.Checked)
            {
                platform = rdoXbox.Text.Replace("&", "");
            }
        }

        private void rdoPC_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoPC.Checked)
            {
                platform = rdoPC.Text.Replace("&", "");
            }
        }

        private void rdoPlayStation_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoPlayStation.Checked)
            {
                platform = rdoPlayStation.Text.Replace("&", "");
            }
        }

        private void btnStartOver_Click(object sender, EventArgs e)
        {
            rdoXbox.Checked = true;
            lstOut.Items.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult buttonSelected = MessageBox.Show(
                "Are you sure you want to leave the application?",
                "Close Application....",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (buttonSelected == DialogResult.Yes)
            { 
                this.Close();
            }
        }
    }
}
