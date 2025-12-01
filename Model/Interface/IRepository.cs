namespace Model.Interface
{
    public interface IRepository<T>
    {
        public List<T> GetAll();

        public T Create(T dto);

        public T Update(string Id, T dto);

        public bool Delete(string Id);
    }
}
