using System.Collections.Generic;

namespace Core.Concretes.Entities
{
    public class Category
    {
        public string Name { get; set; }
        public virtual ICollection<Todo> ToDos { get; set; }
    }
}
