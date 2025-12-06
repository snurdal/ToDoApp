using Core.Abstracts.IRepositories;
using Core.Concretes.Entities;
using DAL.Contexts;
using Utilities.Generics;

namespace DAL.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(TodoDb context) : base(context)
        {

        }
    }
}
