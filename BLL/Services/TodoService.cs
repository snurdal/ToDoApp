using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class TodoService : ITodoService
    {
        public TodoDTO GetTodoById(int id)
        {
            using (IUnitOfWork uow = UnitOfWorkFactory.Create())
            {
                var todo = uow.TodoRepository.Find(id);
            }
        }

        public IEnumerable<TodoDTO> GetTodos(int? categoryId = null)
        {
            using (IUnitOfWork uow = UnitOfWorkFactory.Create())
            {
                var todos = categoryId.HasValue
                    ? uow.TodoRepository.FindMany(t => t.CategoryId == categoryId.Value, "Category")
                    : uow.TodoRepository.FindMany(null, "Category");
            }
        }
    }
}
