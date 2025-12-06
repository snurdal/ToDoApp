using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contexts
{
    public class TodoDb : DbContext
    {
        public TodoDb(): base("name=TodoDb") 
        { }

        public virtual DbSet<Todo> Todos { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
    }
}
