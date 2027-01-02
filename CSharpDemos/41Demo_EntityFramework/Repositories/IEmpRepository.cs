using _41Demo_EntityFramework.Models;

namespace _41Demo_EntityFramework.Repositories
{
    public interface IEmpRepository
    {
        IEnumerable<Emp> GetAll();
        Emp GetById(int id);
        void Add(Emp employee);
        void Update(Emp employee);
        void Delete(int id);
    }
}
