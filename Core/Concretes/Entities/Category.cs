using System.Collections.Generic;

namespace Core.Concretes.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<ToDo> ToDos { get; set; }
    }
}
