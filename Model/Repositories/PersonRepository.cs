using Model.DomainModels;
using Model.DTOs;
using Model.Enums;
using Model.Interface;

namespace Model.Repositories
{
    public class PersonRepository : IRepository<PersonData>
    {
        private readonly Dictionary<string, Person> _people;

        public PersonRepository()
        {
            _people = new Dictionary<string, Person>();
        }

        public List<PersonData> GetAll()
        {
            List<PersonData> peopleData = new();
            foreach (var (id, person) in _people)
            {
                bool isMan = person.Sex == Sex.Man ? true : false;
                peopleData.Add(new PersonData(id, person.FirstName, person.LastName, person.Mobile, isMan));
            }
            return peopleData;
        }

        public PersonData Create(PersonData personData)
        {
            Sex sex = personData.IsMan ? Sex.Man : Sex.Woman;
            var person = new Person(personData.FirstName, personData.LastName, personData.Mobile, sex);
            _people.Add(personData.Id, person);
            return personData;
        }

        public PersonData Update(string Id, PersonData personData)
        {
            Sex sex = personData.IsMan ? Sex.Man : Sex.Woman;
            var person = new Person(personData.FirstName, personData.LastName, personData.Mobile, sex);
            _people[Id] = person;
            return personData;
        }

        public bool Delete(string Id)
        {
            _people.Remove(Id);
            return true;
        }
    }
}
