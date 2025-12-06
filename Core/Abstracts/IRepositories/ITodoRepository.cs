using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Generics;

namespace Core.Abstracts.IRepositories
{
    public interface ITodoRepository: IRepository<Todo>
    {
        void ToggleComplete(int todo_id);
    }
}
