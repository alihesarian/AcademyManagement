using ApplicationService.DTOs;
using Model.DTOs;
using Model.Interface;
using Model.Repositories;

namespace ApplicationService.UseCases
{
    public class PersonUseCase
    {
        private IRepository<PersonData> repository;

        public PersonUseCase() {
            repository = new PersonRepository();
        }

        public List<Person> GetAllPersons()
        {
            var persons = new List<Person>();
            foreach (var item in repository.GetAll()){
                persons.Add(new Person(item.Id, item.FirstName, item.LastName, item.Mobile, item.IsMan ? Enums.Sex.Man : Enums.Sex.Woman));
            }
            return persons;
        }

        public void CreatePerson(Person person)
        {
            bool isMan = person.Sex == Enums.Sex.Man ? true : false;
            var personData = new PersonData(person.FirstName, person.LastName, person.Mobile, isMan);
            repository.Create(personData);
        }

        public void UpdatePerson(Person person)
        {
            bool isMan = person.Sex == Enums.Sex.Man ? true : false;
            var personData = new PersonData(person.FirstName, person.LastName, person.Mobile, isMan);
            repository.Update(person.Id, personData);
        }
        public void DeletePerson(Person person)
        {
            repository.Delete(person.Id);
        }
    }
}
