using View.Services;

namespace View
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PersonManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPerson formPerson = new FormPerson();
            formPerson.ShowDialog();
        }
    }
}
