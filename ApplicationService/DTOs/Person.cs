using ApplicationService.Enums;

namespace ApplicationService.DTOs
{
    public class Person
    {
        public string Id;
        public readonly string FirstName;
        public readonly string LastName;
        public readonly string Mobile;
        public readonly Sex Sex;

        public Person(string firstName, string lastName, string mobile, Sex sex)
        {
            FirstName = firstName;
            LastName = lastName;
            Mobile = mobile;
            Sex = sex;
        }

        public Person(string id, string firstName, string lastName, string mobile, Sex sex)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Mobile = mobile;
            Sex = sex;
        }
    }
}
