namespace WinFormsApp.MDIForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mnuMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void mnuMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void mnuFA_Click(object sender, EventArgs e)
        {
            FormA fA = new FormA();
            fA.MdiParent = this;
            fA.Show();
        }

        private void mnuFB_Click(object sender, EventArgs e)
        {
            FormB fB = new FormB();
            fB.MdiParent = this;
            fB.Show();
        }

        private void mnuFC_Click(object sender, EventArgs e)
        {
            FormC fC = new FormC();
            fC.MdiParent = this;
            fC.Show();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuNomalF_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void mnuCloseF_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length > 0)
            {
                
                this.MdiChildren[0].Close();
            }
        }

        private void mnuCloseAllF_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }
    }
}
