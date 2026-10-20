namespace Trial_A.Repository.GenaricRepo
{
    public interface IGenaricRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById (int id);
        Task Create(T entity);
        Task Update(T entity);
        void Delete(int id);
    }
}
