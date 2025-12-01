using ApplicationService.DTOs;
using ApplicationService.Enums;
using ApplicationService.UseCases;
using System.Data;
using System.Windows.Forms;

namespace View.Services
{
    internal class PersonService
    {
        private readonly PersonUseCase _personUseCase;

        public readonly DataTable _datatable;

        public PersonService()
        {
            _personUseCase = new PersonUseCase();
            _datatable = new DataTable();
            _datatable.Columns.Add("شناسه");
            _datatable.Columns.Add("نام");
            _datatable.Columns.Add("نام خانوادگی");
            _datatable.Columns.Add("شماره موبایل");
            _datatable.Columns.Add("جنسیت");
        }

        public DataTable GetDataTable()
        {
            return _datatable;
        }

        public void SavePerson(TextBox firstName, TextBox lastName, TextBox mobile, ComboBox comboBoxSex)
        {
            var sex = comboBoxSex.SelectedItem.ToString() == "آقا" ? Sex.Man : Sex.Woman;
            var personData = new Person(firstName.Text, lastName.Text, mobile.Text, sex);
            _personUseCase.CreatePerson(personData);
            freshDataTable();
        }

        public void SavePerson(TextBox id, TextBox firstName, TextBox lastName, TextBox mobile, ComboBox comboBoxSex)
        {
            var sex = comboBoxSex.SelectedItem.ToString() == "آقا" ? Sex.Man : Sex.Woman;
            var personData = new Person(id.Text, firstName.Text, lastName.Text, mobile.Text, sex);
            _personUseCase.UpdatePerson(personData);
            freshDataTable();
        }

        public void LoadPerson(int RowIndex, TextBox id, TextBox firstName, TextBox lastName, TextBox mobile, ComboBox comboBoxSex)
        {
            var person = _personUseCase.GetAllPersons()[RowIndex];
            id.Text = person.Id;
            firstName.Text = person.FirstName;
            lastName.Text = person.LastName;
            mobile.Text = person.Mobile;
            comboBoxSex.SelectedItem = person.Sex == Sex.Man ? "آقا" : "خانم";
        }

        private void freshDataTable()
        {
            _datatable.Rows.Clear();
            var persons = _personUseCase.GetAllPersons();
            foreach (var person in persons)
            {
                var row = _datatable.NewRow();
                row[0] = person.Id;
                row[1] = person.FirstName;
                row[2] = person.LastName;
                row[3] = person.Mobile;
                row[4] = person.Sex == Sex.Man ? "مرد" : "زن";
                _datatable.Rows.Add(row);
            }
        }
    }
}
