namespace Model.DTOs
{
    public class PersonData
    {
        public readonly string Id;
        public readonly string FirstName;
        public readonly string LastName;
        public readonly string Mobile;
        public readonly bool IsMan;

        public PersonData(string firstName, string lastName, string mobile, bool isMan)
        {
            Id = Guid.NewGuid().ToString();
            FirstName = firstName;
            LastName = lastName;
            Mobile = mobile;
            IsMan = isMan;
        }

        public PersonData(string id, string firstName, string lastName, string mobile, bool isMan)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Mobile = mobile;
            IsMan = isMan;
        }
    }
}
