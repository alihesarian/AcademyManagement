using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using View.Services;

namespace View
{
    public partial class FormPerson : Form
    {
        private PersonService _personService;
        public FormPerson()
        {
            InitializeComponent();
            _personService = new PersonService();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtId.Text == string.Empty)
            {
                _personService.SavePerson(txtFirstName, txtLastName, txtMobile, comboSex);
            }
            else
            {
                _personService.SavePerson(txtId, txtFirstName, txtLastName, txtMobile, comboSex);
                btnDelete.Enabled = true;
            }
            txtId.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtMobile.Text = string.Empty;
            refresh();
        }

        private void refresh()
        {
            dataGridPerson.DataSource = _personService.GetDataTable();
        }

        private void dataGridPerson_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var row = e.RowIndex;
            _personService.LoadPerson(row, txtId, txtFirstName, txtLastName, txtMobile, comboSex);
        }
    }
}
