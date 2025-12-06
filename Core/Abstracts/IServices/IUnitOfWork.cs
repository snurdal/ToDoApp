using Core.Abstracts.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Abstracts.IServices
{
    public interface IUnitOfWork
    {
        ITodoRepository ToDoRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        void Commit();
        void Dispose();
    }
}
