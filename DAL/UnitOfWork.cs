using Core.Abstracts.IRepositories;
using Core.Abstracts.IServices;
using DAL.Contexts;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TodoDb context;
        public UnitOfWork(TodoDb context)
        {
            this.context = context;
        }

        private ITodoRepository todoRepository;
        public ITodoRepository TodoRepository => todoRepository = todoRepository ?? new TodoRepository(context);
        private ICategoryRepository categoryRepository;
        public ICategoryRepository CategoryRepository => categoryRepository ?? new CategoryRepository(context);

        public void Commit()
        {
            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Dispose();
                throw ex;
            }
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
