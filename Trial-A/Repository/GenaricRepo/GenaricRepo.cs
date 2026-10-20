
using Microsoft.EntityFrameworkCore;
using Trial_A.Models;

namespace Trial_A.Repository.GenaricRepo
{
    public class GenaricRepo<T> : IGenaricRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _db;

        public GenaricRepo(AppDbContext context)
        {
            _context = context;
            _db = _context.Set<T>();
        }

        public async Task Create(T entity)
        {
            await _db.AddAsync(entity);
        }

        public void Delete(int id)
        {
            _db.Remove(_db.Find(id));
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _db.ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _db.FindAsync(id);
        }

        public async Task Update(T entity)
        {
            _db.Update(entity);
        }
    }
}
