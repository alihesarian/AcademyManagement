using Model.Enums;

namespace Model.DomainModels
{
    internal class Person
    {
        public Person(string firstName, string lastName, string mobile, Sex sex)
        {
            FirstName = firstName;
            LastName = lastName;
            Mobile = mobile;
            Sex = sex;
        }

        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Mobile { get; private set; }
        public Sex Sex { get; private set; }
    }
}